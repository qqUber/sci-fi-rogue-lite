using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Persistent flags tracking which story content has been unlocked.
    /// Singleton instance for global access throughout the game.
    /// Integrates with dialogue system for branching consequences.
    /// </summary>
    public class StoryFlags : MonoBehaviour
    {
        private static StoryFlags _instance;
        
        /// <summary>
        /// Singleton instance for global access.
        /// </summary>
        public static StoryFlags Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindAnyObjectByType<StoryFlags>();
                    if (_instance == null)
                    {
                        var go = new GameObject("StoryFlags");
                        _instance = go.AddComponent<StoryFlags>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        private Dictionary<string, bool> flags = new Dictionary<string, bool>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Check if a story flag is set/unlocked.
        /// Primary method used by dialogue system.
        /// </summary>
        /// <param name="flagName">The flag to check</param>
        /// <returns>True if the flag is set, false otherwise</returns>
        public bool HasFlag(string flagName)
        {
            return flags.TryGetValue(flagName, out bool value) && value;
        }

        /// <summary>
        /// Set a story flag to true.
        /// Primary method used by dialogue system.
        /// </summary>
        /// <param name="flagName">The flag to set</param>
        /// <param name="value">The value to set (default true)</param>
        public void SetFlag(string flagName, bool value = true)
        {
            flags[flagName] = value;
        }

        /// <summary>
        /// Alias for HasFlag - checks if a story flag is unlocked.
        /// </summary>
        public bool IsUnlocked(string flagName)
        {
            return HasFlag(flagName);
        }

        /// <summary>
        /// Alias for SetFlag(true) - unlock a story flag.
        /// </summary>
        public void UnlockFlag(string flagName)
        {
            SetFlag(flagName, true);
        }

        /// <summary>
        /// Lock a story flag (set to false).
        /// </summary>
        public void LockFlag(string flagName)
        {
            SetFlag(flagName, false);
        }

        /// <summary>
        /// Clear a specific flag from the dictionary.
        /// </summary>
        public void ClearFlag(string flagName)
        {
            flags.Remove(flagName);
        }

        /// <summary>
        /// Reset all story flags to locked state.
        /// Used for new game or testing.
        /// </summary>
        public void ResetFlags()
        {
            flags.Clear();
        }

        /// <summary>
        /// Get all unlocked flags.
        /// Used for save system and debugging.
        /// </summary>
        public IEnumerable<string> GetUnlockedFlags()
        {
            foreach (var flag in flags)
            {
                if (flag.Value)
                {
                    yield return flag.Key;
                }
            }
        }

        /// <summary>
        /// Get all flags (both locked and unlocked) for save serialization.
        /// </summary>
        public Dictionary<string, bool> GetAllFlags()
        {
            return new Dictionary<string, bool>(flags);
        }

        /// <summary>
        /// Load flags from save data.
        /// </summary>
        public void LoadFlags(Dictionary<string, bool> savedFlags)
        {
            if (savedFlags == null) return;
            flags = new Dictionary<string, bool>(savedFlags);
        }

        /// <summary>
        /// Get count of all set flags.
        /// Used for progress tracking.
        /// </summary>
        public int GetSetFlagCount()
        {
            int count = 0;
            foreach (var flag in flags)
            {
                if (flag.Value) count++;
            }
            return count;
        }

        /// <summary>
        /// Calculate karma score based on accumulated story flags.
        /// Used by EndingManager to determine ending eligibility.
        /// Positive karma = heroic choices, negative = ruthless choices.
        /// </summary>
        public int CalculateKarma()
        {
            int karma = 0;

            // Heroic flags add positive karma
            string[] heroicFlags = { "saved_crew", "spared_enemy", "shared_resources", "helped_stranger", "protected_civilian" };
            foreach (var flag in heroicFlags)
            {
                if (HasFlag(flag)) karma += 10;
            }

            // Ruthless flags subtract karma
            string[] ruthlessFlags = { "killed_surrendered", "abandoned_crew", "stole_supplies", "betrayed_ally", "destroyed_evidence" };
            foreach (var flag in ruthlessFlags)
            {
                if (HasFlag(flag)) karma -= 10;
            }

            // Neutral/survival flags (minor impact)
            string[] survivalFlags = { "escaped_danger", "found_shelter", "salvaged_resources" };
            foreach (var flag in survivalFlags)
            {
                if (HasFlag(flag)) karma += 2;
            }

            return karma;
        }

        /// <summary>
        /// Get karma category name for display.
        /// </summary>
        public string GetKarmaCategory()
        {
            int karma = CalculateKarma();
            if (karma >= 30) return "Heroic";
            if (karma >= 10) return "Honorable";
            if (karma >= -10) return "Neutral";
            if (karma >= -30) return "Ruthless";
            return "Corrupted";
        }
    }
}
