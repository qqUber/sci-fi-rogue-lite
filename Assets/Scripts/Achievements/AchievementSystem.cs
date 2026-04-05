using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Achievements
{
    /// <summary>
    /// Achievement system for Steam and in-game unlock tracking.
    /// </summary>
    public class AchievementSystem : MonoBehaviour
    {
        public static AchievementSystem Instance { get; private set; }

        private readonly HashSet<string> unlockedAchievements = new HashSet<string>();

        public event System.Action<string> OnAchievementUnlocked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Unlock an achievement.
        /// </summary>
        public void UnlockAchievement(string achievementId)
        {
            if (unlockedAchievements.Contains(achievementId))
            {
                return;
            }

            unlockedAchievements.Add(achievementId);
            OnAchievementUnlocked?.Invoke(achievementId);

            // In full implementation: trigger Steam achievement API
            Debug.Log($"Achievement unlocked: {achievementId}");
        }

        /// <summary>
        /// Check if achievement is unlocked.
        /// </summary>
        public bool IsAchievementUnlocked(string achievementId)
        {
            return unlockedAchievements.Contains(achievementId);
        }
    }
}