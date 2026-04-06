using UnityEngine;
using SciFiRogueLite.Data;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Campaign.BossPatterns
{
    /// <summary>
    /// Ice shard attack pattern component for Cryo Warden (Tier 1 boss).
    /// Implements ice-based attacks: Ice Shard Barrage, Freeze Zone, Ice Wall.
    /// </summary>
    public class IceShardPattern : MonoBehaviour
    {
        [Header("Ice Shard Attack")]
        [Tooltip("Prefab for ice shard projectile")]
        public GameObject iceShardPrefab;

        [Tooltip("Number of shards fired in barrage")]
        public int shardCount = 5;

        [Tooltip("Spread angle of shard barrage (degrees)")]
        public float spreadAngle = 60f;

        [Tooltip("Speed of ice shards")]
        public float shardSpeed = 15f;

        [Tooltip("Damage per ice shard")]
        public float shardDamage = 15f;

        [Tooltip("Telegraph effect shown before barrage")]
        public GameObject iceShardTelegraph;

        [Header("Freeze Zone")]
        [Tooltip("Prefab for freeze zone area effect")]
        public GameObject freezeZonePrefab;

        [Tooltip("Radius of freeze zone")]
        public float freezeRadius = 4f;

        [Tooltip("Duration of freeze effect (seconds)")]
        public float freezeDuration = 2f;

        [Tooltip("Movement speed multiplier when frozen")]
        public float slowMultiplier = 0.5f;

        [Header("Ice Wall")]
        [Tooltip("Prefab for ice wall segment")]
        public GameObject iceWallPrefab;

        [Tooltip("Number of wall segments")]
        public int wallSegments = 3;

        [Tooltip("Spacing between wall segments")]
        public float wallSpacing = 2f;

        /// <summary>
        /// Execute attack pattern based on pattern name.
        /// Called from BossEncounter.ExecuteAttackPattern().
        /// </summary>
        public void ExecutePattern(AttackPattern pattern, Transform target)
        {
            if (pattern == null || target == null)
                return;

            switch (pattern.patternName)
            {
                case "Ice Shard Barrage":
                    FireIceShards(target.position);
                    break;

                case "Freeze Zone":
                    CreateFreezeZone(target.position);
                    break;

                case "Ice Wall":
                    CreateIceWall(transform.position, target.position);
                    break;

                default:
                    Debug.LogWarning($"Unknown pattern: {pattern.patternName}");
                    break;
            }
        }

        private void FireIceShards(Vector3 targetPos)
        {
            // Show telegraph
            if (iceShardTelegraph != null)
            {
                Instantiate(iceShardTelegraph, transform.position, Quaternion.identity);
            }

            // Calculate base direction
            Vector2 direction = (targetPos - transform.position).normalized;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Fire spread of shards
            for (int i = 0; i < shardCount; i++)
            {
                float angleOffset = Mathf.Lerp(-spreadAngle / 2, spreadAngle / 2, (float)i / (shardCount - 1));
                float finalAngle = baseAngle + angleOffset;

                Vector2 shardDir = new Vector2(
                    Mathf.Cos(finalAngle * Mathf.Deg2Rad),
                    Mathf.Sin(finalAngle * Mathf.Deg2Rad)
                );

                if (iceShardPrefab != null)
                {
                    GameObject shard = Instantiate(iceShardPrefab, transform.position, Quaternion.identity);
                    Projectile proj = shard.GetComponent<Projectile>();
                    if (proj != null)
                    {
                        proj.Initialize(shardDir, shardSpeed, shardDamage, 5f, false);
                    }
                }
            }

            Debug.Log($"Ice Shard Barrage fired at {targetPos}");
        }

        private void CreateFreezeZone(Vector3 targetPos)
        {
            if (freezeZonePrefab != null)
            {
                // Spawn freeze zone at target position
                GameObject zone = Instantiate(freezeZonePrefab, targetPos, Quaternion.identity);

                // Configure freeze zone parameters
                // Note: FreezeZone component would handle slow/freeze logic
                // This is a stub for Phase 1 - full implementation in Phase 2
                Debug.Log($"Freeze Zone created at {targetPos} with radius {freezeRadius}");
            }
            else
            {
                Debug.LogWarning("Freeze zone prefab not assigned");
            }
        }

        private void CreateIceWall(Vector3 bossPos, Vector3 targetPos)
        {
            if (iceWallPrefab == null)
            {
                Debug.LogWarning("Ice wall prefab not assigned");
                return;
            }

            // Calculate wall direction (perpendicular to line to target)
            Vector3 toTarget = (targetPos - bossPos).normalized;
            Vector3 wallDirection = new Vector3(-toTarget.y, toTarget.x, 0);

            // Spawn wall segments
            Vector3 centerPos = bossPos + toTarget * 3f;
            float totalWidth = (wallSegments - 1) * wallSpacing;
            Vector3 startPos = centerPos - wallDirection * (totalWidth / 2);

            for (int i = 0; i < wallSegments; i++)
            {
                Vector3 wallPos = startPos + wallDirection * (i * wallSpacing);
                Instantiate(iceWallPrefab, wallPos, Quaternion.identity);
            }

            Debug.Log($"Ice Wall created with {wallSegments} segments");
        }

        /// <summary>
        /// Get pattern count for this boss pattern component.
        /// </summary>
        public int GetPatternCount()
        {
            return 3; // Ice Shard Barrage, Freeze Zone, Ice Wall
        }
    }
}
