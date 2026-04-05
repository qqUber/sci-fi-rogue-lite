using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Waves
{
    public enum WaveState
    {
        Idle,
        Starting,
        Spawning,
        Active,
        Completed,
        Paused
    }

    /// <summary>
    /// Hybrid wave system manager for fixed + endless modes.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }

        [Header("Wave Settings")]
        public LevelWaveCollection activeLevelWaves;
        public int fixedWavesPerLevel = 5;
        public float timeBetweenWaves = 5f;
        public float waveCountdownDuration = 3f;

        [Header("References")]
        public WaveSpawner waveSpawner;
        public EnemyManager enemyManager;

        [Header("State")]
        [SerializeField] private int currentWaveNumber = 0;
        [SerializeField] private WaveState currentState = WaveState.Idle;
        [SerializeField] private bool endlessModeActive = false;
        [SerializeField] private float endlessDifficultyMultiplier = 1f;
        [SerializeField] private float waveCountdown = 0f;

        private WaveConfig currentWaveConfig;
        private bool allEnemiesSpawned = false;

        // Events
        public event System.Action<int> OnWaveStarted;
        public event System.Action<int> OnWaveCompleted;
        public event System.Action<int> OnWaveCountdown;
        public event System.Action OnLevelCompleted;
        public event System.Action OnEndlessModeActivated;

        public int CurrentWave => currentWaveNumber;
        public WaveState CurrentState => currentState;
        public bool IsEndlessMode => endlessModeActive;
        public float WaveCountdown => waveCountdown;
        public float DifficultyMultiplier => endlessModeActive ? endlessDifficultyMultiplier : 1f;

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
            if (waveSpawner == null)
            {
                waveSpawner = FindObjectOfType<WaveSpawner>();
            }

            if (enemyManager == null)
            {
                enemyManager = FindObjectOfType<EnemyManager>();
            }
        }

        private void Update()
        {
            if (currentState == WaveState.Starting && waveCountdown > 0f)
            {
                waveCountdown -= Time.deltaTime;
                OnWaveCountdown?.Invoke(Mathf.CeilToInt(waveCountdown));

                if (waveCountdown <= 0f)
                {
                    BeginWave();
                }
            }

            if (currentState == WaveState.Spawning || currentState == WaveState.Active)
            {
                CheckWaveCompletion();
            }
        }

        /// <summary>
        /// Start wave system for current level.
        /// </summary>
        public void StartWaves(LevelWaveCollection levelWaves = null)
        {
            if (levelWaves != null)
            {
                activeLevelWaves = levelWaves;
            }

            currentWaveNumber = 0;
            endlessModeActive = false;
            endlessDifficultyMultiplier = 1f;
            currentState = WaveState.Idle;

            StartNextWave();
        }

        /// <summary>
        /// Initiate transition to next wave
        /// </summary>
        private void StartNextWave()
        {
            currentWaveNumber++;
            currentState = WaveState.Starting;
            waveCountdown = waveCountdownDuration;

            currentWaveConfig = GetWaveConfigForNumber(currentWaveNumber);
        }

        /// <summary>
        /// Start actual wave spawning
        /// </summary>
        private void BeginWave()
        {
            currentState = WaveState.Spawning;
            allEnemiesSpawned = false;

            OnWaveStarted?.Invoke(currentWaveNumber);

            if (endlessModeActive)
            {
                endlessDifficultyMultiplier *= 1.15f; // 15% difficulty increase per endless wave
            }

            waveSpawner.StartSpawningWave(currentWaveConfig);
            waveSpawner.AllEnemiesSpawned += OnAllEnemiesSpawned;
        }

        private void OnAllEnemiesSpawned()
        {
            allEnemiesSpawned = true;
            currentState = WaveState.Active;
            waveSpawner.AllEnemiesSpawned -= OnAllEnemiesSpawned;
        }

        private void CheckWaveCompletion()
        {
            if (allEnemiesSpawned && enemyManager.GetAliveEnemyCount() == 0)
            {
                CompleteWave();
            }
        }

        /// <summary>
        /// Complete current wave.
        /// </summary>
        public void CompleteWave()
        {
            currentState = WaveState.Completed;
            OnWaveCompleted?.Invoke(currentWaveNumber);

            // Grant rewards
            if (currentWaveConfig != null)
            {
                // TODO: Integrate with progression systems
            }

            if (!endlessModeActive && currentWaveNumber >= fixedWavesPerLevel)
            {
                OnLevelCompleted?.Invoke();
                currentState = WaveState.Idle;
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
            endlessDifficultyMultiplier = 1f + (currentWaveNumber * 0.1f);
            OnEndlessModeActivated?.Invoke();
        }

        private WaveConfig GetWaveConfigForNumber(int waveNumber)
        {
            if (endlessModeActive || activeLevelWaves == null || waveNumber > activeLevelWaves.waves.Count)
            {
                return GenerateProceduralEndlessWave(waveNumber);
            }

            if (waveNumber == activeLevelWaves.waves.Count + 1 && activeLevelWaves.bossWave != null)
            {
                return activeLevelWaves.bossWave;
            }

            return activeLevelWaves.waves[waveNumber - 1];
        }

        private WaveConfig GenerateProceduralEndlessWave(int waveNumber)
        {
            WaveConfig proceduralWave = ScriptableObject.CreateInstance<WaveConfig>();
            proceduralWave.waveNumber = waveNumber;
            proceduralWave.waveName = $"Endless Wave {waveNumber}";
            proceduralWave.waveStartDelay = 2f;

            int baseEnemyCount = 5 + (waveNumber / 2);
            
            // TODO: Implement proper procedural enemy selection based on biome and difficulty
            
            return proceduralWave;
        }

        public void PauseWaves()
        {
            if (currentState == WaveState.Spawning || currentState == WaveState.Active)
            {
                currentState = WaveState.Paused;
                waveSpawner.StopSpawning();
            }
        }

        public void ResumeWaves()
        {
            if (currentState == WaveState.Paused)
            {
                currentState = WaveState.Active;
            }
        }

        public float GetCurrentDifficultyMultiplier()
        {
            return DifficultyMultiplier;
        }
    }
}