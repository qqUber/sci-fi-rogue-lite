using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// Enemy type classification for wave spawning.
    /// </summary>
    public enum WaveEnemyType
    {
        Base,    // Regular enemies
        Elite    // Elite enemies - harder, better rewards
    }

    /// <summary>
    /// Configuration for a single wave.
    /// </summary>
    [System.Serializable]
    public class WaveEntry
    {
        [Header("Wave Info")]
        public int waveNumber;
        
        [Header("Enemy Counts")]
        [Tooltip("Number of FastWeak enemies")]
        public int fastWeakCount = 0;
        
        [Tooltip("Number of SlowStrong enemies")]
        public int slowStrongCount = 0;
        
        [Tooltip("Number of Ranged enemies")]
        public int rangedCount = 0;
        
        [Header("Elite Enemies")]
        [Tooltip("Number of FastWeak elite enemies")]
        public int eliteFastWeakCount = 0;
        
        [Tooltip("Number of SlowStrong elite enemies")]
        public int eliteSlowStrongCount = 0;
        
        [Tooltip("Number of Ranged elite enemies")]
        public int eliteRangedCount = 0;
        
        [Header("Wave Settings")]
        [Tooltip("Additional difficulty multiplier for this wave")]
        public float difficultyBonus = 0f;
        
        [Tooltip("Time in seconds between this wave and the next")]
        public float gracePeriod = 2.1f;

        /// <summary>
        /// Get total enemy count for this wave.
        /// </summary>
        public int TotalEnemyCount => fastWeakCount + slowStrongCount + rangedCount + 
                                      eliteFastWeakCount + eliteSlowStrongCount + eliteRangedCount;
    }

    /// <summary>
    /// Wave configuration data asset containing wave definitions.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "SciFiRogueLite/Wave Configuration")]
    public class WaveConfig : ScriptableObject
    {
        [Header("Wave Definitions")]
        [Tooltip("Waves for this level configuration")]
        public List<WaveEntry> waves = new List<WaveEntry>();

        [Header("Global Settings")]
        [Tooltip("Base difficulty multiplier increase per wave")]
        public float baseDifficultyIncrease = 0.15f;
        
        [Tooltip("Chance for emergency event (0-1)")]
        public float emergencyEventChance = 0.1f;
        
        [Tooltip("Emergency event enemy multiplier")]
        public float emergencyEnemyMultiplier = 2f;
        
        [Tooltip("Emergency event reward multiplier")]
        public float emergencyRewardMultiplier = 2f;
        
        [Tooltip("Grace period between waves in seconds")]
        public float gracePeriod = 2.1f;

        /// <summary>
        /// Get wave entry for specified wave number.
        /// </summary>
        public WaveEntry GetWave(int waveNumber)
        {
            if (waveNumber < 1 || waveNumber > waves.Count)
            {
                Debug.LogWarning($"Wave {waveNumber} out of range. Returning default.");
                return CreateDefaultWave(waveNumber);
            }
            return waves[waveNumber - 1];
        }

        /// <summary>
        /// Create default wave for out-of-range requests.
        /// </summary>
        private WaveEntry CreateDefaultWave(int waveNumber)
        {
            // Scale difficulty based on wave number
            int difficultyTier = Mathf.Max(0, (waveNumber - 1) / 3);
            float scaleFactor = 1f + (difficultyTier * 0.25f);

            return new WaveEntry
            {
                waveNumber = waveNumber,
                fastWeakCount = Mathf.RoundToInt(3 * scaleFactor),
                slowStrongCount = Mathf.RoundToInt(2 * scaleFactor),
                rangedCount = Mathf.RoundToInt(1 * scaleFactor),
                eliteFastWeakCount = waveNumber >= 3 ? 1 : 0,
                difficultyBonus = (waveNumber - 1) * baseDifficultyIncrease
            };
        }

        /// <summary>
        /// Generate default 5-wave configuration.
        /// </summary>
        public static WaveConfig CreateDefault()
        {
            WaveConfig config = CreateInstance<WaveConfig>();
            config.waves = new List<WaveEntry>
            {
                // Wave 1: 3 base enemies
                new WaveEntry
                {
                    waveNumber = 1,
                    fastWeakCount = 2,
                    slowStrongCount = 1,
                    rangedCount = 0,
                    difficultyBonus = 0f,
                    gracePeriod = 2.1f
                },
                // Wave 2: 5 base enemies
                new WaveEntry
                {
                    waveNumber = 2,
                    fastWeakCount = 2,
                    slowStrongCount = 2,
                    rangedCount = 1,
                    difficultyBonus = 0.15f,
                    gracePeriod = 2.1f
                },
                // Wave 3: 4 base + 1 elite
                new WaveEntry
                {
                    waveNumber = 3,
                    fastWeakCount = 2,
                    slowStrongCount = 1,
                    rangedCount = 1,
                    eliteFastWeakCount = 1,
                    difficultyBonus = 0.30f,
                    gracePeriod = 2.1f
                },
                // Wave 4: 6 base + 1 elite
                new WaveEntry
                {
                    waveNumber = 4,
                    fastWeakCount = 3,
                    slowStrongCount = 2,
                    rangedCount = 1,
                    eliteSlowStrongCount = 1,
                    difficultyBonus = 0.45f,
                    gracePeriod = 2.1f
                },
                // Wave 5: 5 base + 2 elite
                new WaveEntry
                {
                    waveNumber = 5,
                    fastWeakCount = 2,
                    slowStrongCount = 2,
                    rangedCount = 1,
                    eliteFastWeakCount = 1,
                    eliteRangedCount = 1,
                    difficultyBonus = 0.60f,
                    gracePeriod = 2.1f
                }
            };
            config.baseDifficultyIncrease = 0.15f;
            config.emergencyEventChance = 0.1f;
            config.emergencyEnemyMultiplier = 2f;
            config.emergencyRewardMultiplier = 2f;
            config.gracePeriod = 2.1f;
            return config;
        }
    }
}
