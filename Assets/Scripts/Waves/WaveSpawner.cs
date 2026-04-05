using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Handles enemy spawning with position validation and pacing
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        public List<Transform> spawnPoints = new List<Transform>();
        public float spawnHeightOffset = 0.5f;
        public LayerMask spawnCollisionMask;
        public float spawnValidationRadius = 1f;

        [Header("Debug")]
        public bool drawSpawnGizmos = true;

        private WaveConfig currentWaveConfig;
        private Coroutine activeSpawnRoutine;
        private int totalEnemiesToSpawn;
        private int enemiesSpawned;
        private bool spawningActive;

        public event System.Action AllEnemiesSpawned;
        public event System.Action<GameObject> EnemySpawned;

        private void Start()
        {
            if (spawnPoints.Count == 0)
            {
                Debug.LogWarning("No spawn points assigned to WaveSpawner!");
                AutoDiscoverSpawnPoints();
            }
        }

        private void AutoDiscoverSpawnPoints()
        {
            foreach (Transform child in transform)
            {
                if (child.CompareTag("SpawnPoint"))
                {
                    spawnPoints.Add(child);
                }
            }
        }

        /// <summary>
        /// Start spawning enemies for the given wave configuration
        /// </summary>
        public void StartSpawningWave(WaveConfig waveConfig)
        {
            if (activeSpawnRoutine != null)
            {
                StopCoroutine(activeSpawnRoutine);
            }

            currentWaveConfig = waveConfig;
            totalEnemiesToSpawn = CalculateTotalEnemyCount(waveConfig);
            enemiesSpawned = 0;
            spawningActive = true;

            activeSpawnRoutine = StartCoroutine(SpawnWaveRoutine(waveConfig));
        }

        /// <summary>
        /// Stop all spawning immediately
        /// </summary>
        public void StopSpawning()
        {
            spawningActive = false;
            
            if (activeSpawnRoutine != null)
            {
                StopCoroutine(activeSpawnRoutine);
                activeSpawnRoutine = null;
            }
        }

        private IEnumerator SpawnWaveRoutine(WaveConfig waveConfig)
        {
            yield return new WaitForSeconds(waveConfig.waveStartDelay);

            foreach (var enemyEntry in waveConfig.enemies)
            {
                if (!spawningActive) yield break;

                for (int i = 0; i < enemyEntry.count; i++)
                {
                    if (!spawningActive) yield break;

                    SpawnEnemy(enemyEntry);
                    enemiesSpawned++;

                    yield return new WaitForSeconds(enemyEntry.spawnDelay);
                }
            }

            spawningActive = false;
            activeSpawnRoutine = null;
            AllEnemiesSpawned?.Invoke();
        }

        private void SpawnEnemy(WaveEnemyEntry entry)
        {
            Transform spawnPoint = GetValidSpawnPoint();
            
            if (spawnPoint == null)
            {
                Debug.LogWarning("No valid spawn point found!");
                return;
            }

            Vector3 spawnPosition = spawnPoint.position + Vector3.up * spawnHeightOffset;
            
            GameObject enemy = Instantiate(entry.enemyPrefab, spawnPosition, spawnPoint.rotation);
            
            // Apply difficulty multipliers from wave
            float difficultyMod = WaveManager.Instance.GetCurrentDifficultyMultiplier();
            float healthMod = currentWaveConfig.healthMultiplier * difficultyMod;
            float damageMod = currentWaveConfig.damageMultiplier * difficultyMod;
            float speedMod = currentWaveConfig.speedMultiplier * Mathf.Sqrt(difficultyMod);

            // TODO: Apply stats modifiers when enemy stat system is implemented
            
            EnemySpawned?.Invoke(enemy);
        }

        private Transform GetValidSpawnPoint()
        {
            List<Transform> validPoints = new List<Transform>();

            foreach (var point in spawnPoints)
            {
                if (!Physics.CheckSphere(point.position, spawnValidationRadius, spawnCollisionMask))
                {
                    validPoints.Add(point);
                }
            }

            if (validPoints.Count == 0)
            {
                return spawnPoints[Random.Range(0, spawnPoints.Count)];
            }

            return validPoints[Random.Range(0, validPoints.Count)];
        }

        private int CalculateTotalEnemyCount(WaveConfig waveConfig)
        {
            int total = 0;
            foreach (var entry in waveConfig.enemies)
            {
                total += entry.count;
            }
            return total;
        }

        public float GetSpawnProgress()
        {
            return totalEnemiesToSpawn > 0 ? (float)enemiesSpawned / totalEnemiesToSpawn : 0f;
        }

        public bool IsSpawning()
        {
            return spawningActive;
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawSpawnGizmos) return;

            Gizmos.color = Color.cyan;
            
            foreach (var point in spawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, spawnValidationRadius);
                    Gizmos.DrawLine(point.position, point.position + Vector3.up * spawnHeightOffset);
                }
            }
        }
    }
}
