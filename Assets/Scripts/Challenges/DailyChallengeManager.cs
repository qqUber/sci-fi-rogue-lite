using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using SciFiRogueLite.Gameplay;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Challenges
{
    /// <summary>
    /// Daily challenge scheduling system with date-based seeds.
    /// Generates unique deterministic challenges per day.
    /// CHAL-01: Daily and weekly challenge runs with date-based seeds.
    /// </summary>
    public class DailyChallengeManager : MonoBehaviour
    {
        public static DailyChallengeManager Instance { get; private set; }

        [Header("Challenge Settings")]
        [SerializeField] private int minChallengesPerDay = 2;
        [SerializeField] private int maxChallengesPerDay = 3;

        [Header("State")]
        [SerializeField] private int currentDailySeed;
        [SerializeField] private List<ChallengeConfig> dailyChallenges = new List<ChallengeConfig>();
        [SerializeField] private bool isDailyChallengeActive = false;
        [SerializeField] private bool dailyChallengeCompleted = false;

        // Events
        public System.Action<int> OnDailySeedGenerated;
        public System.Action<List<ChallengeConfig>> OnDailyChallengesSelected;
        public System.Action OnDailyChallengeCompleted;

        // Properties
        public int CurrentDailySeed => currentDailySeed;
        public List<ChallengeConfig> DailyChallenges => new List<ChallengeConfig>(dailyChallenges);
        public bool IsDailyChallengeActive => isDailyChallengeActive;
        public bool DailyChallengeCompleted => dailyChallengeCompleted;

        private const string DAILY_COMPLETE_KEY = "daily_complete_{0}";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            GenerateDailySeed();
            CheckDailyCompletionStatus();
        }

        /// <summary>
        /// Generate deterministic daily seed based on UTC date.
        /// Format: Year * 10000 + DayOfYear
        /// Example: 2026-04-07 = 20260097
        /// </summary>
        public void GenerateDailySeed()
        {
            DateTime utcNow = DateTime.UtcNow;
            int year = utcNow.Year;
            int dayOfYear = utcNow.DayOfYear;

            // Validate year is within expected range (current year ±1)
            int currentYear = DateTime.UtcNow.Year;
            if (year < currentYear - 1 || year > currentYear + 1)
            {
                Debug.LogWarning($"[DailyChallengeManager] Year {year} outside expected range ({currentYear - 1}-{currentYear + 1}), using current year");
                year = currentYear;
            }

            currentDailySeed = year * 10000 + dayOfYear;

            Debug.Log($"[DailyChallengeManager] Generated daily seed: {currentDailySeed} (Year: {year}, Day: {dayOfYear})");
            OnDailySeedGenerated?.Invoke(currentDailySeed);
        }

        /// <summary>
        /// Get deterministic seed for a specific date.
        /// </summary>
        public int GetSeedForDate(DateTime date)
        {
            int year = date.Year;
            int dayOfYear = date.DayOfYear;

            // Validate year range
            int currentYear = DateTime.UtcNow.Year;
            if (year < currentYear - 1 || year > currentYear + 1)
            {
                year = currentYear;
            }

            return year * 10000 + dayOfYear;
        }

        /// <summary>
        /// Select 2-3 random challenges from available pool using daily seed.
        /// </summary>
        public void SelectDailyChallenges()
        {
            if (ChallengeMode.Instance == null)
            {
                Debug.LogError("[DailyChallengeManager] ChallengeMode not found");
                return;
            }

            List<ChallengeConfig> availableChallenges = ChallengeMode.Instance.GetAvailableChallenges();
            if (availableChallenges.Count == 0)
            {
                Debug.LogWarning("[DailyChallengeManager] No challenges available in pool");
                return;
            }

            // Use daily seed for deterministic selection
            System.Random rng = new System.Random(currentDailySeed);

            // Determine number of challenges (2-3)
            int numChallenges = rng.Next(minChallengesPerDay, maxChallengesPerDay + 1);
            numChallenges = Mathf.Min(numChallenges, availableChallenges.Count);

            // Fisher-Yates shuffle for random selection
            List<ChallengeConfig> shuffled = new List<ChallengeConfig>(availableChallenges);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                ChallengeConfig temp = shuffled[i];
                shuffled[i] = shuffled[j];
                shuffled[j] = temp;
            }

            // Select first N challenges
            dailyChallenges.Clear();
            for (int i = 0; i < numChallenges; i++)
            {
                dailyChallenges.Add(shuffled[i]);
            }

            Debug.Log($"[DailyChallengeManager] Selected {dailyChallenges.Count} challenges for seed {currentDailySeed}");
            foreach (var challenge in dailyChallenges)
            {
                Debug.Log($"  - {challenge.displayName}");
            }

            OnDailyChallengesSelected?.Invoke(dailyChallenges);
        }

        /// <summary>
        /// Check if daily challenge has been completed today.
        /// </summary>
        private void CheckDailyCompletionStatus()
        {
            string completionKey = string.Format(DAILY_COMPLETE_KEY, currentDailySeed);
            dailyChallengeCompleted = PlayerPrefs.GetInt(completionKey, 0) == 1;

            Debug.Log($"[DailyChallengeManager] Daily challenge completed status: {dailyChallengeCompleted}");
        }

        /// <summary>
        /// Mark daily challenge as completed.
        /// </summary>
        public void MarkDailyChallengeCompleted()
        {
            if (dailyChallengeCompleted)
            {
                Debug.LogWarning("[DailyChallengeManager] Daily challenge already completed today");
                return;
            }

            string completionKey = string.Format(DAILY_COMPLETE_KEY, currentDailySeed);
            PlayerPrefs.SetInt(completionKey, 1);
            PlayerPrefs.Save();

            dailyChallengeCompleted = true;

            Debug.Log($"[DailyChallengeManager] Marked daily challenge as completed for seed {currentDailySeed}");
            OnDailyChallengeCompleted?.Invoke();
        }

        /// <summary>
        /// Check if daily challenge is available (not yet completed).
        /// </summary>
        public bool IsDailyChallengeAvailable()
        {
            return !dailyChallengeCompleted;
        }

        /// <summary>
        /// Start daily challenge run.
        /// Applies selected challenges to ChallengeMode.
        /// </summary>
        public void StartDailyChallenge()
        {
            if (dailyChallenges.Count == 0)
            {
                SelectDailyChallenges();
            }

            if (dailyChallenges.Count == 0)
            {
                Debug.LogError("[DailyChallengeManager] No challenges selected for daily run");
                return;
            }

            // Clear existing challenges and apply daily challenges
            ChallengeMode.Instance.ClearActiveChallenges();
            foreach (var challenge in dailyChallenges)
            {
                ChallengeMode.Instance.AddChallenge(challenge);
            }

            isDailyChallengeActive = true;

            Debug.Log($"[DailyChallengeManager] Started daily challenge with {dailyChallenges.Count} modifiers");
        }

        /// <summary>
        /// End daily challenge run.
        /// </summary>
        public void EndDailyChallenge(bool completed)
        {
            isDailyChallengeActive = false;

            if (completed)
            {
                MarkDailyChallengeCompleted();
            }

            ChallengeMode.Instance.ClearActiveChallenges();

            Debug.Log($"[DailyChallengeManager] Ended daily challenge (completed: {completed})");
        }

        /// <summary>
        /// Get time remaining until next daily reset (midnight UTC).
        /// </summary>
        public TimeSpan GetTimeUntilReset()
        {
            DateTime utcNow = DateTime.UtcNow;
            DateTime tomorrow = utcNow.Date.AddDays(1);
            return tomorrow - utcNow;
        }

        /// <summary>
        /// Get formatted time remaining string for UI.
        /// </summary>
        public string GetTimeUntilResetFormatted()
        {
            TimeSpan remaining = GetTimeUntilReset();
            return $"{remaining.Hours:D2}h {remaining.Minutes:D2}m";
        }

        /// <summary>
        /// Get display text for daily challenge modifiers.
        /// </summary>
        public string GetDailyChallengeDisplayText()
        {
            if (dailyChallenges.Count == 0)
            {
                return "No Daily Challenge";
            }

            List<string> names = new List<string>();
            foreach (var challenge in dailyChallenges)
            {
                names.Add(challenge.displayName);
            }
            return string.Join(" + ", names);
        }

        /// <summary>
        /// Check if seed is within expected year range (current year ±1).
        /// Mitigates T-06-04-01: Tampering with system time.
        /// </summary>
        public bool ValidateSeed(int seed)
        {
            int year = seed / 10000;
            int currentYear = DateTime.UtcNow.Year;

            bool valid = year >= currentYear - 1 && year <= currentYear + 1;

            if (!valid)
            {
                Debug.LogWarning($"[DailyChallengeManager] Seed validation failed: year {year} outside range ({currentYear - 1}-{currentYear + 1})");
            }

            return valid;
        }

        /// <summary>
        /// Force refresh daily challenge (for testing or midnight reset).
        /// </summary>
        public void RefreshDailyChallenge()
        {
            GenerateDailySeed();
            dailyChallenges.Clear();
            dailyChallengeCompleted = false;
            CheckDailyCompletionStatus();
            SelectDailyChallenges();
        }

        private void Update()
        {
            // Check for midnight UTC reset
            if (DateTime.UtcNow.DayOfYear != GetSeedForDate(DateTime.UtcNow) % 10000)
            {
                // Day has changed, refresh daily challenge
                RefreshDailyChallenge();
            }
        }
    }
}
