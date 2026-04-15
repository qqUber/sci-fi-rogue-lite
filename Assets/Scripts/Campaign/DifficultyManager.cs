using UnityEngine;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Manages progressive difficulty scaling across the campaign.
    /// GDD contract: 1.0 + (level - 1) * 0.15
    /// </summary>
    public class DifficultyManager : MonoBehaviour
    {
        public static DifficultyManager Instance { get; private set; }

        [Header("Linear Difficulty Settings")]
        public float minMultiplier = 1.0f;
        public float perLevelIncrease = 0.15f;
        public float maxMultiplier = 4.2f;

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
        }

        /// <summary>
        /// Get linear difficulty multiplier for specified level.
        /// </summary>
        public float GetDifficultyForLevel(int levelNumber)
        {
            int normalizedLevel = Mathf.Max(1, levelNumber);
            float multiplier = minMultiplier + ((normalizedLevel - 1) * perLevelIncrease);
            multiplier = Mathf.Min(multiplier, maxMultiplier);
            return Mathf.Round(multiplier * 100f) / 100f;
        }

        /// <summary>
        /// Apply difficulty scaling to enemy stats.
        /// Applies to health, damage, and movement speed.
        /// </summary>
        public void ApplyDifficultyToEnemy(GameObject enemy, int levelNumber)
        {
            float multiplier = GetDifficultyForLevel(levelNumber);

            var hitDetection = enemy.GetComponent<HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.maxHealth = Mathf.Round(hitDetection.maxHealth * multiplier);
                hitDetection.currentHealth = hitDetection.maxHealth;
            }

            var ai = enemy.GetComponent<EnemyAI>();
            if (ai != null)
            {
                ai.damage = Mathf.Round(ai.damage * multiplier);
                ai.moveSpeed *= Mathf.Lerp(1f, multiplier, 0.3f);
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
