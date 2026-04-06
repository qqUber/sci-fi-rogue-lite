using UnityEngine;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Boss spawner component for spawning tier-appropriate bosses.
    /// Per D-07: Early/Mid/Late game bosses.
    /// </summary>
    public class BossSpawner : MonoBehaviour
    {
        [Header("Boss Data")]
        [Tooltip("Tier 1 bosses (Early game, floor 3+)")]
        public BossData[] tier1Bosses;

        [Tooltip("Tier 2 bosses (Mid game, floor 6+)")]
        public BossData[] tier2Bosses;

        [Tooltip("Tier 3 bosses (Late game, floor 10+)")]
        public BossData[] tier3Bosses;

        [Header("Spawn Settings")]
        [Tooltip("Spawn point transform")]
        public Transform spawnPoint;

        [Tooltip("Delay before boss spawns")]
        public float spawnDelay = 2f;

        [Tooltip("Visual effect played on spawn")]
        public GameObject spawnEffect;

        [Header("Progression")]
        [Tooltip("Floor number for Tier 1 boss spawn")]
        public int tier1Floor = 3;

        [Tooltip("Floor number for Tier 2 boss spawn")]
        public int tier2Floor = 6;

        [Tooltip("Floor number for Tier 3 boss spawn")]
        public int tier3Floor = 10;

        /// <summary>
        /// Event invoked when a boss is spawned.
        /// </summary>
        public event System.Action<BossEncounter> OnBossSpawned;

        /// <summary>
        /// Spawn boss appropriate for the given floor level.
        /// </summary>
        /// <param name="floor">Current floor level</param>
        /// <returns>Spawned BossEncounter component</returns>
        public BossEncounter SpawnBossForFloor(int floor)
        {
            BossData bossData = GetBossDataForFloor(floor);
            if (bossData == null)
            {
                Debug.LogWarning($"No boss defined for floor {floor}");
                return null;
            }

            return SpawnBoss(bossData);
        }

        private BossData GetBossDataForFloor(int floor)
        {
            BossData[] tierBosses;

            if (floor >= tier3Floor)
            {
                tierBosses = tier3Bosses;
            }
            else if (floor >= tier2Floor)
            {
                tierBosses = tier2Bosses;
            }
            else if (floor >= tier1Floor)
            {
                tierBosses = tier1Bosses;
            }
            else
            {
                return null; // No boss on this floor
            }

            // Random selection from tier
            if (tierBosses == null || tierBosses.Length == 0)
            {
                Debug.LogError($"No bosses configured for tier at floor {floor}");
                return null;
            }

            return tierBosses[Random.Range(0, tierBosses.Length)];
        }

        /// <summary>
        /// Spawn a specific boss by data.
        /// </summary>
        /// <param name="data">Boss data asset</param>
        /// <returns>Spawned BossEncounter component</returns>
        public BossEncounter SpawnBoss(BossData data)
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

            Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : transform.position;

            // Play spawn effect
            if (spawnEffect != null)
            {
                Instantiate(spawnEffect, spawnPosition, Quaternion.identity);
            }

            // Spawn boss prefab
            GameObject bossObj = Instantiate(data.bossPrefab, spawnPosition, Quaternion.identity);
            BossEncounter encounter = bossObj.GetComponent<BossEncounter>();

            if (encounter != null)
            {
                encounter.Initialize(data);
                OnBossSpawned?.Invoke(encounter);
                Debug.Log($"Spawned boss: {data.bossName} (Tier {data.tier})");
            }
            else
            {
                Debug.LogError($"Boss prefab {data.bossPrefab.name} has no BossEncounter component");
                Destroy(bossObj);
                return null;
            }

            return encounter;
        }

        /// <summary>
        /// Check if a boss should spawn on the given floor.
        /// </summary>
        /// <param name="floor">Floor level to check</param>
        /// <returns>True if a boss should spawn</returns>
        public bool HasBossOnFloor(int floor)
        {
            return floor >= tier1Floor;
        }

        /// <summary>
        /// Get the tier of boss that would spawn on the given floor.
        /// </summary>
        /// <param name="floor">Floor level to check</param>
        /// <returns>Tier number (1-3) or 0 if no boss</returns>
        public int GetBossTierForFloor(int floor)
        {
            if (floor >= tier3Floor) return 3;
            if (floor >= tier2Floor) return 2;
            if (floor >= tier1Floor) return 1;
            return 0;
        }
    }
}
