using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Achievements
{
    /// <summary>
    /// Achievement data definition for each achievement.
    /// </summary>
    [System.Serializable]
    public partial class AchievementData
    {
        public string id;
        public string name;
        public string description;
        public string iconName;
        public string steamId;
        public AchievementCategory category;
        public AchievementTrigger trigger;
    }

    public enum AchievementCategory
    {
        Wave,
        Endless,
        Challenge,
        Secret,
        Special
    }

    public enum AchievementTrigger
    {
        WaveComplete,
        EndlessWaveReached,
        ChallengeComplete,
        SecretDiscovered,
        RunComplete,
        BossDefeated,
        NoDamageRun,
        SpeedRun,
        NoUpgradesRun,
        TotalRuns
    }

    /// <summary>
    /// Static definitions for all achievements.
    /// </summary>
    public static class AchievementDefinitions
    {
        public static List<AchievementData> GetAllAchievements()
        {
            return new List<AchievementData>
            {
                // Wave achievements
                new AchievementData
                {
                    id = "WAVE_COMPLETE_1",
                    name = "Wave Master",
                    description = "Complete your first wave",
                    iconName = "wave_1",
                    steamId = "ACH_WAVE_1",
                    category = AchievementCategory.Wave,
                    trigger = AchievementTrigger.WaveComplete
                },
                new AchievementData
                {
                    id = "WAVE_COMPLETE_5",
                    name = "Wave Champion",
                    description = "Complete 5 waves in a single run",
                    iconName = "wave_5",
                    steamId = "ACH_WAVE_5",
                    category = AchievementCategory.Wave,
                    trigger = AchievementTrigger.WaveComplete
                },

                // Endless mode achievements
                new AchievementData
                {
                    id = "ENDLESS_5",
                    name = "Survivor",
                    description = "Reach wave 5 in endless mode",
                    iconName = "endless_5",
                    steamId = "ACH_ENDLESS_5",
                    category = AchievementCategory.Endless,
                    trigger = AchievementTrigger.EndlessWaveReached
                },
                new AchievementData
                {
                    id = "ENDLESS_10",
                    name = "Endurance",
                    description = "Reach wave 10 in endless mode",
                    iconName = "endless_10",
                    steamId = "ACH_ENDLESS_10",
                    category = AchievementCategory.Endless,
                    trigger = AchievementTrigger.EndlessWaveReached
                },

                // Challenge achievements
                new AchievementData
                {
                    id = "CHALLENGE_COMPLETE",
                    name = "Challenger",
                    description = "Complete a challenge mode",
                    iconName = "challenge",
                    steamId = "ACH_CHALLENGE",
                    category = AchievementCategory.Challenge,
                    trigger = AchievementTrigger.ChallengeComplete
                },

                // Secret achievements
                new AchievementData
                {
                    id = "SECRETS_ALL",
                    name = "Explorer",
                    description = "Discover all secrets",
                    iconName = "secrets",
                    steamId = "ACH_SECRETS_ALL",
                    category = AchievementCategory.Secret,
                    trigger = AchievementTrigger.SecretDiscovered
                },

                // Special achievements
                new AchievementData
                {
                    id = "FIRST_WIN",
                    name = "First Victory",
                    description = "Complete your first run",
                    iconName = "first_win",
                    steamId = "ACH_FIRST_WIN",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.RunComplete
                },
                new AchievementData
                {
                    id = "BOSS_KILL",
                    name = "Boss Slayer",
                    description = "Defeat a boss",
                    iconName = "boss",
                    steamId = "ACH_BOSS_KILL",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.BossDefeated
                },
                new AchievementData
                {
                    id = "NO_DAMAGE",
                    name = "Perfect",
                    description = "Complete a run taking no damage",
                    iconName = "perfect",
                    steamId = "ACH_NO_DAMAGE",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.NoDamageRun
                },
                new AchievementData
                {
                    id = "SPEED_RUN",
                    name = "Speed Demon",
                    description = "Complete a level in under 5 minutes",
                    iconName = "speed",
                    steamId = "ACH_SPEED_RUN",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.SpeedRun
                },
                new AchievementData
                {
                    id = "NO_UPGRADES",
                    name = "Hardcore",
                    description = "Complete a run without purchasing upgrades",
                    iconName = "hardcore",
                    steamId = "ACH_NO_UPGRADES",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.NoUpgradesRun
                },
                new AchievementData
                {
                    id = "RUNS_10",
                    name = "Veteran",
                    description = "Complete 10 runs",
                    iconName = "veteran",
                    steamId = "ACH_RUNS_10",
                    category = AchievementCategory.Special,
                    trigger = AchievementTrigger.TotalRuns
                }
            };
        }

        public static Dictionary<string, AchievementData> GetAchievementMap()
        {
            var achievements = GetAllAchievements();
            var map = new Dictionary<string, AchievementData>();
            foreach (var achievement in achievements)
            {
                map[achievement.id] = achievement;
            }
            return map;
        }
    }
}