using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Hybrid wave system manager for fixed + endless modes.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }

        [Header("Wave Settings")]
        public int fixedWavesPerLevel = 5;
        public float timeBetweenWaves = 5f;

        private int currentWave = 0;
        private bool endlessModeActive = false;
        private float endlessDifficultyMultiplier = 1f;

        public event System.Action<int> OnWaveStarted;
        public event System.Action<int> OnWaveCompleted;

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
        /// Start wave system for current level.
        /// </summary>
        public void StartWaves()
        {
            currentWave = 0;
            endlessModeActive = false;
            endlessDifficultyMultiplier = 1f;
            StartNextWave();
        }

        /// <summary>
        /// Start the next wave.
        /// </summary>
        private void StartNextWave()
        {
            currentWave++;
            OnWaveStarted?.Invoke(currentWave);

            if (endlessModeActive)
            {
                endlessDifficultyMultiplier *= 1.15f; // 15% difficulty increase per endless wave
            }
        }

        /// <summary>
        /// Complete current wave.
        /// </summary>
        public void CompleteWave()
        {
            OnWaveCompleted?.Invoke(currentWave);

            if (!endlessModeActive && currentWave >= fixedWavesPerLevel)
            {
                // Level completed - offer endless mode option
                return;
            }

            Invoke(nameof(StartNextWave), timeBetweenWaves);
        }

        /// <summary>
        /// Activate endless survival mode.
        /// </summary>
        public void ActivateEndlessMode()
        {
            endlessModeActive = true;
            endlessDifficultyMultiplier = 1f + (currentWave * 0.1f);
        }

        public float GetCurrentDifficultyMultiplier()
        {
            return endlessModeActive ? endlessDifficultyMultiplier : 1f;
        }
    }
}