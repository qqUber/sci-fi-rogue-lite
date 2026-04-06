using UnityEngine;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Campaign.BossPatterns
{
    /// <summary>
    /// Poison pool attack pattern component for Toxic Harbinger (Tier 2 boss).
    /// Implements poison-based attacks: Poison Pool, Summon Adds, Poison Spray.
    /// </summary>
    public class PoisonPoolPattern : MonoBehaviour
    {
        [Header("Poison Pool")]
        [Tooltip("Prefab for poison pool area effect")]
        public GameObject poisonPoolPrefab;

        [Tooltip("Radius of poison pool")]
        public float poolRadius = 3f;

        [Tooltip("Damage per second while in pool")]
        public float poolDamagePerSecond = 10f;

        [Tooltip("Duration of poison pool (seconds)")]
        public float poolDuration = 5f;

        [Header("Summon Adds")]
        [Tooltip("Prefab for toxic minion")]
        public GameObject summonPrefab;

        [Tooltip("Number of minions to summon")]
        public int summonCount = 3;

        [Tooltip("Spawn radius around boss")]
        public float spawnRadius = 5f;

        [Header("Poison Spray")]
        [Tooltip("Prefab for poison spray projectile")]
        public GameObject poisonSprayPrefab;

        [Tooltip("Angle of poison spray cone (degrees)")]
        public float sprayAngle = 45f;

        [Tooltip("Number of spray projectiles")]
        public int sprayCount = 8;

        [Tooltip("Speed of spray projectiles")]
        public float spraySpeed = 12f;

        /// <summary>
        /// Execute attack pattern based on pattern name.
        /// </summary>
        public void ExecutePattern(AttackPattern pattern, Transform target)
        {
            if (pattern == null || target == null)
                return;

            switch (pattern.patternName)
            {
                case "Poison Pool":
                    CreatePoisonPool(target.position);
                    break;

                case "Summon Adds":
                    SummonToxicMinions();
                    break;

                case "Poison Spray":
                    FirePoisonSpray(target.position);
                    break;

                default:
                    Debug.LogWarning($"Unknown pattern: {pattern.patternName}");
                    break;
            }
        }

        private void CreatePoisonPool(Vector3 targetPos)
        {
            if (poisonPoolPrefab != null)
            {
                // Spawn poison pool at target position
                GameObject pool = Instantiate(poisonPoolPrefab, targetPos, Quaternion.identity);

                // Note: PoisonPool component would handle damage-over-time logic
                // This is a stub for Phase 1 - full implementation in Phase 2
                Debug.Log($"Poison Pool created at {targetPos} with radius {poolRadius}");
            }
            else
            {
                Debug.LogWarning("Poison pool prefab not assigned");
            }
        }

        private void SummonToxicMinions()
        {
            if (summonPrefab == null)
            {
                Debug.LogWarning("Summon prefab not assigned");
                return;
            }

            // Spawn minions in circle around boss
            for (int i = 0; i < summonCount; i++)
            {
                float angle = (360f / summonCount) * i;
                Vector3 offset = new Vector3(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * spawnRadius,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * spawnRadius,
                    0
                );

                Vector3 spawnPos = transform.position + offset;
                Instantiate(summonPrefab, spawnPos, Quaternion.identity);
            }

            Debug.Log($"Summoned {summonCount} toxic minions");
        }

        private void FirePoisonSpray(Vector3 targetPos)
        {
            if (poisonSprayPrefab == null)
            {
                Debug.LogWarning("Poison spray prefab not assigned");
                return;
            }

            // Calculate base direction
            Vector2 direction = (targetPos - transform.position).normalized;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Fire spray cone
            for (int i = 0; i < sprayCount; i++)
            {
                float angleOffset = Mathf.Lerp(-sprayAngle / 2, sprayAngle / 2, (float)i / (sprayCount - 1));
                float finalAngle = baseAngle + angleOffset;

                Vector2 sprayDir = new Vector2(
                    Mathf.Cos(finalAngle * Mathf.Deg2Rad),
                    Mathf.Sin(finalAngle * Mathf.Deg2Rad)
                );

                GameObject spray = Instantiate(poisonSprayPrefab, transform.position, Quaternion.identity);
                // Note: Projectile component would be initialized here
                Debug.Log($"Poison spray projectile fired at angle {finalAngle}");
            }

            Debug.Log($"Poison Spray fired with {sprayCount} projectiles");
        }

        /// <summary>
        /// Get pattern count for this boss pattern component.
        /// </summary>
        public int GetPatternCount()
        {
            return 3; // Poison Pool, Summon Adds, Poison Spray
        }
    }
}
