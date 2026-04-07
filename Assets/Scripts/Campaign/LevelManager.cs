using UnityEngine;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using SciFiRogueLite.Core;
using SciFiRogueLite.Audio;
using SciFiRogueLite.Data;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Campaign
{
	/// <summary>
	/// Manages 10-level campaign progression and level loading.
	/// Per D-05 (REVISED): Boss at each level end (levels 0-9) to satisfy LVL-04.
	/// Milestone bosses at levels 3, 6, 9 receive additional spotlight.
	/// Per D-18: Triggers biome ambience on level start.
	/// </summary>
public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Settings")]
        public int currentLevel = 0;
        public int totalLevels = 10;
        public float averageLevelDuration = 15f; // Minutes

        [Header("Biome Data")]
        [Tooltip("BiomeData assets for each level (indexed by level number)")]
        public BiomeData[] biomeDataAssets;

        public List<LevelData> levels = new List<LevelData>();
        private int _maxUnlockedLevel = 0;

        public event System.Action<int> OnLevelStarted;
        public event System.Action<int> OnLevelCompleted;
        public event System.Action<int> OnLevelUnlocked;

        private const string PERSISTENCE_KEY = "CampaignProgress";
        private const string VALIDATION_HASH_KEY = "CampaignProgressHash";
        private const string SECRET_SALT = "SFRG_LVL_2026";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            LoadProgress();
            InitializeLevels();
            
            // Hook boss defeat event
            BossEncounter.OnBossDefeated += OnBossDefeated;
        }

        private void OnDestroy()
        {
            BossEncounter.OnBossDefeated -= OnBossDefeated;
        }

	private void InitializeLevels()
	{
		levels.Clear();

		// 10 defined biomes per CONTEXT.md D-19
		// Per D-05 REVISED: All levels have boss encounters (per LVL-04)
		// Milestone levels (3, 6, 9) receive additional spotlight
		levels.Add(new LevelData { levelNumber = 0, name = "Industrial Deck", biome = BiomeType.IndustrialDeck, difficulty = 1.0f, enemiesPerRoom = 2, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 1, name = "Hydroponics", biome = BiomeType.Hydroponics, difficulty = 1.15f, enemiesPerRoom = 3, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 2, name = "Reactor Core", biome = BiomeType.ReactorCore, difficulty = 1.3f, enemiesPerRoom = 3, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 3, name = "Crew Quarters", biome = BiomeType.CrewQuarters, difficulty = 1.5f, enemiesPerRoom = 4, bossLevel = true }); // Tier 1 boss (milestone)
		levels.Add(new LevelData { levelNumber = 4, name = "Research Lab", biome = BiomeType.ResearchLab, difficulty = 1.75f, enemiesPerRoom = 4, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 5, name = "Storage Bay", biome = BiomeType.StorageBay, difficulty = 2.0f, enemiesPerRoom = 4, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 6, name = "Command Bridge", biome = BiomeType.CommandBridge, difficulty = 2.3f, enemiesPerRoom = 5, bossLevel = true }); // Tier 2 boss (milestone)
		levels.Add(new LevelData { levelNumber = 7, name = "Alien Nest", biome = BiomeType.AlienNest, difficulty = 2.6f, enemiesPerRoom = 5, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 8, name = "Engine Room", biome = BiomeType.EngineRoom, difficulty = 2.9f, enemiesPerRoom = 5, bossLevel = true });
		levels.Add(new LevelData { levelNumber = 9, name = "Final Core", biome = BiomeType.FinalCore, difficulty = 3.2f, enemiesPerRoom = 6, bossLevel = true }); // Tier 3 boss (final, milestone)
	}

        private void OnBossDefeated(int defeatedLevel)
        {
            if (defeatedLevel == currentLevel && currentLevel < totalLevels - 1)
            {
                UnlockNextLevel();
            }
            
            CompleteCurrentLevel();
        }

/// <summary>
/// Check if a level is unlocked.
/// </summary>
public bool IsLevelUnlocked(int levelNumber)
{
return levelNumber >= 0 && levelNumber <= _maxUnlockedLevel;
}

	/// <summary>
	/// Check if a level has a boss encounter.
	/// Per D-05 (REVISED): All levels have bosses (levels 0-9).
	/// </summary>
	public bool IsBossLevel(int levelNumber)
	{
		return levelNumber >= 0 && levelNumber <= 9;
	}

	/// <summary>
	/// Check if a level is a milestone boss level (receives special spotlight).
	/// Milestone levels: 3, 6, 9 (per D-05 REVISED).
	/// </summary>
	public bool IsMilestoneBossLevel(int levelNumber)
	{
		return levelNumber == 3 || levelNumber == 6 || levelNumber == 9;
	}

	/// <summary>
	/// Check if this is the final boss level.
	/// Per D-06: Final boss at level 9.
	/// </summary>
	public bool IsFinalBossLevel(int levelNumber)
	{
		return levelNumber == 9;
	}

        /// <summary>
        /// Get current maximum unlocked level.
        /// </summary>
        public int GetCurrentMaxLevel()
        {
            return _maxUnlockedLevel;
        }

        /// <summary>
        /// Unlock the next level in sequence.
        /// </summary>
        public void UnlockNextLevel()
        {
            if (_maxUnlockedLevel < totalLevels - 1)
            {
                _maxUnlockedLevel++;
                OnLevelUnlocked?.Invoke(_maxUnlockedLevel);
                SaveProgress();
                Debug.Log($"Unlocked level {_maxUnlockedLevel}");
            }
        }

        /// <summary>
        /// Start a specific level.
        /// </summary>
        public bool StartLevel(int levelNumber)
        {
            if (!IsLevelUnlocked(levelNumber))
            {
                Debug.LogWarning($"Cannot start locked level {levelNumber}");
                return false;
            }

            currentLevel = levelNumber;
            OnLevelStarted?.Invoke(levelNumber);
            Debug.Log($"Starting level {levelNumber}: {levels[levelNumber].name}");
            
            // Trigger biome ambience
            PlayBiomeAmbience(levelNumber);
            
            return true;
        }

        /// <summary>
        /// Play biome ambience for the specified level.
        /// Per D-18: Uses BiomeData.ambientLoop from Phase 1.
        /// </summary>
        private void PlayBiomeAmbience(int levelNumber)
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("[LevelManager] AudioManager not found - cannot play biome ambience");
                return;
            }

            if (biomeDataAssets == null || levelNumber < 0 || levelNumber >= biomeDataAssets.Length)
            {
                Debug.LogWarning($"[LevelManager] No BiomeData for level {levelNumber} - stopping ambience");
                AudioManager.Instance.PlayAmbience(null);
                return;
            }

            BiomeData biomeData = biomeDataAssets[levelNumber];
            if (biomeData == null)
            {
                Debug.LogWarning($"[LevelManager] BiomeData asset at index {levelNumber} is null");
                AudioManager.Instance.PlayAmbience(null);
                return;
            }

            AudioManager.Instance.PlayAmbience(biomeData);
            Debug.Log($"[LevelManager] Playing ambience for biome: {biomeData.displayName}");
        }

        /// <summary>
        /// Complete the current level.
        /// </summary>
        public void CompleteCurrentLevel()
        {
            OnLevelCompleted?.Invoke(currentLevel);
            Debug.Log($"Completed level {currentLevel}");
        }

        /// <summary>
        /// Load persisted progress with hash validation.
        /// </summary>
        private void LoadProgress()
        {
            if (PlayerPrefs.HasKey(PERSISTENCE_KEY) && PlayerPrefs.HasKey(VALIDATION_HASH_KEY))
            {
                int storedLevel = PlayerPrefs.GetInt(PERSISTENCE_KEY, 0);
                string storedHash = PlayerPrefs.GetString(VALIDATION_HASH_KEY, "");
                string expectedHash = GenerateValidationHash(storedLevel);

                if (storedHash == expectedHash)
                {
                    _maxUnlockedLevel = Mathf.Clamp(storedLevel, 0, totalLevels - 1);
                    Debug.Log($"Loaded campaign progress: max unlocked level {_maxUnlockedLevel}");
                    return;
                }
                
                Debug.LogWarning("Invalid progress hash detected - resetting campaign progress");
            }
            
            // Default: only level 0 unlocked
            _maxUnlockedLevel = 0;
            SaveProgress();
        }

        /// <summary>
        /// Save progress with anti-tamper hash.
        /// </summary>
        private void SaveProgress()
        {
            PlayerPrefs.SetInt(PERSISTENCE_KEY, _maxUnlockedLevel);
            PlayerPrefs.SetString(VALIDATION_HASH_KEY, GenerateValidationHash(_maxUnlockedLevel));
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Generate validation hash for progress value.
        /// </summary>
        private string GenerateValidationHash(int value)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes($"{SECRET_SALT}:{value}");
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                foreach (byte b in hash) builder.Append(b.ToString("x2"));
                return builder.ToString().Substring(0, 16);
            }
        }

        /// <summary>
        /// Reset all campaign progress to default state.
        /// </summary>
        public void ResetProgress()
        {
            _maxUnlockedLevel = 0;
            currentLevel = 0;
            SaveProgress();
            Debug.Log("Campaign progress reset");
        }
    }

    /// <summary>
    /// Data structure for individual level configuration.
    /// </summary>
    [System.Serializable]
    public class LevelData
    {
        public int levelNumber;
        public string name;
        public BiomeType biome;
        public float difficulty;
        public int enemiesPerRoom;
        public bool bossLevel;
    }

}