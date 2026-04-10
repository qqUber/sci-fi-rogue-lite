using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Progression;
using SciFiRogueLite.Data;
using SciFiRogueLite.UI;

namespace SciFiRogueLite.Inventory
{
    /// <summary>
    /// Singleton manager for player inventory and equipment.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

    [Header("Inventory Settings")]
    public int maxInventorySlots = 20;

    [Header("Unlock Notification (T-02-07)")]
    [Tooltip("Unlock notification UI prefab")]
    public GameObject unlockNotificationPrefab;

    [Tooltip("Canvas to spawn notifications in")]
    public Canvas notificationCanvas;

    private List<InventorySlot> inventory = new List<InventorySlot>();
        private Dictionary<EquipmentSlot, InventoryItem> equippedItems = new Dictionary<EquipmentSlot, InventoryItem>();
        
        private int currency = 0;

        public event System.Action<InventoryItem> OnItemEquipped;
        public event System.Action<InventoryItem> OnItemUnequipped;
        public event System.Action OnInventoryChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize equipment slots
            foreach (EquipmentSlot slot in System.Enum.GetValues(typeof(EquipmentSlot)))
            {
                if (slot != EquipmentSlot.None)
                {
                    equippedItems[slot] = null;
                }
            }
        }

        #region Currency

        public int GetCurrency() => currency;

        public void AddCurrency(int amount)
        {
            currency += amount;
            OnInventoryChanged?.Invoke();
        }

        public bool CanAfford(int amount) => currency >= amount;

        public void SpendCurrency(int amount)
        {
            if (CanAfford(amount))
            {
                currency -= amount;
                OnInventoryChanged?.Invoke();
            }
        }

        #endregion

        #region Inventory

        public List<InventorySlot> GetInventory() => new List<InventorySlot>(inventory);

    public bool AddItem(InventoryItem item, int quantity = 1)
    {
        if (item == null) return false;

        // Per T-02-07: Unlock item on first pickup
        CheckAndUnlockItem(item);

        // Try to stack with existing
        if (item.maxStack > 1)
            {
                foreach (var slot in inventory)
                {
                    if (slot.item == item && slot.quantity < item.maxStack)
                    {
                        int toAdd = Mathf.Min(quantity, item.maxStack - slot.quantity);
                        slot.quantity += toAdd;
                        quantity -= toAdd;
                        if (quantity == 0)
                        {
                            OnInventoryChanged?.Invoke();
                            return true;
                        }
                    }
                }
            }

            // Add new slot
            if (inventory.Count < maxInventorySlots && quantity > 0)
            {
                inventory.Add(new InventorySlot { item = item, quantity = quantity });
                OnInventoryChanged?.Invoke();
                return true;
            }

            return false;
        }

        public bool RemoveItem(InventoryItem item, int quantity = 1)
        {
            for (int i = inventory.Count - 1; i >= 0; i--)
            {
                if (inventory[i].item == item)
                {
                    if (inventory[i].quantity >= quantity)
                    {
                        inventory[i].quantity -= quantity;
                        if (inventory[i].quantity == 0)
                        {
                            inventory.RemoveAt(i);
                        }
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                    else
                    {
                        quantity -= inventory[i].quantity;
                        inventory.RemoveAt(i);
                    }
                }
            }
            return false;
        }

        public bool HasItem(InventoryItem item, int quantity = 1)
        {
            int total = 0;
            foreach (var slot in inventory)
            {
                if (slot.item == item)
                {
                    total += slot.quantity;
                    if (total >= quantity) return true;
                }
            }
            return false;
        }

        #endregion

        #region Equipment

        public InventoryItem GetEquipped(EquipmentSlot slot)
        {
            return equippedItems.ContainsKey(slot) ? equippedItems[slot] : null;
        }

        public bool EquipItem(InventoryItem item)
        {
            if (item == null || !item.isEquippable) return false;

            EquipmentSlot slot = item.equipmentSlot;
            if (slot == EquipmentSlot.None) return false;

            // Unequip current
            InventoryItem previous = equippedItems[slot];
            if (previous != null)
            {
                equippedItems[slot] = item;
                OnItemUnequipped?.Invoke(previous);
                
                // Add previous back to inventory
                AddItem(previous);
            }
            else
            {
                equippedItems[slot] = item;
            }

            // Remove from inventory
            RemoveItem(item);

            OnItemEquipped?.Invoke(item);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool UnequipItem(EquipmentSlot slot)
        {
            if (!equippedItems.ContainsKey(slot) || equippedItems[slot] == null) return false;

            InventoryItem item = equippedItems[slot];
            if (AddItem(item))
            {
                equippedItems[slot] = null;
                OnItemUnequipped?.Invoke(item);
                OnInventoryChanged?.Invoke();
                return true;
            }
            return false;
        }

        public Dictionary<EquipmentSlot, InventoryItem> GetAllEquipped()
        {
            return new Dictionary<EquipmentSlot, InventoryItem>(equippedItems);
        }

        #endregion

        #region Stat Calculation

        public int GetTotalDamageBonus()
        {
            int bonus = 0;
            foreach (var item in equippedItems.Values)
            {
                if (item != null) bonus += item.damageBonus;
            }
            return bonus;
        }

        public float GetTotalAttackSpeedBonus()
        {
            float bonus = 0f;
            foreach (var item in equippedItems.Values)
            {
                if (item != null) bonus += item.attackSpeedBonus;
            }
            return bonus;
        }

        public int GetTotalHealthBonus()
        {
            int bonus = 0;
            foreach (var item in equippedItems.Values)
            {
                if (item != null) bonus += item.healthBonus;
            }
            return bonus;
        }

        public float GetTotalMoveSpeedBonus()
        {
            float bonus = 0f;
            foreach (var item in equippedItems.Values)
            {
                if (item != null) bonus += item.moveSpeedBonus;
            }
        return bonus;
    }

    #endregion

    #region Unlock Integration (T-02-07)

    /// <summary>
    /// Check and unlock item if this is first pickup.
    /// Per T-02-07: Discovery-based unlocks.
    /// </summary>
    private void CheckAndUnlockItem(InventoryItem item)
    {
        if (item == null) return;

        // Determine item type and ID
        ItemType itemType = DetermineItemType(item);
        string itemID = GetItemID(item);

        if (string.IsNullOrEmpty(itemID))
        {
            Debug.LogWarning($"[InventoryManager] Item has no ID: {item.name}");
            return;
        }

        // Check if already unlocked
        if (UnlockManager.Instance != null)
        {
            bool wasUnlocked = UnlockManager.Instance.IsItemUnlocked(itemID, itemType);

            // Unlock the item
            UnlockManager.Instance.UnlockItem(itemID, itemType);

            // Show notification if this is a new unlock
            if (!wasUnlocked)
            {
                ShowUnlockNotification(item);
            }
        }
    }

    /// <summary>
    /// Determine the item type for unlock tracking.
    /// </summary>
    private ItemType DetermineItemType(InventoryItem item)
    {
        // Check if it's a weapon (equippable with weapon slot)
        if (item.isEquippable && item.equipmentSlot == EquipmentSlot.Weapon)
        {
            return ItemType.Weapon;
        }

        // Default to Item (consumables, mods, etc.)
        return ItemType.Item;
    }

    /// <summary>
    /// Get item ID for unlock tracking.
    /// Uses item name as ID (per plan: weaponName or name).
    /// </summary>
    private string GetItemID(InventoryItem item)
    {
        // Use itemName if available, else use ScriptableObject name
        return !string.IsNullOrEmpty(item.itemName) ? item.itemName : item.name;
    }

    /// <summary>
    /// Show unlock notification UI.
    /// Per T-02-07: Show "New Weapon Unlocked!" notification on first pickup.
    /// </summary>
    private void ShowUnlockNotification(InventoryItem item)
    {
        if (item == null) return;

        Debug.Log($"[InventoryManager] New unlock discovered: {item.itemName}");

        // Spawn notification UI
        if (unlockNotificationPrefab != null)
        {
            Canvas targetCanvas = notificationCanvas != null ? notificationCanvas : Object.FindAnyObjectByType<Canvas>();
            if (targetCanvas == null)
            {
                Debug.LogWarning("[InventoryManager] No canvas found for notification");
                return;
            }

            // Spawn notification in canvas
            GameObject notificationObj = Instantiate(unlockNotificationPrefab, targetCanvas.transform);

            // Get or add UnlockNotification component
            UnlockNotification notification = notificationObj.GetComponent<UnlockNotification>();
            if (notification == null)
            {
                notification = notificationObj.AddComponent<UnlockNotification>();
            }

            // Show notification
            notification.ShowNotification(item.itemName, item.icon);
        }
        else
        {
            Debug.LogWarning("[InventoryManager] No unlock notification prefab assigned");
        }
    }

    #endregion
}

    [System.Serializable]
    public class InventorySlot
    {
        public InventoryItem item;
        public int quantity = 1;
    }
}
