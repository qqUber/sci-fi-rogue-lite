using UnityEngine;
using System;
using SciFiRogueLite.Waves;

namespace SciFiRogueLite.Gameplay
{
    /// <summary>
    /// Endless survival mode manager that extends wave system.
    /// Activates after completing all fixed waves (wave 5).
    /// Provides exponential difficulty scaling.
    /// </summary>
    public class EndlessModeManager : MonoBehaviour
    {
        public static EndlessModeManager Instance { get; private set; }

        [Header("Endless Mode Settings")]
        [SerializeField] private int activationWave = 5;
        [SerializeField] private float difficultyGrowthRate = 0.25f;  // 25% per wave
        [SerializeField] private float enemyCountGrowthRate = 0.20f;   // 20% per wave
        [SerializeField] private float eliteSpawnGrowthRate = 0.10f;   // 10% per wave
        [SerializeField] private float baseEliteChance = 0.10f;        // 10% base

        [Header("State")]
        [SerializeField] private bool isEndlessActive = false;
        [SerializeField] private int endlessWaveNumber = 0;
        [SerializeField] private float currentDifficultyMultiplier = 1f;
        [SerializeField] private int currentEnemyCount = 0;
        [SerializeField] private float currentEliteChance = 0f;
        [SerializeField] private int currentScore = 0;

        [Header("References")]
        private WaveManager waveManager;

        // Events
        public event Action<int> OnEndlessWaveStarted;
        public event Action<int, float> OnDifficultyIncreased;
        public event Action<int> OnScoreUpdated;
        public event Action OnEndlessModeActivated;

        public bool IsEndlessActive => isEndlessActive;
        public int EndlessWaveNumber => endlessWaveNumber;
        public float CurrentDifficultyMultiplier => currentDifficultyMultiplier;
        public int CurrentScore => currentScore;
        public float CurrentEliteChance => currentEliteChance;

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

        private void Start()
        {
            waveManager = WaveManager.Instance;
            if (waveManager == null)
            {
                Debug.LogWarning("EndlessModeManager: WaveManager not found");
            }
        }

        /// <summary>
        /// Initialize endless mode after wave completion.
        /// Called when player chooses to continue after wave 5.
        /// </summary>
        public void ActivateEndlessMode()
        {
            if (isEndlessActive) return;

            isEndlessActive = true;
            endlessWaveNumber = 0;
            currentDifficultyMultiplier = 1f;
            currentEnemyCount = 5;
            currentEliteChance = baseEliteChance;
            currentScore = 0;

            OnEndlessModeActivated?.Invoke();
            Debug.Log($"EndlessModeManager: Endless mode activated at wave {activationWave}");
        }

        /// <summary>
        /// Called at the start of each endless wave to calculate scaling.
        /// </summary>
        public void OnEndlessWaveStart(int waveNumber)
        {
            if (!isEndlessActive) return;

            endlessWaveNumber = waveNumber;

            // Exponential difficulty scaling: difficulty = 1.25^waveNumber
            currentDifficultyMultiplier = Mathf.Pow(1f + difficultyGrowthRate, waveNumber);

            // Enemy count scaling: count = baseCount * 1.2^waveNumber
            currentEnemyCount = Mathf.RoundToInt(5 * Mathf.Pow(1f + enemyCountGrowthRate, waveNumber));

            // Elite spawn chance scaling: chance = baseChance + 0.1*waveNumber (capped at 50%)
            currentEliteChance = Mathf.Min(baseEliteChance + (eliteSpawnGrowthRate * waveNumber), 0.5f);

            OnEndlessWaveStarted?.Invoke(waveNumber);
            OnDifficultyIncreased?.Invoke(waveNumber, currentDifficultyMultiplier);

            Debug.Log($"EndlessModeManager: Wave {waveNumber} - Difficulty {currentDifficultyMultiplier:F2}x, Enemies: {currentEnemyCount}, Elite: {currentEliteChance:P0}");
        }

        /// <summary>
        /// Add score for endless mode.
        /// </summary>
        public void AddScore(int amount)
        {
            if (!isEndlessActive) return;

            // Score scales with difficulty multiplier
            int scaledAmount = Mathf.RoundToInt(amount * currentDifficultyMultiplier);
            currentScore += scaledAmount;
            OnScoreUpdated?.Invoke(currentScore);
        }

        /// <summary>
        /// Add score for killing an enemy.
        /// </summary>
        public void AddEnemyKillScore()
        {
            AddScore(100);
        }

        /// <summary>
        /// Add score for completing a wave.
        /// </summary>
        public void AddWaveClearScore()
        {
            int baseScore = 500;
            int waveBonus = endlessWaveNumber * 100;
            AddScore(baseScore + waveBonus);
        }

        /// <summary>
        /// Get the current difficulty multiplier to apply to enemies.
        /// </summary>
        public float GetDifficultyMultiplier()
        {
            return currentDifficultyMultiplier;
        }

        /// <summary>
        /// Get the enemy count for spawning.
        /// </summary>
        public int GetEnemyCount()
        {
            return currentEnemyCount;
        }

        /// <summary>
        /// Get the elite enemy spawn chance.
        /// </summary>
        public float GetEliteChance()
        {
            return currentEliteChance;
        }

        /// <summary>
        /// Calculate exponential difficulty for a given wave.
        /// Formula: multiplier = (1 + growthRate)^waveNumber
        /// </summary>
        public float CalculateDifficultyForWave(int waveNumber)
        {
            return Mathf.Pow(1f + difficultyGrowthRate, waveNumber);
        }

        /// <summary>
        /// Reset endless mode state.
        /// </summary>
        public void ResetEndlessMode()
        {
            isEndlessActive = false;
            endlessWaveNumber = 0;
            currentDifficultyMultiplier = 1f;
            currentEnemyCount = 0;
            currentEliteChance = 0f;
            currentScore = 0;
        }

        /// <summary>
        /// End the endless run and record score.
        /// </summary>
        public int EndRun()
        {
            int finalScore = currentScore;
            Debug.Log($"EndlessModeManager: Run ended at wave {endlessWaveNumber} with score {finalScore}");
            ResetEndlessMode();
            return finalScore;
        }
    }
}
