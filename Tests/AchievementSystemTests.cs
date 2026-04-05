using NUnit.Framework;
using SciFiRogueLite.Achievements;
using System.Collections.Generic;

namespace Tests.Systems
{
    public class AchievementSystemTests
    {
        [Test]
        public void AchievementSystem_TracksUnlockedAchievements()
        {
            var system = new AchievementSystem();
            
            system.UnlockAchievement("FIRST_WIN");
            Assert.IsTrue(system.IsAchievementUnlocked("FIRST_WIN"));
        }

        [Test]
        public void AchievementSystem_DoesNotDuplicateUnlocks()
        {
            var system = new AchievementSystem();
            int unlockCount = 0;
            system.OnAchievementUnlocked += (id) => unlockCount++;

            system.UnlockAchievement("FIRST_WIN");
            system.UnlockAchievement("FIRST_WIN");
            
            Assert.AreEqual(1, unlockCount);
        }

        [Test]
        public void AchievementSystem_InitializesWithEmptyState()
        {
            var system = new AchievementSystem();
            
            Assert.IsFalse(system.IsAchievementUnlocked("ANY_ACHIEVEMENT"));
        }

        [Test]
        public void AchievementSystem_DefinesAll12BaseAchievements()
        {
            var definitions = AchievementDefinitions.GetAllAchievements();
            
            Assert.GreaterOrEqual(definitions.Count, 12);
        }

        [Test]
        public void AchievementSystem_ProvidesSteamIds()
        {
            var definitions = AchievementDefinitions.GetAllAchievements();
            
            foreach (var achievement in definitions)
            {
                Assert.IsNotNull(achievement.steamId);
                Assert.IsNotEmpty(achievement.steamId);
            }
        }

        [Test]
        public void AchievementSystem_TriggersUnlockEvent()
        {
            var system = new AchievementSystem();
            string unlockedId = null;
            system.OnAchievementUnlocked += (id) => unlockedId = id;

            system.UnlockAchievement("TEST_ACHIEVEMENT");
            
            Assert.AreEqual("TEST_ACHIEVEMENT", unlockedId);
        }
    }
}

namespace SciFiRogueLite.Achievements
{
    // Minimal stub for testing
    public class AchievementSystem
    {
        private readonly HashSet<string> unlockedAchievements = new HashSet<string>();
        public event System.Action<string> OnAchievementUnlocked;

        public void UnlockAchievement(string achievementId)
        {
            if (unlockedAchievements.Contains(achievementId)) return;
            unlockedAchievements.Add(achievementId);
            OnAchievementUnlocked?.Invoke(achievementId);
        }

        public bool IsAchievementUnlocked(string achievementId)
        {
            return unlockedAchievements.Contains(achievementId);
        }
    }

    public class AchievementData
    {
        public string id;
        public string name;
        public string description;
        public string steamId;
    }

    public static class AchievementDefinitions
    {
        public static List<AchievementData> GetAllAchievements()
        {
            return new List<AchievementData>
            {
                new AchievementData { id = "FIRST_WIN", name = "First Victory", description = "Complete your first run", steamId = "ACH_FIRST_WIN" },
                new AchievementData { id = "ENDLESS_5", name = "Survivor", description = "Reach wave 5 in endless mode", steamId = "ACH_ENDLESS_5" },
                new AchievementData { id = "ENDLESS_10", name = "Endurance", description = "Reach wave 10 in endless mode", steamId = "ACH_ENDLESS_10" },
                new AchievementData { id = "SECRETS_ALL", name = "Explorer", description = "Discover all secrets", steamId = "ACH_SECRETS_ALL" },
                new AchievementData { id = "NO_DAMAGE", name = "Perfect", description = "Complete a run taking no damage", steamId = "ACH_NO_DAMAGE" },
                new AchievementData { id = "SPEED_RUN", name = "Speed Demon", description = "Complete a level in under 5 minutes", steamId = "ACH_SPEED_RUN" },
                new AchievementData { id = "NO_UPGRADES", name = "Hardcore", description = "Complete a run without purchasing upgrades", steamId = "ACH_NO_UPGRADES" },
                new AchievementData { id = "BOSS_KILL", name = "Boss Slayer", description = "Defeat a boss", steamId = "ACH_BOSS_KILL" },
                new AchievementData { id = "WAVE_COMPLETE_1", name = "Wave Master", description = "Complete wave 1", steamId = "ACH_WAVE_1" },
                new AchievementData { id = "WAVE_COMPLETE_5", name = "Wave Champion", description = "Complete wave 5", steamId = "ACH_WAVE_5" },
                new AchievementData { id = "CHALLENGE_COMPLETE", name = "Challenger", description = "Complete a challenge mode", steamId = "ACH_CHALLENGE" },
                new AchievementData { id = "RUNS_10", name = "Veteran", description = "Complete 10 runs", steamId = "ACH_RUNS_10" }
            };
        }
    }
}