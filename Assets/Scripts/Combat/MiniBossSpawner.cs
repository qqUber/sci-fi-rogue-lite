using UnityEngine;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Handles adaptive mini-boss spawning based on player performance.
    /// Per D-05 (REVISED): Mini-bosses spawn between regular enemies, not replacing level bosses.
    /// Spawns on non-milestone levels when player is performing well.
    /// </summary>
    public class MiniBossSpawner : MonoBehaviour
    {
        public static MiniBossSpawner Instance { get; private set; }

        [Header("Mini-Boss Settings")]
        [Tooltip("Base chance for mini-boss to spawn (0.0 - 1.0)")]
        [Range(0f, 0.3f)]
        public float miniBossChance = 0.15f;

        [Tooltip("Performance threshold for mini-boss spawning (0.0 - 1.0)")]
        [Range(0f, 1f)]
        public float performanceThreshold = 0.6f;

        [Tooltip("Tier offset for mini-boss (uses lower tier than level boss)")]
        public int miniBossTierOffset = 1;

        [Header("Spawn Limits")]
        [Tooltip("Maximum mini-boss spawns per level")]
        public int maxMiniBossPerLevel = 2;

        [Tooltip("Minimum time between mini-boss spawns (seconds)")]
        public float spawnCooldown = 120f;

        [Header("Boss Data")]
        [Tooltip("Tier 1 mini-boss options")]
        public BossData[] tier1MiniBosses;

        [Tooltip("Tier 2 mini-boss options")]
        public BossData[] tier2MiniBosses;

        [Tooltip("Tier 3 mini-boss options")]
        public BossData[] tier3MiniBosses;

        [Header("Spawn Point")]
        [Tooltip("Spawn point for mini-bosses")]
        public Transform spawnPoint;

        private int _miniBossesSpawnedThisLevel = 0;
        private float _lastMiniBossSpawnTime = 0f;
        private bool _isActive = true;

        /// <summary>
        /// Event invoked when a mini-boss is spawned.
        /// </summary>
        public event System.Action<BossEncounter> OnMiniBossSpawned;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Subscribe to level events
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnLevelStarted += OnLevelStarted;
        }
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnLevelStarted -= OnLevelStarted;
        }
    }

        private void OnLevelStarted(int levelNumber)
        {
            // Reset counters for new level
            _miniBossesSpawnedThisLevel = 0;
            _lastMiniBossSpawnTime = 0f;
            _isActive = true;
        }

        /// <summary>
        /// Check if a mini-boss can spawn based on current conditions.
        /// </summary>
        public bool CanSpawnMiniBoss(int levelNumber)
        {
            if (!_isActive) return false;
            
            // No mini-bosses on milestone levels (boss gets spotlight)
            if (IsMilestoneLevel(levelNumber))
            {
                return false;
            }

            // Check spawn limits
            if (_miniBossesSpawnedThisLevel >= maxMiniBossPerLevel)
            {
                return false;
            }

            // Check cooldown
            if (Time.time - _lastMiniBossSpawnTime < spawnCooldown)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Attempt to spawn a mini-boss based on player performance.
        /// </summary>
        public BossEncounter TrySpawnMiniBoss(int levelNumber, float performanceScore)
        {
            if (!CanSpawnMiniBoss(levelNumber))
            {
                return null;
            }

            // Performance score must exceed threshold
            if (performanceScore < performanceThreshold)
            {
                return null;
            }

            // Calculate spawn chance based on performance
            float adjustedChance = miniBossChance * performanceScore;
            
            if (Random.value > adjustedChance)
            {
                return null;
            }

            return SpawnMiniBossForLevel(levelNumber);
        }

        /// <summary>
        /// Spawn a mini-boss appropriate for the given level.
        /// </summary>
        public BossEncounter SpawnMiniBossForLevel(int levelNumber)
        {
            BossData miniBossData = GetMiniBossDataForLevel(levelNumber);
            if (miniBossData == null)
            {
                Debug.LogWarning($"No mini-boss defined for level {levelNumber}");
                return null;
            }

            BossEncounter encounter = SpawnMiniBoss(miniBossData, levelNumber);
            
            if (encounter != null)
            {
                _miniBossesSpawnedThisLevel++;
                _lastMiniBossSpawnTime = Time.time;
            }

            return encounter;
        }

        /// <summary>
        /// Get mini-boss data for the specified level (uses lower tier than level boss).
        /// </summary>
        private BossData GetMiniBossDataForLevel(int levelNumber)
        {
            int levelTier = GetLevelTier(levelNumber);
            int miniBossTier = Mathf.Max(1, levelTier - miniBossTierOffset);

            BossData[] tierMiniBosses;
            switch (miniBossTier)
            {
                case 1:
                    tierMiniBosses = tier1MiniBosses;
                    break;
                case 2:
                    tierMiniBosses = tier2MiniBosses;
                    break;
                case 3:
                    tierMiniBosses = tier3MiniBosses;
                    break;
                default:
                    return null;
            }

            if (tierMiniBosses == null || tierMiniBosses.Length == 0)
            {
                Debug.LogWarning($"No mini-bosses configured for tier {miniBossTier}");
                return null;
            }

            return tierMiniBosses[Random.Range(0, tierMiniBosses.Length)];
        }

        /// <summary>
        /// Spawn a specific mini-boss.
        /// </summary>
        private BossEncounter SpawnMiniBoss(BossData data, int levelNumber)
        {
            if (data == null || data.bossPrefab == null)
            {
                Debug.LogError("Cannot spawn mini-boss with null data or prefab");
                return null;
            }

            Vector3 spawnPosition = spawnPoint != null 
                ? spawnPoint.position + Random.insideUnitSphere * 3f 
                : new Vector3(Random.Range(-5f, 5f), 0, Random.Range(95f, 105f));

            spawnPosition.y = 0; // Keep on ground level

            GameObject miniBossObj = Instantiate(data.bossPrefab, spawnPosition, Quaternion.identity);
            BossEncounter encounter = miniBossObj.GetComponent<BossEncounter>();

            if (encounter == null)
            {
                Debug.LogError($"Mini-boss prefab {data.bossPrefab.name} has no BossEncounter component");
                Destroy(miniBossObj);
                return null;
            }

            // Initialize with data
            encounter.Initialize(data);
            encounter.bossLevel = levelNumber;

            // Apply reduced difficulty scaling (mini-bosses are weaker than level bosses)
            if (DifficultyManager.Instance != null)
            {
                float levelMultiplier = DifficultyManager.Instance.GetDifficultyForLevel(levelNumber);
                float miniBossMultiplier = 0.8f; // Mini-bosses are 80% strength of regular bosses
                float totalMultiplier = levelMultiplier * miniBossMultiplier;

                var hitDetection = miniBossObj.GetComponent<HitDetection>();
                if (hitDetection != null)
                {
                    hitDetection.maxHealth = Mathf.Round(hitDetection.maxHealth * totalMultiplier);
                    hitDetection.currentHealth = hitDetection.maxHealth;
                }
            }

            OnMiniBossSpawned?.Invoke(encounter);
            Debug.Log($"Spawned mini-boss: {data.bossName} (Tier {data.tier}, Level {levelNumber})");

            return encounter;
        }

        /// <summary>
        /// Get the tier for a given level.
        /// </summary>
        private int GetLevelTier(int levelNumber)
        {
            if (levelNumber >= 9) return 3;
            if (levelNumber >= 6) return 2;
            if (levelNumber >= 3) return 1;
            return 1;
        }

        /// <summary>
        /// Check if level is a milestone level.
        /// </summary>
        private bool IsMilestoneLevel(int levelNumber)
        {
            return levelNumber == 3 || levelNumber == 6 || levelNumber == 9;
        }

        /// <summary>
        /// Get player performance score (0.0 - 1.0).
        /// Considers: health remaining, damage dealt, clear time.
        /// </summary>
        public float GetPlayerPerformance()
        {
            // This would integrate with a PerformanceTracker system
            // For now, return a placeholder that can be hooked up later
            // Real implementation would check:
            // - Player health percentage
            // - Damage dealt vs expected
            // - Clear time vs expected
            
            return 0.5f; // Default moderate performance
        }

        /// <summary>
        /// Enable or disable mini-boss spawning.
        /// </summary>
        public void SetActive(bool active)
        {
            _isActive = active;
        }

        /// <summary>
        /// Get current mini-boss spawn count for this level.
        /// </summary>
        public int GetMiniBossSpawnCount()
        {
            return _miniBossesSpawnedThisLevel;
        }
    }
}
