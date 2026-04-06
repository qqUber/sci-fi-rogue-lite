using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Item type for unlock tracking.
    /// </summary>
    public enum ItemType
    {
        Weapon,
        Item,
        Biome
    }

    /// <summary>
    /// Manages discovery-based unlock system.
    /// Per D-27: Discovery-based unlocks (weapons/items unlock after first pickup).
    /// Per D-28: No grind systems (no currency, no progress counters).
    /// Per D-29: Unlocks persist via SaveManager.
    /// Per META-001: Persistent unlocks across runs.
    /// </summary>
    public class UnlockManager : MonoBehaviour
    {
        public static UnlockManager Instance { get; private set; }

        [Header("Settings")]
        [Tooltip("Debug mode: show unlock notifications in console")]
        public bool debugMode = false;

        private UnlockData unlockData;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize empty unlock data
            unlockData = new UnlockData();
        }

        /// <summary>
        /// Initialize with loaded data from SaveManager.
        /// Called by SaveManager.LoadUnlockData().
        /// </summary>
        public void InitializeWithData(UnlockData data)
        {
            if (data == null)
            {
                Debug.LogWarning("[UnlockManager] Null data provided, using fresh data");
                unlockData = new UnlockData();
                return;
            }

            unlockData = data;

            if (debugMode)
            {
                Debug.Log($"[UnlockManager] Initialized with {unlockData.unlockedWeapons.Count} weapons, {unlockData.unlockedItems.Count} items");
            }
        }

        /// <summary>
        /// Get current unlock data for saving.
        /// </summary>
        public UnlockData GetUnlockData()
        {
            return unlockData;
        }

        /// <summary>
        /// Unlock an item (idempotent - safe to call multiple times).
        /// Per D-27: Unlock on first pickup.
        /// Per D-28: No grind (no counters).
        /// </summary>
        public void UnlockItem(string itemID, ItemType type)
        {
            if (string.IsNullOrEmpty(itemID))
            {
                Debug.LogWarning("[UnlockManager] Empty itemID provided");
                return;
            }

            List<string> targetList = GetListForType(type);
            if (targetList == null)
            {
                Debug.LogError($"[UnlockManager] Invalid item type: {type}");
                return;
            }

            // Idempotent: check if already unlocked
            if (targetList.Contains(itemID))
            {
                if (debugMode)
                {
                    Debug.Log($"[UnlockManager] {itemID} already unlocked (type: {type})");
                }
                return;
            }

            // Add to unlocked list
            targetList.Add(itemID);

            if (debugMode)
            {
                Debug.Log($"[UnlockManager] Unlocked {itemID} (type: {type})");
            }

            // Per D-29: Persist via SaveManager
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveUnlockData();
            }
        }

        /// <summary>
        /// Check if an item is unlocked.
        /// </summary>
        public bool IsItemUnlocked(string itemID, ItemType type)
        {
            if (string.IsNullOrEmpty(itemID)) return false;

            List<string> targetList = GetListForType(type);
            if (targetList == null) return false;

            return targetList.Contains(itemID);
        }

        /// <summary>
        /// Get all unlocked items of a specific type.
        /// </summary>
        public List<string> GetAllUnlockedItems(ItemType type)
        {
            List<string> targetList = GetListForType(type);
            if (targetList == null)
            {
                return new List<string>();
            }

            // Return a copy to prevent external modification
            return new List<string>(targetList);
        }

        /// <summary>
        /// Get the appropriate list for an item type.
        /// </summary>
        private List<string> GetListForType(ItemType type)
        {
            switch (type)
            {
                case ItemType.Weapon:
                    return unlockData.unlockedWeapons;
                case ItemType.Item:
                    return unlockData.unlockedItems;
                case ItemType.Biome:
                    return unlockData.unlockedBiomes;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Clear all unlocks (for testing).
        /// </summary>
        public void ClearAllUnlocks()
        {
            unlockData = new UnlockData();
            if (debugMode)
            {
                Debug.Log("[UnlockManager] All unlocks cleared");
            }
        }
    }
}
