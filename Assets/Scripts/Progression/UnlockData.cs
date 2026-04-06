using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Save format for discovery-based unlock system.
    /// Per D-27: Discovery-based unlocks (weapons/items unlock after first pickup).
    /// Per D-28: No grind systems (no currency, no progress counters).
    /// Per D-29: Unlocks persist via save system.
    /// </summary>
    [System.Serializable]
    public class UnlockData
    {
        /// <summary>
        /// Save format version for future migrations.
        /// </summary>
        public int saveVersion = 1;

        /// <summary>
        /// Weapon IDs that have been unlocked.
        /// </summary>
        public List<string> unlockedWeapons = new List<string>();

        /// <summary>
        /// Item IDs (consumables/mods) that have been unlocked.
        /// </summary>
        public List<string> unlockedItems = new List<string>();

        /// <summary>
        /// Biome IDs that have been unlocked (future expansion).
        /// </summary>
        public List<string> unlockedBiomes = new List<string>();

        /// <summary>
        /// Create default unlock data (fresh save).
        /// </summary>
        public UnlockData()
        {
            unlockedWeapons = new List<string>();
            unlockedItems = new List<string>();
            unlockedBiomes = new List<string>();
        }
    }
}
