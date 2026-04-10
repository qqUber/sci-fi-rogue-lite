using UnityEngine;
using System.Collections.Generic;
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX
using Steamworks;
#endif
using SciFiRogueLite.Progression;
using SciFiRogueLite.Story;
using SciFiRogueLite.Secrets;

namespace SciFiRogueLite.Achievements
{
    /// <summary>
    /// Achievement system for tracking unlocks, Steam sync, and persistence.
    /// </summary>
    public class AchievementSystem : MonoBehaviour
    {
        public static AchievementSystem Instance { get; private set; }

        [Header("Dependencies")]
        public SaveManager saveManager;
        public SecretTracker secretTracker;

        private HashSet<string> unlockedAchievements = new HashSet<string>();
        private Dictionary<string, int> achievementProgress = new Dictionary<string, int>();
        private Dictionary<string, AchievementData> achievementMap;

        public event System.Action<AchievementData> OnAchievementUnlocked;

        #region Initialization

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load achievement definitions
            achievementMap = AchievementDefinitions.GetAchievementMap();

            // Load saved achievement state
            LoadAchievementState();
        }

    private void Start()
    {
        // Subscribe to game events for achievement triggers
        SubscribeToEvents();

#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX
        // When Steam initializes, sync all achievements
        SciFiRogueLite.Steam.SteamManager.OnSteamInitialized += OnSteamReady;
#endif
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX
        SciFiRogueLite.Steam.SteamManager.OnSteamInitialized -= OnSteamReady;
#endif
    }
        
        private void OnSteamReady()
        {
            // Sync all achievements when Steam becomes available
            SyncAllToSteam();
        }

        #endregion

        #region Event Subscriptions

        private void SubscribeToEvents()
        {
            // Subscribe to wave completion events
            var waveManager = Object.FindAnyObjectByType<Waves.WaveManager>();
            if (waveManager != null)
            {
                waveManager.OnWaveComplete += HandleWaveComplete;
            }

            // Subscribe to run completion events
            var progressionManager = Object.FindAnyObjectByType<ProgressionManager>();
            if (progressionManager != null)
            {
                progressionManager.OnRunComplete += HandleRunComplete;
            }

            // Subscribe to secret discovery
            if (secretTracker != null)
            {
                secretTracker.OnSecretDiscovered += HandleSecretDiscovered;
            }
        }

        private void UnsubscribeFromEvents()
        {
            var waveManager = Object.FindAnyObjectByType<Waves.WaveManager>();
            if (waveManager != null)
            {
                waveManager.OnWaveComplete -= HandleWaveComplete;
            }

            var progressionManager = Object.FindAnyObjectByType<ProgressionManager>();
            if (progressionManager != null)
            {
                progressionManager.OnRunComplete -= HandleRunComplete;
            }

            if (secretTracker != null)
            {
                secretTracker.OnSecretDiscovered -= HandleSecretDiscovered;
            }
        }

        #endregion

        #region Achievement Triggers

        private void HandleWaveComplete(int waveNumber, bool isEndless)
        {
            if (!isEndless)
            {
                // Standard wave completions
                if (waveNumber >= 1)
                {
                    UnlockAchievement("WAVE_COMPLETE_1");
                }
                if (waveNumber >= 5)
                {
                    UnlockAchievement("WAVE_COMPLETE_5");
                }
            }
            else
            {
                // Endless mode achievements
                if (waveNumber >= 5)
                {
                    UnlockAchievement("ENDLESS_5");
                }
                if (waveNumber >= 10)
                {
                    UnlockAchievement("ENDLESS_10");
                }
            }
        }

        private void HandleRunComplete(bool victory, bool tookDamage, float time, bool usedUpgrades)
        {
            if (victory)
            {
                UnlockAchievement("FIRST_WIN");

                if (!tookDamage)
                {
                    UnlockAchievement("NO_DAMAGE");
                }

                if (time < 300f) // 5 minutes
                {
                    UnlockAchievement("SPEED_RUN");
                }

                if (!usedUpgrades)
                {
                    UnlockAchievement("NO_UPGRADES");
                }

                // Check total runs
                var progression = Object.FindAnyObjectByType<ProgressionManager>();
                if (progression != null && progression.totalRuns >= 10)
                {
                    UnlockAchievement("RUNS_10");
                }
            }
        }

        private void HandleSecretDiscovered(string secretId)
        {
            if (secretTracker != null && secretTracker.GetAllSecretsDiscovered())
            {
                UnlockAchievement("SECRETS_ALL");
            }
        }

        public void OnBossDefeated()
        {
            UnlockAchievement("BOSS_KILL");
        }

        public void OnChallengeComplete()
        {
            UnlockAchievement("CHALLENGE_COMPLETE");
        }

        #endregion

        #region Public API

        /// <summary>
        /// Unlock an achievement by ID.
        /// </summary>
        public void UnlockAchievement(string achievementId)
        {
            if (unlockedAchievements.Contains(achievementId))
            {
                return;
            }

            if (!achievementMap.ContainsKey(achievementId))
            {
                Debug.LogWarning($"[AchievementSystem] Unknown achievement ID: {achievementId}");
                return;
            }

            unlockedAchievements.Add(achievementId);
            var achievement = achievementMap[achievementId];

            Debug.Log($"[AchievementSystem] Unlocked: {achievement.name}");
            OnAchievementUnlocked?.Invoke(achievement);

            // Sync with Steam if available
            SyncToSteam(achievement);

            // Save achievement state
            SaveAchievementState();
        }

        /// <summary>
        /// Check if achievement is unlocked.
        /// </summary>
        public bool IsAchievementUnlocked(string achievementId)
        {
            return unlockedAchievements.Contains(achievementId);
        }

        /// <summary>
        /// Get achievement data by ID.
        /// </summary>
        public AchievementData GetAchievement(string achievementId)
        {
            return achievementMap.ContainsKey(achievementId) ? achievementMap[achievementId] : null;
        }

        /// <summary>
        /// Get all achievements with their unlock status.
        /// </summary>
        public List<AchievementData> GetAllAchievementsWithStatus()
        {
            var achievements = AchievementDefinitions.GetAllAchievements();
            foreach (var achievement in achievements)
            {
                achievement.isUnlocked = IsAchievementUnlocked(achievement.id);
            }
            return achievements;
        }

        /// <summary>
        /// Get unlock progress (unlocked / total).
        /// </summary>
        public (int unlocked, int total) GetProgress()
        {
            int total = achievementMap.Count;
            int unlocked = unlockedAchievements.Count;
            return (unlocked, total);
        }

        #endregion

    #region Steam Integration

#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX
    private void SyncToSteam(AchievementData achievement)
    {
        if (SciFiRogueLite.Steam.SteamManager.IsInitialized)
        {
            try
            {
                SteamUserStats.SetAchievement(achievement.steamId);
                SteamUserStats.StoreStats();
                Debug.Log($"[AchievementSystem] Steam achievement synced: {achievement.steamId}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AchievementSystem] Failed to sync to Steam: {e.Message}");
            }
        }
        else
        {
            Debug.Log("[AchievementSystem] Steam not initialized, achievement queued for later sync");
        }
    }

    /// <summary>
    /// Sync all unlocked achievements to Steam (call on Steam initialization).
    /// </summary>
    public void SyncAllToSteam()
    {
        if (!SciFiRogueLite.Steam.SteamManager.IsInitialized)
        {
            return;
        }

        foreach (var achievementId in unlockedAchievements)
        {
            if (achievementMap.ContainsKey(achievementId))
            {
                SyncToSteam(achievementMap[achievementId]);
            }
        }
    }
#else
    private void SyncToSteam(AchievementData achievement)
    {
        // Steam not available on this platform
    }

    public void SyncAllToSteam()
    {
        // Steam not available on this platform
    }
#endif

    #endregion

        #region Persistence

        private void LoadAchievementState()
        {
            if (saveManager == null)
            {
                saveManager = Object.FindAnyObjectByType<SaveManager>();
            }

            if (saveManager == null)
            {
                return;
            }

            var saveData = saveManager.LoadAchievementData();
            if (saveData != null)
            {
                unlockedAchievements = new HashSet<string>(saveData.unlockedAchievements);
                achievementProgress = new Dictionary<string, int>(saveData.achievementProgress);

                Debug.Log($"[AchievementSystem] Loaded {unlockedAchievements.Count} unlocked achievements");
            }
        }

        private void SaveAchievementState()
        {
            if (saveManager == null)
            {
                saveManager = Object.FindAnyObjectByType<SaveManager>();
            }

            if (saveManager == null)
            {
                return;
            }

            var saveData = new AchievementSaveData
            {
                unlockedAchievements = new List<string>(unlockedAchievements),
                achievementProgress = new Dictionary<string, int>(achievementProgress)
            };

            saveManager.SaveAchievementData(saveData);
        }

        #endregion
    }

    #region Supporting Types

    [System.Serializable]
    public class AchievementSaveData
    {
        public List<string> unlockedAchievements = new List<string>();
        public Dictionary<string, int> achievementProgress = new Dictionary<string, int>();
    }

    // Extension to AchievementData for runtime status
    public partial class AchievementData
    {
        public bool isUnlocked;
    }

    #endregion
}
