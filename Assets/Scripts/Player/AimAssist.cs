using UnityEngine;

namespace SciFiRogueLite.Player
{
    /// <summary>
    /// Soft magnetism aim assist for gamepad targeting.
    /// Per UI-002: Optional toggle for accessibility.
    /// Per D-19: 30° cone, toggleable in settings.
    /// Per D-19: 10-20% correction toward enemies.
    /// </summary>
    public class AimAssist : MonoBehaviour
    {
        public static AimAssist Instance { get; private set; }

        [Header("Assist Settings")]
        [Tooltip("Enable/disable aim assist (settings toggle)")]
        public bool assistEnabled = true;

        [Tooltip("Maximum angle for aim assist (degrees)")]
        [SerializeField] private float maxAssistAngle = 30f;

        [Tooltip("Maximum range for aim assist (units)")]
        [SerializeField] private float maxAssistRange = 10f;

        [Tooltip("Maximum correction strength at cone center")]
        [SerializeField] private float maxCorrectionStrength = 0.2f; // 20%

        [Tooltip("Minimum correction strength at cone edge")]
        [SerializeField] private float minCorrectionStrength = 0.1f; // 10%

        [Header("Detection")]
        [Tooltip("Layer mask for enemy detection")]
        [SerializeField] private LayerMask enemyLayerMask = -1;

        [Tooltip("Tag for enemy GameObjects")]
        [SerializeField] private string enemyTag = "Enemy";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Get aim-adjusted position based on nearby enemies.
        /// Per D-19: 30° cone, 10-20% correction, toggleable.
        /// </summary>
        /// <param name="currentAim">Current aim direction (normalized)</param>
        /// <param name="playerPosition">Player's world position</param>
        /// <returns>Adjusted aim direction (normalized)</returns>
        public Vector2 GetAimAssistPosition(Vector2 currentAim, Vector2 playerPosition)
        {
            // If disabled, return original aim
            if (!assistEnabled)
            {
                return currentAim;
            }

            // Normalize input
            currentAim = currentAim.normalized;

            // Find nearby enemies
            Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(playerPosition, maxAssistRange, enemyLayerMask);

            if (nearbyEnemies == null || nearbyEnemies.Length == 0)
            {
                return currentAim;
            }

            // Find best enemy to assist toward
            Transform bestEnemy = null;
            float bestAngle = maxAssistAngle;
            float bestDistance = float.MaxValue;

            foreach (Collider2D enemyCollider in nearbyEnemies)
            {
                // Check tag if specified
                if (!string.IsNullOrEmpty(enemyTag) && !enemyCollider.CompareTag(enemyTag))
                {
                    continue;
                }

                Transform enemy = enemyCollider.transform;
                Vector2 toEnemy = ((Vector2)enemy.position - playerPosition).normalized;
                float distance = Vector2.Distance(playerPosition, enemy.position);

                // Calculate angle between aim and enemy
                float angle = Vector2.Angle(currentAim, toEnemy);

                // Check if within cone and closer than current best
                if (angle <= maxAssistAngle)
                {
                    // Prefer closer enemies within the cone
                    if (angle < bestAngle || (angle == bestAngle && distance < bestDistance))
                    {
                        bestEnemy = enemy;
                        bestAngle = angle;
                        bestDistance = distance;
                    }
                }
            }

            // If no valid enemy found, return original aim
            if (bestEnemy == null)
            {
                return currentAim;
            }

            // Calculate adjusted aim
            Vector2 toBestEnemy = ((Vector2)bestEnemy.position - playerPosition).normalized;

            // Calculate correction strength based on angle
            // Linear falloff: 20% at 0°, 10% at 30°
            float angleRatio = bestAngle / maxAssistAngle; // 0 at center, 1 at edge
            float correctionStrength = Mathf.Lerp(maxCorrectionStrength, minCorrectionStrength, angleRatio);

            // Apply correction (subtle, not snap-to)
            Vector2 correctedAim = Vector2.Lerp(currentAim, toBestEnemy, correctionStrength);

            return correctedAim.normalized;
        }

        /// <summary>
        /// Set aim assist enabled state (called from settings UI).
        /// </summary>
        /// <param name="enabled">Enable/disable aim assist</param>
        public void SetAssistEnabled(bool enabled)
        {
            assistEnabled = enabled;
        }

        /// <summary>
        /// Get current assist enabled state.
        /// </summary>
        /// <returns>True if aim assist is enabled</returns>
        public bool IsAssistEnabled()
        {
            return assistEnabled;
        }

        /// <summary>
        /// Get max assist range (for debugging/UI).
        /// </summary>
        public float GetMaxAssistRange()
        {
            return maxAssistRange;
        }

        /// <summary>
        /// Get max assist angle (for debugging/UI).
        /// </summary>
        public float GetMaxAssistAngle()
        {
            return maxAssistAngle;
        }

        /// <summary>
        /// Draw gizmos for debugging aim assist range and cone.
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            if (!assistEnabled) return;

            // Draw range circle
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, maxAssistRange);

            // Draw cone visualization
            Vector2 forward = transform.up; // Assuming 2D top-down
            Vector2 left = Quaternion.Euler(0, 0, -maxAssistAngle) * forward;
            Vector2 right = Quaternion.Euler(0, 0, maxAssistAngle) * forward;

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, left * maxAssistRange);
            Gizmos.DrawRay(transform.position, right * maxAssistRange);
        }
    }
}
