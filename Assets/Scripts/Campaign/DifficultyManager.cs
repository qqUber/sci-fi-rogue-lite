using UnityEngine;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Manages progressive difficulty scaling across the campaign.
    /// </summary>
    public class DifficultyManager : MonoBehaviour
    {
        public static DifficultyManager Instance { get; private set; }

        [Header("Difficulty Settings")]
        public float baseDifficulty = 1f;
        public float difficultyIncreasePerLevel = 0.15f;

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
        /// Get current difficulty multiplier for specified level.
        /// </summary>
        public float GetDifficultyForLevel(int levelNumber)
        {
            float difficulty = baseDifficulty + (levelNumber * difficultyIncreasePerLevel);
            return Mathf.Clamp(difficulty, 1f, 3f);
        }

        /// <summary>
        /// Apply difficulty scaling to enemy stats.
        /// </summary>
        public void ApplyDifficultyToEnemy(GameObject enemy, int levelNumber)
        {
            float multiplier = GetDifficultyForLevel(levelNumber);

            var hitDetection = enemy.GetComponent<SciFiRogueLite.Combat.HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.maxHealth *= multiplier;
                hitDetection.currentHealth = hitDetection.maxHealth;
            }

            OnDifficultyChanged?.Invoke(multiplier);
        }
    }
}