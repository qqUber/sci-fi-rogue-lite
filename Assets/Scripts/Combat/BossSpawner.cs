using UnityEngine;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
/// <summary>
/// Handles boss spawning at level milestones.
/// Per D-05 (REVISED): Boss at each level end (levels 0-9) to satisfy LVL-04.
/// Milestone bosses at levels 3, 6, 9 receive additional spotlight (unique visuals, higher difficulty tiers).
/// Per D-06: Final boss at level 9.
/// Per D-07: Tier-appropriate bosses (Early/Mid/Late game).
/// </summary>
    public class BossSpawner : MonoBehaviour
    {
        public static BossSpawner Instance { get; private set; }

        [Header("Boss Data")]
        [Tooltip("Tier 1 bosses (Early game, levels 3-5)")]
        public BossData[] tier1Bosses;

        [Tooltip("Tier 2 bosses (Mid game, levels 6-8)")]
        public BossData[] tier2Bosses;

        [Tooltip("Tier 3 bosses (Late game, levels 9-10)")]
        public BossData[] tier3Bosses;

        [Header("Spawn Settings")]
        [Tooltip("Spawn point transform")]
        public Transform spawnPoint;

        [Tooltip("Delay before boss spawns after level start")]
        public float spawnDelay = 2f;

        [Tooltip("Visual effect played on spawn")]
        public GameObject spawnEffect;

	[Header("Level Configuration")]
	[Tooltip("Level numbers where bosses spawn (per D-05 REVISED: all levels 0-9)")]
	public int[] bossLevels = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

	[Header("Milestone Bosses")]
	[Tooltip("Milestone levels (3, 6, 9) receive special boss variants and additional spotlight")]
	public int[] milestoneLevels = { 3, 6, 9 };

        private BossEncounter _activeBoss;
        private bool _bossSpawnedForCurrentLevel = false;

        /// <summary>
        /// Event invoked when a boss is spawned.
        /// </summary>
        public event System.Action<BossEncounter> OnBossSpawned;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Subscribe to level start event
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
            _bossSpawnedForCurrentLevel = false;

            // Check if this is a boss level
            if (!IsBossLevel(levelNumber))
            {
                return;
            }

            // Spawn boss with delay
            StartCoroutine(SpawnBossWithDelay(levelNumber, spawnDelay));
        }

        /// <summary>
        /// Check if a level has a boss encounter.
        /// </summary>
        public bool IsBossLevel(int levelNumber)
        {
            foreach (int bossLevel in bossLevels)
            {
                if (levelNumber == bossLevel) return true;
            }
            return false;
        }

        private System.Collections.IEnumerator SpawnBossWithDelay(int levelNumber, float delay)
        {
            yield return new UnityEngine.WaitForSeconds(delay);

            if (!_bossSpawnedForCurrentLevel)
            {
                SpawnBossForLevel(levelNumber);
                _bossSpawnedForCurrentLevel = true;
            }
        }

        /// <summary>
        /// Spawn boss appropriate for the given level.
        /// </summary>
        public BossEncounter SpawnBossForLevel(int levelNumber)
        {
            BossData bossData = GetBossDataForLevel(levelNumber);
            if (bossData == null)
            {
                Debug.LogWarning($"No boss defined for level {levelNumber}");
                return null;
            }

            return SpawnBoss(bossData, levelNumber);
        }

        /// <summary>
        /// Get boss data for the specified level based on tier.
        /// </summary>
        private BossData GetBossDataForLevel(int levelNumber)
        {
            BossData[] tierBosses;
            int tier = GetBossTierForLevel(levelNumber);

            switch (tier)
            {
                case 1:
                    tierBosses = tier1Bosses;
                    break;
                case 2:
                    tierBosses = tier2Bosses;
                    break;
                case 3:
                    tierBosses = tier3Bosses;
                    break;
                default:
                    return null;
            }

            if (tierBosses == null || tierBosses.Length == 0)
            {
                Debug.LogError($"No bosses configured for tier {tier} at level {levelNumber}");
                return null;
            }

            // Random selection from tier for replayability
            return tierBosses[Random.Range(0, tierBosses.Length)];
        }

        /// <summary>
        /// Spawn a specific boss by data.
        /// </summary>
        public BossEncounter SpawnBoss(BossData data, int levelNumber)
        {
            if (data == null)
            {
                Debug.LogError("Cannot spawn boss with null data");
                return null;
            }

            if (data.bossPrefab == null)
            {
                Debug.LogError($"Boss {data.bossName} has no prefab assigned");
                return null;
            }

            // Clean up existing boss if any
            if (_activeBoss != null)
            {
                Destroy(_activeBoss.gameObject);
                _activeBoss = null;
            }

            // Determine spawn position
            Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : new Vector3(0, 0, 100f);

            // Play spawn effect
            if (spawnEffect != null)
            {
                Object.Instantiate(spawnEffect, spawnPosition, Quaternion.identity);
            }

            // Spawn boss prefab
            GameObject bossObj = Object.Instantiate(data.bossPrefab, spawnPosition, Quaternion.identity);
            BossEncounter encounter = bossObj.GetComponent<BossEncounter>();

            if (encounter == null)
            {
                Debug.LogError($"Boss prefab {data.bossPrefab.name} has no BossEncounter component");
                Object.Destroy(bossObj);
                return null;
            }

            // Initialize boss with data
            encounter.Initialize(data);
            encounter.bossLevel = levelNumber;

            // Apply difficulty scaling per D-07
            if (DifficultyManager.Instance != null)
            {
                float levelMultiplier = DifficultyManager.Instance.GetDifficultyForLevel(levelNumber);
                float bossMultiplier = DifficultyManager.Instance.GetBossMultiplier(levelNumber);
                float totalMultiplier = levelMultiplier * bossMultiplier;

                var hitDetection = bossObj.GetComponent<HitDetection>();
                if (hitDetection != null)
                {
                    hitDetection.maxHealth = Mathf.Round(hitDetection.maxHealth * totalMultiplier);
                    hitDetection.currentHealth = hitDetection.maxHealth;
                }
            }

		_activeBoss = encounter;
		OnBossSpawned?.Invoke(encounter);

		bool isFinalBoss = IsFinalBossLevel(levelNumber);
		bool isMilestone = IsMilestoneLevel(levelNumber);
		Debug.Log($"Spawned boss: {data.bossName} (Tier {data.tier}, Level {levelNumber}){(isMilestone ? " [MILESTONE]" : "")}{(isFinalBoss ? " [FINAL BOSS]" : "")}");

		return encounter;
        }

	/// <summary>
	/// Get the tier of boss that would spawn on the given level.
	/// Per D-05 REVISED: All levels 0-9 have bosses.
	/// Milestone levels (3, 6, 9) use tier-locked special variants.
	/// </summary>
	public int GetBossTierForLevel(int levelNumber)
	{
		if (levelNumber >= 9) return 3; // Late game (includes final boss)
		if (levelNumber >= 6) return 2; // Mid game
		if (levelNumber >= 3) return 1; // Early game
		return 1; // Default tier 1 for levels 0-2
	}

	/// <summary>
	/// Check if a level is a milestone boss level (receives special spotlight).
	/// Milestone levels: 3, 6, 9 (per D-05 REVISED).
	/// </summary>
	public bool IsMilestoneLevel(int levelNumber)
	{
		foreach (int milestoneLevel in milestoneLevels)
		{
			if (levelNumber == milestoneLevel) return true;
		}
		return false;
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
        /// Get the currently active boss (if any).
        /// </summary>
        public BossEncounter GetActiveBoss()
        {
            return _activeBoss;
        }

        /// <summary>
        /// Check if there is an active boss alive.
        /// </summary>
        public bool HasActiveBoss()
        {
            return _activeBoss != null && _activeBoss.Health > 0;
        }
    }
}
