using UnityEngine;
using SciFiRogueLite.Campaign;
using System.Collections.Generic;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Handles enemy spawning with difficulty scaling.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public static EnemySpawner Instance { get; private set; }

        [Header("Enemy Prefabs")]
        public List<GameObject> enemyPrefabs;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Spawn an enemy with appropriate difficulty scaling for current level.
        /// </summary>
        public GameObject SpawnEnemy(GameObject prefab, Vector3 position, int levelNumber)
        {
            GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
            
            // Apply difficulty scaling
            DifficultyManager.Instance.ApplyDifficultyToEnemy(enemy, levelNumber);
            
            return enemy;
        }

        /// <summary>
        /// Spawn a random enemy type for the given level.
        /// </summary>
        public GameObject SpawnRandomEnemy(Vector3 position, int levelNumber)
        {
            if (enemyPrefabs == null || enemyPrefabs.Count == 0)
                return null;

            int enemyIndex = Random.Range(0, Mathf.Min(levelNumber + 1, enemyPrefabs.Count));
            return SpawnEnemy(enemyPrefabs[enemyIndex], position, levelNumber);
        }
    }
}
