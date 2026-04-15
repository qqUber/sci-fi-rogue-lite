using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Wave progression states.
    /// </summary>
    public enum WaveState
    {
        Inactive,      // Not started
        Starting,      // About to begin
        Active,        // Enemies spawning/active
        Clearing,      // Enemies being defeated
        GracePeriod,   // Brief break between waves
        Completed,     // All waves done
        Emergency      // Emergency event active
    }

    /// <summary>
    /// Wave completion event data.
    /// </summary>
    public class WaveCompletedEventArgs : EventArgs
    {
        public int WaveNumber { get; set; }
        public bool IsEmergency { get; set; }
        public float DifficultyMultiplier { get; set; }
    }

    /// <summary>
    /// Manages wave progression, state transitions, and coordinates with spawner.
    /// Implements 5-wave progression per level with difficulty scaling.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }

        [Header("Configuration")]
        [Tooltip("Wave configuration asset")]
        public WaveConfig waveConfig;

        [Header("Level Settings")]
        [Tooltip("Current level number for difficulty scaling")]
        public int currentLevel = 1;

        [Tooltip("Maximum waves per level")]
        public int maxWaves = 5;

        [Header("State")]
        [Tooltip("Current wave number (1-based)")]
        public int CurrentWave { get; private set; } = 0;

        [Tooltip("Current wave state")]
        public WaveState State { get; private set; } = WaveState.Inactive;

        [Tooltip("Enemies remaining in current wave")]
        public int EnemiesRemaining { get; private set; } = 0;

        [Tooltip("Total enemies spawned this wave")]
        public int EnemiesSpawnedThisWave { get; private set; } = 0;

        [Tooltip("Is emergency event active")]
        public bool IsEmergencyEvent { get; private set; } = false;

        [Header("Events")]
        public Action<int, WaveState> OnWaveStateChanged;
        public Action<WaveCompletedEventArgs> OnWaveCompleted;
        public Action<int> OnEnemiesRemainingChanged;

        // Achievement-specific event: (waveNumber, isEndless)
        public Action<int, bool> OnWaveComplete;

        private WaveSpawner spawner;
        private Coroutine waveCoroutine;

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
            // Get or create spawner
            spawner = GetComponent<WaveSpawner>();
            if (spawner == null)
            {
                spawner = gameObject.AddComponent<WaveSpawner>();
            }
        }

        /// <summary>
        /// Start the wave sequence for a level.
        /// </summary>
        public void StartWaves(int levelNumber = 1)
        {
            if (State != WaveState.Inactive && State != WaveState.Completed)
            {
                Debug.LogWarning($"[WaveManager] Waves already in progress (State={State}, Wave={CurrentWave}). Skipping StartWaves call.");
                return;
            }

            currentLevel = levelNumber;
            CurrentWave = 0;
            State = WaveState.Starting;

            if (waveConfig == null)
            {
                waveConfig = WaveConfig.CreateDefault();
            }

            Debug.Log($"[WaveManager] Starting waves for level {levelNumber}");
            StartWaveSequence();
        }

        /// <summary>
        /// Stop all waves and reset.
        /// </summary>
        public void StopWaves()
        {
            if (waveCoroutine != null)
            {
                StopCoroutine(waveCoroutine);
            }
            ResetWaveState();
        }

        private void StartWaveSequence()
        {
            waveCoroutine = StartCoroutine(ProcessWaves());
        }

        private IEnumerator ProcessWaves()
        {
            for (int wave = 1; wave <= maxWaves; wave++)
            {
                CurrentWave = wave;
                
                // Check for emergency event (10% chance per wave)
                bool isEmergency = ShouldTriggerEmergency();
                IsEmergencyEvent = isEmergency;

                State = WaveState.Starting;
                OnWaveStateChanged?.Invoke(CurrentWave, State);

                yield return new WaitForSeconds(0.5f);

                // Spawn wave
                State = WaveState.Active;
                OnWaveStateChanged?.Invoke(CurrentWave, State);

                WaveEntry waveEntry = waveConfig.GetWave(wave);
                float difficultyMultiplier = GetWaveDifficultyMultiplier(wave);

                // Apply emergency multipliers if active
                if (isEmergency)
                {
                    waveEntry = ApplyEmergencyScaling(waveEntry);
                    difficultyMultiplier *= waveConfig.emergencyEnemyMultiplier;
                }

                // Spawn enemies
                EnemiesSpawnedThisWave = waveEntry.TotalEnemyCount;
                EnemiesRemaining = EnemiesSpawnedThisWave;

                spawner.SpawnWave(waveEntry, difficultyMultiplier, isEmergency);

                // Wait for enemies to be cleared
                while (EnemiesRemaining > 0)
                {
                    yield return null;
                }

                // Wave complete
                State = WaveState.Clearing;
                OnWaveStateChanged?.Invoke(CurrentWave, State);

                var eventArgs = new WaveCompletedEventArgs
                {
                    WaveNumber = wave,
                    IsEmergency = isEmergency,
                    DifficultyMultiplier = difficultyMultiplier
                };
                OnWaveCompleted?.Invoke(eventArgs);

                // Notify achievement system
                OnWaveComplete?.Invoke(wave, false);

                // Grace period before next wave
                if (wave < maxWaves)
                {
                    State = WaveState.GracePeriod;
                    OnWaveStateChanged?.Invoke(CurrentWave, State);

                    float graceTime = waveEntry.gracePeriod > 0f ? waveEntry.gracePeriod : waveConfig.gracePeriod;
                    yield return new WaitForSeconds(graceTime);
                }

                IsEmergencyEvent = false;
            }

            // All waves complete
            State = WaveState.Completed;
            OnWaveStateChanged?.Invoke(CurrentWave, State);
        }

        /// <summary>
        /// Called when an enemy is killed.
        /// </summary>
        public void OnEnemyKilled()
        {
            if (EnemiesRemaining > 0)
            {
                EnemiesRemaining--;
                OnEnemiesRemainingChanged?.Invoke(EnemiesRemaining);
            }
        }

        /// <summary>
        /// Get current difficulty multiplier for wave.
        /// </summary>
        public float GetCurrentDifficultyMultiplier()
        {
            return GetWaveDifficultyMultiplier(CurrentWave);
        }

        /// <summary>
        /// Calculate difficulty multiplier for a specific wave.
        /// Base level difficulty uses the GDD linear formula, with wave-over-wave room pressure added on top.
        /// </summary>
        private float GetWaveDifficultyMultiplier(int waveNumber)
        {
            float levelMultiplier = 1.0f;
            if (SciFiRogueLite.Campaign.DifficultyManager.Instance != null)
            {
                levelMultiplier = SciFiRogueLite.Campaign.DifficultyManager.Instance.GetDifficultyForLevel(currentLevel);
            }

            float waveBonus = Mathf.Max(0, waveNumber - 1) * waveConfig.baseDifficultyIncrease;
            return levelMultiplier + waveBonus;
        }

        /// <summary>
        /// Determine if emergency event should trigger.
        /// </summary>
        private bool ShouldTriggerEmergency()
        {
            return Random.value < waveConfig.emergencyEventChance;
        }

        /// <summary>
        /// Apply emergency scaling to wave entry.
        /// </summary>
        private WaveEntry ApplyEmergencyScaling(WaveEntry original)
        {
            return new WaveEntry
            {
                waveNumber = original.waveNumber,
                fastWeakCount = Mathf.RoundToInt(original.fastWeakCount * waveConfig.emergencyEnemyMultiplier),
                slowStrongCount = Mathf.RoundToInt(original.slowStrongCount * waveConfig.emergencyEnemyMultiplier),
                rangedCount = Mathf.RoundToInt(original.rangedCount * waveConfig.emergencyEnemyMultiplier),
                eliteFastWeakCount = Mathf.RoundToInt(original.eliteFastWeakCount * waveConfig.emergencyEnemyMultiplier),
                eliteSlowStrongCount = Mathf.RoundToInt(original.eliteSlowStrongCount * waveConfig.emergencyEnemyMultiplier),
                eliteRangedCount = Mathf.RoundToInt(original.eliteRangedCount * waveConfig.emergencyEnemyMultiplier),
                difficultyBonus = original.difficultyBonus + 0.3f,
                gracePeriod = original.gracePeriod
            };
        }

        private void ResetWaveState()
        {
            CurrentWave = 0;
            State = WaveState.Inactive;
            EnemiesRemaining = 0;
            EnemiesSpawnedThisWave = 0;
            IsEmergencyEvent = false;
        }

        /// <summary>
        /// Get progress percentage (0-1) for current wave.
        /// </summary>
        public float GetWaveProgress()
        {
            if (EnemiesSpawnedThisWave == 0) return 0f;
            float killed = EnemiesSpawnedThisWave - EnemiesRemaining;
            return killed / (float)EnemiesSpawnedThisWave;
        }

        /// <summary>
        /// Check if all waves are completed.
        /// </summary>
        public bool IsWavesCompleted()
        {
            return State == WaveState.Completed;
        }
    }
}
