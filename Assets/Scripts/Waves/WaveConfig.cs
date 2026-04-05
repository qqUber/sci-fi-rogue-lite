using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Enemy entry configuration for wave composition
    /// </summary>
    [System.Serializable]
    public struct WaveEnemyEntry
    {
        public GameObject enemyPrefab;
        public int count;
        public float spawnDelay;
        public bool isElite;
    }

    /// <summary>
    /// Single wave configuration asset
    /// </summary>
    [CreateAssetMenu(fileName = "Wave_001", menuName = "Waves/Wave Configuration")]
    public class WaveConfig : ScriptableObject
    {
        [Header("Wave Metadata")]
        public int waveNumber;
        public string waveName;
        public bool isBossWave;
        
        [Header("Timing")]
        public float waveStartDelay = 2f;
        public float minimumCompletionTime = 10f;

        [Header("Composition")]
        public List<WaveEnemyEntry> enemies = new List<WaveEnemyEntry>();

        [Header("Difficulty Scaling")]
        public float healthMultiplier = 1f;
        public float damageMultiplier = 1f;
        public float speedMultiplier = 1f;

        [Header("Rewards")]
        public int creditsReward = 0;
        public int experienceReward = 0;
        public bool dropItemReward;
    }

    /// <summary>
    /// Collection of waves for a complete level
    /// </summary>
    [CreateAssetMenu(fileName = "LevelWaves_01", menuName = "Waves/Level Wave Collection")]
    public class LevelWaveCollection : ScriptableObject
    {
        public int levelNumber;
        public List<WaveConfig> waves = new List<WaveConfig>();
        public WaveConfig bossWave;
    }
}
