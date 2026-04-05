using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Manages 10-level campaign progression and level loading.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Settings")]
        public int currentLevel = 1;
        public int totalLevels = 10;
        public float averageLevelDuration = 15f; // Minutes

        public List<LevelData> levels = new List<LevelData>();

        public event System.Action<int> OnLevelStarted;
        public event System.Action<int> OnLevelCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeLevels();
        }

        private void InitializeLevels()
        {
            for (int i = 1; i <= totalLevels; i++)
            {
                levels.Add(new LevelData
                {
                    levelNumber = i,
                    name = $"Zone {i}",
                    biome = (BiomeType)((i - 1) % 3),
                    difficulty = 1f + (i * 0.2f),
                    enemiesPerRoom = 3 + (i / 2),
                    bossLevel = (i % 3 == 0)
                });
            }
        }

        /// <summary>
        /// Start a specific level.
        /// </summary>
        public void StartLevel(int levelNumber)
        {
            currentLevel = levelNumber;
            OnLevelStarted?.Invoke(levelNumber);
            Debug.Log($"Starting level {levelNumber}: {levels[levelNumber - 1].name}");
        }

        /// <summary>
        /// Complete the current level and progress to next.
        /// </summary>
        public void CompleteCurrentLevel()
        {
            OnLevelCompleted?.Invoke(currentLevel);

            if (currentLevel < totalLevels)
            {
                currentLevel++;
            }
            else
            {
                Debug.Log("Campaign completed!");
            }
        }
    }

    /// <summary>
    /// Data structure for individual level configuration.
    /// </summary>
    [System.Serializable]
    public class LevelData
    {
        public int levelNumber;
        public string name;
        public BiomeType biome;
        public float difficulty;
        public int enemiesPerRoom;
        public bool bossLevel;
    }

    public enum BiomeType
    {
        SpaceStation,
        Colony,
        AbandonedShip
    }
}