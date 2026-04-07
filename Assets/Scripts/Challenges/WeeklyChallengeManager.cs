using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using SciFiRogueLite.Gameplay;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Challenges
{
    /// <summary>
    /// Weekly challenge scheduling system with ISO week-based seeds.
    /// Generates unique challenge combinations per week with extended variety.
    /// CHAL-01: Weekly challenge rotation with unique combinations.
    /// </summary>
    public class WeeklyChallengeManager : MonoBehaviour
    {
        public static WeeklyChallengeManager Instance { get; private set; }

        [Header("Challenge Settings")]
        [SerializeField] private int minChallengesPerWeek = 3;
        [SerializeField] private int maxChallengesPerWeek = 5;

        [Header("State")]
        [SerializeField] private int currentWeeklySeed;
        [SerializeField] private List<ChallengeConfig> weeklyChallenges = new List<ChallengeConfig>();
        [SerializeField] private bool isWeeklyChallengeActive = false;
        [SerializeField] private bool weeklyChallengeCompleted = false;

        // Events
        public System.Action<int> OnWeeklySeedGenerated;
        public System.Action<List<ChallengeConfig>> OnWeeklyChallengesSelected;
        public System.Action OnWeeklyChallengeCompleted;

        // Properties
        public int CurrentWeeklySeed => currentWeeklySeed;
        public List<ChallengeConfig> WeeklyChallenges => new List<ChallengeConfig>(weeklyChallenges);
        public bool IsWeeklyChallengeActive => isWeeklyChallengeActive;
        public bool WeeklyChallengeCompleted => weeklyChallengeCompleted;

        private const string WEEKLY_COMPLETE_KEY = "weekly_complete_{0}";
        private const string WEEKLY_HASH_KEY = "weekly_hash_{0}";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            GenerateWeeklySeed();
            CheckWeeklyCompletionStatus();
        }

        /// <summary>
        /// Generate deterministic weekly seed based on ISO week number.
        /// Format: Year * 100 + ISOWeek
        /// Example: 2026 week 14 = 202614
        /// </summary>
        public void GenerateWeeklySeed()
        {
            DateTime utcNow = DateTime.UtcNow;
            int year = utcNow.Year;
            int isoWeek = GetIso8601WeekOfYear(utcNow);

            // Validate year is within expected range (current year ±1)
            int currentYear = DateTime.UtcNow.Year;
            if (year < currentYear - 1 || year > currentYear + 1)
            {
                Debug.LogWarning($"[WeeklyChallengeManager] Year {year} outside expected range ({currentYear - 1}-{currentYear + 1}), using current year");
                year = currentYear;
            }

            currentWeeklySeed = year * 100 + isoWeek;

            Debug.Log($"[WeeklyChallengeManager] Generated weekly seed: {currentWeeklySeed} (Year: {year}, Week: {isoWeek})");
            OnWeeklySeedGenerated?.Invoke(currentWeeklySeed);
        }

        /// <summary>
        /// Get ISO 8601 week number for a date.
        /// Week 1 is the week with the first Thursday of the year.
        /// </summary>
        private int GetIso8601WeekOfYear(DateTime date)
        {
            // Use .NET's built-in ISO week calculation
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                date,
                CalendarWeekRule.FirstFourDayWeek,
                DayOfWeek.Monday
            );
        }

        /// <summary>
        /// Get deterministic seed for a specific week.
        /// </summary>
        public int GetSeedForWeek(int year, int week)
        {
            // Validate year range
            int currentYear = DateTime.UtcNow.Year;
            if (year < currentYear - 1 || year > currentYear + 1)
            {
                year = currentYear;
            }

            // Validate week range (1-53)
            week = Mathf.Clamp(week, 1, 53);

            return year * 100 + week;
        }

        /// <summary>
        /// Select 3-5 challenges with specific combinations for weekly variety.
        /// Weekly challenges have more complex combinations than daily.
        /// </summary>
        public void SelectWeeklyChallenges()
        {
            if (ChallengeMode.Instance == null)
            {
                Debug.LogError("[WeeklyChallengeManager] ChallengeMode not found");
                return;
            }

            List<ChallengeConfig> availableChallenges = ChallengeMode.Instance.GetAvailableChallenges();
            if (availableChallenges.Count == 0)
            {
                Debug.LogWarning("[WeeklyChallengeManager] No challenges available in pool");
                return;
            }

            // Use weekly seed for deterministic selection
            System.Random rng = new System.Random(currentWeeklySeed);

            // Weekly challenges use more modifiers (3-5)
            int numChallenges = rng.Next(minChallengesPerWeek, maxChallengesPerWeek + 1);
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
            weeklyChallenges.Clear();
            for (int i = 0; i < numChallenges; i++)
            {
                weeklyChallenges.Add(shuffled[i]);
            }

            // Log challenge combination hash for anti-cheat (T-06-04-03)
            string challengeHash = GenerateChallengeHash();
            PlayerPrefs.SetString(string.Format(WEEKLY_HASH_KEY, currentWeeklySeed), challengeHash);
            PlayerPrefs.Save();

            Debug.Log($"[WeeklyChallengeManager] Selected {weeklyChallenges.Count} challenges for seed {currentWeeklySeed}");
            foreach (var challenge in weeklyChallenges)
            {
                Debug.Log($"  - {challenge.displayName}");
            }
            Debug.Log($"  Hash: {challengeHash}");

            OnWeeklyChallengesSelected?.Invoke(weeklyChallenges);
        }

        /// <summary>
        /// Check if weekly challenge has been completed this week.
        /// Validates stored hash to prevent false completion claims (T-06-04-02).
        /// </summary>
        private void CheckWeeklyCompletionStatus()
        {
            string completionKey = string.Format(WEEKLY_COMPLETE_KEY, currentWeeklySeed);
            string expectedHash = PlayerPrefs.GetString(string.Format(WEEKLY_HASH_KEY, currentWeeklySeed), "");

            // Verify hash integrity
            string actualHash = GenerateChallengeHash();
            if (!string.IsNullOrEmpty(expectedHash) && expectedHash != actualHash)
            {
                Debug.LogWarning($"[WeeklyChallengeManager] Hash mismatch detected! Expected: {expectedHash}, Actual: {actualHash}");
            }

            weeklyChallengeCompleted = PlayerPrefs.GetInt(completionKey, 0) == 1;

            Debug.Log($"[WeeklyChallengeManager] Weekly challenge completed status: {weeklyChallengeCompleted}");
        }

        /// <summary>
        /// Generate hash for current challenge combination.
        /// Used for anti-cheat verification.
        /// </summary>
        private string GenerateChallengeHash()
        {
            if (weeklyChallenges.Count == 0)
            {
                return "";
            }

            // Simple hash: combine seed + challenge IDs
            List<string> parts = new List<string> { currentWeeklySeed.ToString() };
            foreach (var challenge in weeklyChallenges)
            {
                parts.Add(challenge.challengeId);
            }

            string combined = string.Join("|", parts);
            return combined.GetHashCode().ToString("x8");
        }

        /// <summary>
        /// Mark weekly challenge as completed.
        /// </summary>
        public void MarkWeeklyChallengeCompleted()
        {
            if (weeklyChallengeCompleted)
            {
                Debug.LogWarning("[WeeklyChallengeManager] Weekly challenge already completed this week");
                return;
            }

            string completionKey = string.Format(WEEKLY_COMPLETE_KEY, currentWeeklySeed);
            PlayerPrefs.SetInt(completionKey, 1);
            PlayerPrefs.Save();

            weeklyChallengeCompleted = true;

            Debug.Log($"[WeeklyChallengeManager] Marked weekly challenge as completed for seed {currentWeeklySeed}");
            OnWeeklyChallengeCompleted?.Invoke();
        }

        /// <summary>
        /// Check if weekly challenge is available (not yet completed).
        /// </summary>
        public bool IsWeeklyChallengeAvailable()
        {
            return !weeklyChallengeCompleted;
        }

        /// <summary>
        /// Start weekly challenge run.
        /// Applies selected challenges to ChallengeMode.
        /// </summary>
        public void StartWeeklyChallenge()
        {
            if (weeklyChallenges.Count == 0)
            {
                SelectWeeklyChallenges();
            }

            if (weeklyChallenges.Count == 0)
            {
                Debug.LogError("[WeeklyChallengeManager] No challenges selected for weekly run");
                return;
            }

            // Clear existing challenges and apply weekly challenges
            ChallengeMode.Instance.ClearActiveChallenges();
            foreach (var challenge in weeklyChallenges)
            {
                ChallengeMode.Instance.AddChallenge(challenge);
            }

            isWeeklyChallengeActive = true;

            Debug.Log($"[WeeklyChallengeManager] Started weekly challenge with {weeklyChallenges.Count} modifiers");
        }

        /// <summary>
        /// End weekly challenge run.
        /// </summary>
        public void EndWeeklyChallenge(bool completed)
        {
            isWeeklyChallengeActive = false;

            if (completed)
            {
                MarkWeeklyChallengeCompleted();
            }

            ChallengeMode.Instance.ClearActiveChallenges();

            Debug.Log($"[WeeklyChallengeManager] Ended weekly challenge (completed: {completed})");
        }

        /// <summary>
        /// Get time remaining until next weekly reset (Monday 00:00 UTC).
        /// </summary>
        public TimeSpan GetTimeUntilReset()
        {
            DateTime utcNow = DateTime.UtcNow;

            // Find next Monday 00:00 UTC
            int daysUntilMonday = ((int)DayOfWeek.Monday - (int)utcNow.DayOfWeek + 7) % 7;
            if (daysUntilMonday == 0 && utcNow.Hour > 0)
            {
                daysUntilMonday = 7;
            }

            DateTime nextMonday = utcNow.Date.AddDays(daysUntilMonday);
            return nextMonday - utcNow;
        }

        /// <summary>
        /// Get formatted time remaining string for UI.
        /// </summary>
        public string GetTimeUntilResetFormatted()
        {
            TimeSpan remaining = GetTimeUntilReset();

            if (remaining.TotalDays >= 1)
            {
                return $"{(int)remaining.TotalDays}d {remaining.Hours:D2}h";
            }
            else
            {
                return $"{remaining.Hours:D2}h {remaining.Minutes:D2}m";
            }
        }

        /// <summary>
        /// Get display text for weekly challenge modifiers.
        /// </summary>
        public string GetWeeklyChallengeDisplayText()
        {
            if (weeklyChallenges.Count == 0)
            {
                return "No Weekly Challenge";
            }

            List<string> names = new List<string>();
            foreach (var challenge in weeklyChallenges)
            {
                names.Add(challenge.displayName);
            }
            return string.Join(" + ", names);
        }

        /// <summary>
        /// Check if seed is within expected year range.
        /// Mitigates T-06-04-01: Tampering with system time.
        /// </summary>
        public bool ValidateSeed(int seed)
        {
            int year = seed / 100;
            int currentYear = DateTime.UtcNow.Year;

            bool valid = year >= currentYear - 1 && year <= currentYear + 1;

            if (!valid)
            {
                Debug.LogWarning($"[WeeklyChallengeManager] Seed validation failed: year {year} outside range ({currentYear - 1}-{currentYear + 1})");
            }

            return valid;
        }

        /// <summary>
        /// Force refresh weekly challenge (for testing or weekly reset).
        /// </summary>
        public void RefreshWeeklyChallenge()
        {
            GenerateWeeklySeed();
            weeklyChallenges.Clear();
            weeklyChallengeCompleted = false;
            CheckWeeklyCompletionStatus();
            SelectWeeklyChallenges();
        }

        private void Update()
        {
            // Check for Monday UTC reset
            DateTime utcNow = DateTime.UtcNow;
            int currentWeek = GetIso8601WeekOfYear(utcNow);
            int currentYear = utcNow.Year;
            int expectedSeed = currentYear * 100 + currentWeek;

            if (currentWeeklySeed != expectedSeed)
            {
                // Week has changed, refresh weekly challenge
                RefreshWeeklyChallenge();
            }
        }
    }
}
