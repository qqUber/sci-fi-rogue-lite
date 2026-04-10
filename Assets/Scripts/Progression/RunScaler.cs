using UnityEngine;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Scales difficulty and rewards based on run number and zone.
    /// Pattern: Linear growth with exponential breakpoints at zones 3, 6, 9.
    /// </summary>
    public class RunScaler : MonoBehaviour
    {
        public static RunScaler Instance { get; private set; }

        [Header("Base Values")]
        public float baseEnemyHealth = 10f;
        public float baseEnemyDamage = 5f;
        public float baseEnemySpeed = 2f;

        [Header("Scaling Config")]
        public float linearGrowthRate = 0.1f;      // 10% per run
        public float breakpointMultiplier = 0.2f;   // 20% at zones 3, 6, 9
        public int[] breakpointZones = { 3, 6, 9 };

    [Header("Reward Scaling")]
    public float baseScrapMultiplier = 1f;
    public float scrapGrowthRate = 0.15f; // 15% more scrap per run

    public event System.Action<float> OnDifficultyChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        #region Difficulty Scaling

        /// <summary>
        /// Get difficulty multiplier for a run/zone combination.
        /// </summary>
        /// <param name="runNumber">Current run number (1-based)</param>
        /// <param name="zoneIndex">Current zone (1-based)</param>
        /// <returns>Multiplier applied to base stats</returns>
        public float GetDifficultyMultiplier(int runNumber, int zoneIndex)
        {
            // Check for breakpoint zones (3, 6, 9)
            foreach (int breakpoint in breakpointZones)
            {
                if (zoneIndex >= breakpoint && zoneIndex % 3 == 0)
                {
                    return 1f + (runNumber * breakpointMultiplier);
                }
            }

            // Linear growth between breakpoints
            return 1f + (runNumber * linearGrowthRate);
        }

        /// <summary>
        /// Scale enemy health for current run/zone.
        /// </summary>
        public float GetScaledHealth(int runNumber, int zoneIndex)
        {
            float multiplier = GetDifficultyMultiplier(runNumber, zoneIndex);
            return baseEnemyHealth * multiplier;
        }

        /// <summary>
        /// Scale enemy damage for current run/zone.
        /// </summary>
        public float GetScaledDamage(int runNumber, int zoneIndex)
        {
            float multiplier = GetDifficultyMultiplier(runNumber, zoneIndex);
            return baseEnemyDamage * multiplier;
        }

        /// <summary>
        /// Scale enemy speed for current run/zone.
        /// </summary>
        public float GetScaledSpeed(int runNumber, int zoneIndex)
        {
            // Speed scales more slowly (half rate)
            float multiplier = 1f + (runNumber * linearGrowthRate * 0.5f);
            
            // Cap speed to prevent impossible gameplay
            return Mathf.Min(baseEnemySpeed * multiplier, 5f);
        }

        /// <summary>
        /// Get enemy count multiplier for a room.
        /// </summary>
        public int GetEnemyCountMultiplier(int runNumber, int zoneIndex)
        {
            float multiplier = GetDifficultyMultiplier(runNumber, zoneIndex);
            return Mathf.CeilToInt(multiplier);
        }

        #endregion

        #region Reward Scaling

        /// <summary>
        /// Get scrap reward multiplier for current run.
        /// </summary>
        public float GetScrapMultiplier(int runNumber)
        {
            return baseScrapMultiplier + ((runNumber - 1) * scrapGrowthRate);
        }

        /// <summary>
        /// Scale scrap from enemy kill.
        /// </summary>
        public int GetScaledScrapPerEnemy(int runNumber)
        {
            int baseAmount = CurrencySystem.Instance?.scrapPerEnemy ?? 1;
            return Mathf.CeilToInt(baseAmount * GetScrapMultiplier(runNumber));
        }

        /// <summary>
        /// Scale scrap from chest.
        /// </summary>
        public int GetScaledScrapPerChest(int runNumber)
        {
            int baseAmount = CurrencySystem.Instance?.scrapPerChest ?? 10;
            return Mathf.CeilToInt(baseAmount * GetScrapMultiplier(runNumber));
        }

        /// <summary>
        /// Scale scrap from room clear bonus.
        /// </summary>
        public int GetScaledScrapPerRoom(int runNumber)
        {
            int baseAmount = CurrencySystem.Instance?.scrapPerRoomClear ?? 5;
            return Mathf.CeilToInt(baseAmount * GetScrapMultiplier(runNumber));
        }

        #endregion

        #region Boss Scaling

        /// <summary>
        /// Get boss difficulty multiplier (scales harder than normal enemies).
        /// </summary>
        public float GetBossMultiplier(int runNumber, int zoneIndex)
        {
            float baseDifficulty = GetDifficultyMultiplier(runNumber, zoneIndex);
            return baseDifficulty * 1.5f; // Bosses are 50% harder
        }

        /// <summary>
        /// Get boss health for current run/zone.
        /// </summary>
        public float GetBossHealth(int runNumber, int zoneIndex)
        {
            float baseBossHealth = baseEnemyHealth * 10f; // Bosses have 10x health
            return baseBossHealth * GetBossMultiplier(runNumber, zoneIndex);
        }

        /// <summary>
        /// Get boss scrap reward.
        /// </summary>
        public int GetBossScrapReward(int runNumber)
        {
            int baseReward = 50;
            return Mathf.CeilToInt(baseReward * GetScrapMultiplier(runNumber));
        }

        #endregion

        #region Zone Transition

        /// <summary>
        /// Called when entering a new zone - returns true if zone is a difficulty breakpoint.
        /// </summary>
        public bool IsBreakpointZone(int zoneIndex)
        {
            foreach (int breakpoint in breakpointZones)
            {
                if (zoneIndex == breakpoint) return true;
            }
            return false;
        }

        /// <summary>
        /// Get zone transition message (for UI display).
        /// </summary>
        public string GetZoneTransitionMessage(int zoneIndex)
        {
            if (zoneIndex == 3)
                return "ZONE 3: Difficulty increases!";
            if (zoneIndex == 6)
                return "ZONE 6: Hard mode begins!";
            if (zoneIndex == 9)
                return "ZONE 9: Final challenge!";

            return "";
        }

        #endregion
    }
}