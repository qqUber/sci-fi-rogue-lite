using UnityEngine;
using System.Collections.Generic;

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
    }

    [System.Serializable]
    public class InventorySlot
    {
        public InventoryItem item;
        public int quantity = 1;
    }
}
