using UnityEngine;
using System;

namespace SciFiRogueLite.Challenges
{
    /// <summary>
    /// Daily and weekly challenge system manager.
    /// </summary>
    public class ChallengeManager : MonoBehaviour
    {
        public static ChallengeManager Instance { get; private set; }

        public event Action OnChallengeCompleted;

        private uint currentDailySeed;
        private uint currentWeeklySeed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            GenerateSeeds();
        }

        private void GenerateSeeds()
        {
            // Generate daily seed based on current date
            DateTime today = DateTime.Today;
            currentDailySeed = (uint)(today.Year * 10000 + today.Month * 100 + today.Day);

            // Generate weekly seed based on week number
            int weekOfYear = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                today, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            currentWeeklySeed = (uint)(today.Year * 100 + weekOfYear);
        }

        /// <summary>
        /// Get the current daily challenge seed.
        /// </summary>
        public uint GetDailySeed()
        {
            return currentDailySeed;
        }

        /// <summary>
        /// Get the current weekly challenge seed.
        /// </summary>
        public uint GetWeeklySeed()
        {
            return currentWeeklySeed;
        }

        /// <summary>
        /// Mark a challenge as completed.
        /// </summary>
        public void CompleteChallenge()
        {
            OnChallengeCompleted?.Invoke();
        }
    }
}