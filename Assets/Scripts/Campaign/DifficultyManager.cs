using UnityEngine;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Manages progressive difficulty scaling across the campaign.
    /// Uses S-Curve progression: slow 0-2, steep 3-7, plateau 8-9
    /// </summary>
    public class DifficultyManager : MonoBehaviour
    {
        public static DifficultyManager Instance { get; private set; }

        [Header("S-Curve Difficulty Settings")]
        public float minMultiplier = 1.0f;
        public float maxMultiplier = 3.2f;
        public float curveSteepness = 1.8f;
        public float curveMidpoint = 4.5f;

        public event System.Action<float> OnDifficultyChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Override RunScaler multipliers
            if (RunScaler.Instance != null)
            {
                RunScaler.Instance.OverrideMultiplierProvider(GetDifficultyForLevel);
            }
        }

        /// <summary>
        /// Get S-Curve difficulty multiplier for specified level (0-9).
        /// Formula: y = min + (max - min) / (1 + e^(-k*(x - x0)))
        /// </summary>
        public float GetDifficultyForLevel(int levelNumber)
        {
            // Clamp input to valid campaign levels 0-9
            int level = Mathf.Clamp(levelNumber, 0, 9);
            
            // Sigmoid S-Curve implementation
            float exponent = -curveSteepness * (level - curveMidpoint);
            float sigmoid = 1f / (1f + Mathf.Exp(exponent));
            
            float multiplier = minMultiplier + (maxMultiplier - minMultiplier) * sigmoid;
            
            // Round to 2 decimal places for consistent balancing
            return Mathf.Round(multiplier * 100f) / 100f;
        }

        /// <summary>
        /// Apply difficulty scaling to enemy stats.
        /// Applies to health, damage, and movement speed.
        /// </summary>
        public void ApplyDifficultyToEnemy(GameObject enemy, int levelNumber)
        {
            float multiplier = GetDifficultyForLevel(levelNumber);

            var combatEntity = enemy.GetComponent<SciFiRogueLite.Combat.ICombatEntity>();
            if (combatEntity != null)
            {
                var hitDetection = enemy.GetComponent<SciFiRogueLite.Combat.HitDetection>();
                if (hitDetection != null)
                {
                    hitDetection.maxHealth = Mathf.Round(hitDetection.maxHealth * multiplier);
                    hitDetection.currentHealth = hitDetection.maxHealth;
                }

                var attacker = enemy.GetComponent<SciFiRogueLite.Combat.Attacker>();
                if (attacker != null)
                {
                    attacker.damage = Mathf.Round(attacker.damage * multiplier);
                }

                var movement = enemy.GetComponent<SciFiRogueLite.AI.NPCMovement>();
                if (movement != null)
                {
                    movement.moveSpeed *= Mathf.Lerp(1f, multiplier, 0.3f);
                }
            }

            OnDifficultyChanged?.Invoke(multiplier);
        }

        /// <summary>
        /// Get boss difficulty multiplier (additional scaling on top of level difficulty).
        /// </summary>
        public float GetBossMultiplier(int levelNumber)
        {
            return 1.5f + (levelNumber * 0.05f);
        }

        /// <summary>
        /// Get preview values for all 10 levels for balancing UI.
        /// </summary>
        public float[] GetAllLevelMultipliers()
        {
            float[] values = new float[10];
            for (int i = 0; i < 10; i++)
            {
                values[i] = GetDifficultyForLevel(i);
            }
            return values;
        }
    }
}