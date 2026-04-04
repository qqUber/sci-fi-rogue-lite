using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Persistent flags tracking which story content has been unlocked.
    /// </summary>
    public class StoryFlags : MonoBehaviour
    {
        private Dictionary<string, bool> flags = new Dictionary<string, bool>();

        /// <summary>
        /// Check if a story flag is unlocked.
        /// </summary>
        public bool IsUnlocked(string flagName)
        {
            return flags.TryGetValue(flagName, out bool value) && value;
        }

        /// <summary>
        /// Unlock a story flag.
        /// </summary>
        public void UnlockFlag(string flagName)
        {
            flags[flagName] = true;
        }

        /// <summary>
        /// Lock a story flag.
        /// </summary>
        public void LockFlag(string flagName)
        {
            flags[flagName] = false;
        }

        /// <summary>
        /// Reset all story flags to locked state.
        /// </summary>
        public void ResetFlags()
        {
            flags.Clear();
        }

        /// <summary>
        /// Get all unlocked flags.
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
    }
}