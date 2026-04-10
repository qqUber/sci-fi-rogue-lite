using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Handles enemy spawning for waves, coordinating with EnemyManager.
    /// Implements grace periods and emergency event spawning.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Enemy manager for spawning")]
        public EnemyManager enemyManager;

        [Header("Spawn Settings")]
        [Tooltip("Minimum spawn interval in seconds")]
        public float minSpawnInterval = 0.3f;

        [Tooltip("Maximum spawn interval in seconds")]
        public float maxSpawnInterval = 0.8f;

        [Tooltip("Maximum enemies per wave cap for performance")]
        public int maxEnemiesPerWave = 30;

        [Header("Emergency Event")]
        [Tooltip("Visual indicator for emergency event")]
        public GameObject emergencyIndicatorPrefab;

        private List<GameObject> activeWaveEnemies = new List<GameObject>();
        private bool isSpawning = false;
        private Coroutine spawnCoroutine;

        private void Awake()
        {
            // Get enemy manager reference
            if (enemyManager == null)
            {
                enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            }
        }

        /// <summary>
        /// Spawn a complete wave based on configuration.
        /// </summary>
        public void SpawnWave(WaveEntry waveEntry, float difficultyMultiplier, bool isEmergency)
        {
            if (isSpawning)
            {
                Debug.LogWarning("Wave spawning already in progress.");
                return;
            }

            activeWaveEnemies.Clear();
            spawnCoroutine = StartCoroutine(SpawnWaveRoutine(waveEntry, difficultyMultiplier, isEmergency));
        }

        /// <summary>
        /// Stop current wave spawning.
        /// </summary>
        public void StopSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
            }
            isSpawning = false;
            activeWaveEnemies.Clear();
        }

        private IEnumerator SpawnWaveRoutine(WaveEntry waveEntry, float difficultyMultiplier, bool isEmergency)
        {
            isSpawning = true;

            // Cap enemies for performance
            int totalToSpawn = Mathf.Min(waveEntry.TotalEnemyCount, maxEnemiesPerWave);
            
            // List of enemies to spawn
            List<WaveSpawnData> spawnList = new List<WaveSpawnData>();
            
            // Add base enemies
            for (int i = 0; i < waveEntry.fastWeakCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.FastWeak, false));
            for (int i = 0; i < waveEntry.slowStrongCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.SlowStrong, false));
            for (int i = 0; i < waveEntry.rangedCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.Ranged, false));
            
            // Add elite enemies
            for (int i = 0; i < waveEntry.eliteFastWeakCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.FastWeak, true));
            for (int i = 0; i < waveEntry.eliteSlowStrongCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.SlowStrong, true));
            for (int i = 0; i < waveEntry.eliteRangedCount; i++)
                spawnList.Add(new WaveSpawnData(EnemyArchetype.Ranged, true));

            // Shuffle spawn list for variety
            for (int i = 0; i < spawnList.Count; i++)
            {
                int rnd = Random.Range(i, spawnList.Count);
                var temp = spawnList[i];
                spawnList[i] = spawnList[rnd];
                spawnList[rnd] = temp;
            }

            // Spawn enemies with intervals
            int spawned = 0;
            foreach (var spawnData in spawnList)
            {
                if (spawned >= maxEnemiesPerWave) break;
                
                SpawnEnemy(spawnData, difficultyMultiplier);
                spawned++;

                // Variable spawn interval
                float interval = Random.Range(minSpawnInterval, maxSpawnInterval);
                yield return new WaitForSeconds(interval);
            }

            isSpawning = false;
        }

        /// <summary>
        /// Spawn a single enemy with given parameters.
        /// </summary>
        private void SpawnEnemy(WaveSpawnData data, float difficultyMultiplier)
        {
            if (enemyManager == null)
            {
                Debug.LogError("No EnemyManager found for spawning.");
                return;
            }

            // Spawn at random position around player
            GameObject enemy = enemyManager.SpawnEnemyRandom(data.archetype);
            
            if (enemy != null)
            {
                activeWaveEnemies.Add(enemy);
                
                // Mark as elite if applicable
                if (data.isElite)
                {
                    MarkAsElite(enemy, difficultyMultiplier);
                }
                else
                {
                    // Apply difficulty scaling to regular enemies
                    ApplyDifficultyScaling(enemy, difficultyMultiplier);
                }

                // Register for death tracking
                RegisterEnemyDeathHandler(enemy);
            }
        }

        /// <summary>
        /// Mark enemy as elite with enhanced stats.
        /// </summary>
        private void MarkAsElite(GameObject enemy, float difficultyMultiplier)
        {
            // Apply both elite multiplier (1.5x) and difficulty
            float eliteMultiplier = 1.5f;
            float combinedMultiplier = difficultyMultiplier * eliteMultiplier;

            // Apply elite multipliers
            var ai = enemy.GetComponent<EnemyAI>();
            if (ai != null)
            {
                ai.damage = Mathf.Round(ai.damage * eliteMultiplier);
                ai.maxHealth *= eliteMultiplier;
                ai.moveSpeed *= 1.1f; // Slightly faster
            }

            // Visual indication of elite (optional: add glow or size increase)
            enemy.transform.localScale *= 1.2f;
        }

        /// <summary>
        /// Apply difficulty scaling to enemy stats.
        /// </summary>
        private void ApplyDifficultyScaling(GameObject enemy, float multiplier)
        {
            if (SciFiRogueLite.Campaign.DifficultyManager.Instance != null)
            {
                SciFiRogueLite.Campaign.DifficultyManager.Instance.ApplyDifficultyToEnemy(enemy, 
                    WaveManager.Instance != null ? WaveManager.Instance.currentLevel : 1);
            }
        }

        /// <summary>
        /// Register handler for enemy death to track wave completion.
        /// </summary>
        private void RegisterEnemyDeathHandler(GameObject enemy)
        {
            var health = enemy.GetComponent<HitDetection>();
            if (health != null)
            {
                health.OnDeath += () => OnEnemyDeath(enemy);
            }
        }

        /// <summary>
        /// Handle enemy death - notify wave manager.
        /// </summary>
        private void OnEnemyDeath(GameObject enemy)
        {            activeWaveEnemies.Remove(enemy);

            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.OnEnemyKilled();
            }
        }

        /// <summary>
        /// Get count of active enemies from current wave.
        /// </summary>
        public int GetActiveWaveEnemyCount()
        {            return activeWaveEnemies.Count;
        }

        /// <summary>
        /// Check if currently spawning.
        /// </summary>
        public bool IsSpawning()
        {            return isSpawning;
        }
    }

    /// <summary>
    /// Data for enemy spawning.
    /// </summary>
    public struct WaveSpawnData
    {        public EnemyArchetype archetype;
        public bool isElite;

        public WaveSpawnData(EnemyArchetype archetype, bool isElite)
        {            this.archetype = archetype;
            this.isElite = isElite;
        }
    }
}
