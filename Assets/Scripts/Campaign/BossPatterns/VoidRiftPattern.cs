using UnityEngine;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Campaign.BossPatterns
{
    /// <summary>
    /// Void rift attack pattern component for Void King (Tier 3 boss).
    /// Implements void-based attacks: Void Rift, Teleport Attack, Void Beam, Reality Tear.
    /// </summary>
    public class VoidRiftPattern : MonoBehaviour
    {
        [Header("Void Rift")]
        [Tooltip("Prefab for void rift area effect")]
        public GameObject voidRiftPrefab;

        [Tooltip("Radius of void rift")]
        public float riftRadius = 5f;

        [Tooltip("Damage dealt by void rift")]
        public float riftDamage = 30f;

        [Tooltip("Duration of void rift (seconds)")]
        public float riftDuration = 4f;

        [Header("Teleport Attack")]
        [Tooltip("Effect spawned on teleport")]
        public GameObject teleportEffect;

        [Tooltip("Damage of teleport strike")]
        public float teleportDamage = 25f;

        [Tooltip("Range at which boss teleports")]
        public float teleportRange = 8f;

        [Header("Void Beam")]
        [Tooltip("Prefab for void beam")]
        public GameObject voidBeamPrefab;

        [Tooltip("Duration of beam")]
        public float beamDuration = 3f;

        [Tooltip("Damage per second of beam")]
        public float beamDamagePerSecond = 15f;

        [Tooltip("Width of beam")]
        public float beamWidth = 2f;

        [Header("Reality Tear")]
        [Tooltip("Prefab for void entity")]
        public GameObject voidEntityPrefab;

        [Tooltip("Number of entities to spawn")]
        public int entityCount = 4;

        [Tooltip("Spawn radius around boss")]
        public float entitySpawnRadius = 6f;

        /// <summary>
        /// Execute attack pattern based on pattern name.
        /// </summary>
        public void ExecutePattern(AttackPattern pattern, Transform target)
        {
            if (pattern == null || target == null)
                return;

            switch (pattern.patternName)
            {
                case "Void Rift":
                    CreateVoidRift(target.position);
                    break;

                case "Teleport Attack":
                    TeleportStrike(target);
                    break;

                case "Void Beam":
                    FireVoidBeam(target.position);
                    break;

                case "Reality Tear":
                    SpawnVoidEntities();
                    break;

                default:
                    Debug.LogWarning($"Unknown pattern: {pattern.patternName}");
                    break;
            }
        }

        private void CreateVoidRift(Vector3 targetPos)
        {
            if (voidRiftPrefab != null)
            {
                // Spawn void rift at target position
                GameObject rift = Instantiate(voidRiftPrefab, targetPos, Quaternion.identity);

                // Note: VoidRift component would handle damage logic
                // This is a stub for Phase 1 - full implementation in Phase 2
                Debug.Log($"Void Rift created at {targetPos} with radius {riftRadius}");
            }
            else
            {
                Debug.LogWarning("Void rift prefab not assigned");
            }
        }

        private void TeleportStrike(Transform target)
        {
            if (teleportEffect != null)
            {
                // Play disappear effect
                Instantiate(teleportEffect, transform.position, Quaternion.identity);
            }

            // Calculate position behind player
            Vector3 toPlayer = (target.position - transform.position).normalized;
            Vector3 teleportPos = target.position + toPlayer * -2f;

            // Teleport boss (would be animated in full implementation)
            transform.position = teleportPos;

            if (teleportEffect != null)
            {
                // Play appear effect
                Instantiate(teleportEffect, teleportPos, Quaternion.identity);
            }

            // Deal damage (melee strike)
            Debug.Log($"Teleport strike on {target.name} for {teleportDamage} damage");

            // Note: Damage application would go through HitDetection
            // HitDetection targetHit = target.GetComponent<HitDetection>();
            // if (targetHit != null) targetHit.TakeDamage(teleportDamage, transform.position, Vector2.zero);
        }

        private void FireVoidBeam(Vector3 targetPos)
        {
            if (voidBeamPrefab == null)
            {
                Debug.LogWarning("Void beam prefab not assigned");
                return;
            }

            // Calculate beam direction
            Vector3 beamStart = transform.position;
            Vector3 beamDir = (targetPos - beamStart).normalized;

            // Spawn beam
            GameObject beam = Instantiate(voidBeamPrefab, beamStart, Quaternion.identity);

            // Rotate beam to face target
            float angle = Mathf.Atan2(beamDir.y, beamDir.x) * Mathf.Rad2Deg;
            beam.transform.rotation = Quaternion.Euler(0, 0, angle);

            // Note: VoidBeam component would handle continuous damage
            // This is a stub for Phase 1 - full implementation in Phase 2
            Debug.Log($"Void Beam fired towards {targetPos}");

            // Destroy beam after duration
            Destroy(beam, beamDuration);
        }

        private void SpawnVoidEntities()
        {
            if (voidEntityPrefab == null)
            {
                Debug.LogWarning("Void entity prefab not assigned");
                return;
            }

            // Spawn entities in circle around boss
            for (int i = 0; i < entityCount; i++)
            {
                float angle = (360f / entityCount) * i;
                Vector3 offset = new Vector3(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * entitySpawnRadius,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * entitySpawnRadius,
                    0
                );

                Vector3 spawnPos = transform.position + offset;
                Instantiate(voidEntityPrefab, spawnPos, Quaternion.identity);
            }

            Debug.Log($"Reality Tear spawned {entityCount} void entities");
        }

        /// <summary>
        /// Get pattern count for this boss pattern component.
        /// </summary>
        public int GetPatternCount()
        {
            return 4; // Void Rift, Teleport Attack, Void Beam, Reality Tear
        }
    }
}
