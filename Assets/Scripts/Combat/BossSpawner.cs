using UnityEngine;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Handles boss spawning at level milestones.
    /// </summary>
    public class BossSpawner : MonoBehaviour
    {
        public static BossSpawner Instance { get; private set; }

        [Header("Boss Prefabs")]
        public GameObject[] bossPrefabs; // 10 bosses, index matches level 0-9

        private BossEncounter _activeBoss;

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
            LevelManager.OnLevelStarted += OnLevelStarted;
        }

        private void OnDestroy()
        {
            LevelManager.OnLevelStarted -= OnLevelStarted;
        }

        private void OnLevelStarted(int levelNumber)
        {
            // Every level has a boss
            SpawnBossForLevel(levelNumber);
        }

        /// <summary>
        /// Spawn the appropriate boss for the given level.
        /// </summary>
        public BossEncounter SpawnBossForLevel(int levelNumber)
        {
            if (levelNumber < 0 || levelNumber >= bossPrefabs.Length)
            {
                Debug.LogWarning($"No boss prefab configured for level {levelNumber}");
                return null;
            }

            if (_activeBoss != null)
            {
                Destroy(_activeBoss.gameObject);
            }

            GameObject bossPrefab = bossPrefabs[levelNumber];
            if (bossPrefab == null)
            {
                Debug.LogWarning($"Boss prefab for level {levelNumber} is null");
                return null;
            }

            // Spawn at default boss position
            Vector3 spawnPosition = new Vector3(0, 0, 100f);
            GameObject bossObject = Instantiate(bossPrefab, spawnPosition, Quaternion.identity);
            
            _activeBoss = bossObject.GetComponent<BossEncounter>();
            if (_activeBoss != null)
            {
                _activeBoss.bossLevel = levelNumber;
                
                // Apply difficulty scaling
                float levelMultiplier = DifficultyManager.Instance.GetDifficultyForLevel(levelNumber);
                float bossMultiplier = DifficultyManager.Instance.GetBossMultiplier(levelNumber);
                float totalMultiplier = levelMultiplier * bossMultiplier;

                var hitDetection = bossObject.GetComponent<HitDetection>();
                if (hitDetection != null)
                {
                    hitDetection.maxHealth = Mathf.Round(hitDetection.maxHealth * totalMultiplier);
                    hitDetection.currentHealth = hitDetection.maxHealth;
                }

                Debug.Log($"Spawned boss for level {levelNumber} with multiplier: {totalMultiplier:F2}");
            }

            return _activeBoss;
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
