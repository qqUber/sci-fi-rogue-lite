using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Tests
{
    /// <summary>
    /// Tests for DifficultyManager covering the linear GDD difficulty contract.
    /// </summary>
    [TestFixture]
    public class TestDifficultyManager
    {
        private GameObject testObject;
        private DifficultyManager difficultyManager;

        [SetUp]
        public void Setup()
        {
            testObject = new GameObject("TestDifficultyManager");
            difficultyManager = testObject.AddComponent<DifficultyManager>();
        }

        [TearDown]
        public void Teardown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
        }

        [Test]
        public void Test_GetDifficultyForLevel_Level0_ReturnsMinMultiplier()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 4.2f;

            float difficulty = difficultyManager.GetDifficultyForLevel(0);

            Assert.That(difficulty, Is.EqualTo(1.0f).Within(0.001f),
                "Level 0 should clamp to the minimum multiplier.");
        }

        [Test]
        public void Test_GetDifficultyForLevel_Level9_ReturnsLinearValue()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.perLevelIncrease = 0.15f;

            float difficulty = difficultyManager.GetDifficultyForLevel(9);

            Assert.That(difficulty, Is.EqualTo(2.2f).Within(0.001f),
                "Level 9 difficulty should follow the linear GDD formula.");
        }

        [Test]
        public void Test_GetDifficultyForLevel_IncreasesWithLevel()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.perLevelIncrease = 0.15f;

            float[] difficulties = new float[10];
            for (int i = 0; i < 10; i++)
            {
                difficulties[i] = difficultyManager.GetDifficultyForLevel(i);
            }

            for (int i = 1; i < 10; i++)
            {
                Assert.That(difficulties[i], Is.GreaterThanOrEqualTo(difficulties[i - 1]),
                    $"Level {i} difficulty should be >= level {i - 1}.");
            }
        }

        [Test]
        public void Test_GetDifficultyForLevel_UsesFixedStepIncrease()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.perLevelIncrease = 0.15f;

            float diff1 = difficultyManager.GetDifficultyForLevel(1);
            float diff2 = difficultyManager.GetDifficultyForLevel(2);
            float diff6 = difficultyManager.GetDifficultyForLevel(6);

            Assert.That(diff2 - diff1, Is.EqualTo(0.15f).Within(0.001f),
                "Each level should add the configured fixed step.");
            Assert.That(diff6, Is.EqualTo(1.75f).Within(0.001f),
                "Level 6 should follow the exact linear formula.");
        }

        [Test]
        public void Test_GetDifficultyForLevel_ClampedToConfiguredMaximum()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.perLevelIncrease = 0.5f;
            difficultyManager.maxMultiplier = 2.0f;

            float capped = difficultyManager.GetDifficultyForLevel(99);

            Assert.That(capped, Is.EqualTo(2.0f).Within(0.001f),
                "Difficulty should not exceed the configured cap.");
        }

        [Test]
        public void Test_GetBossMultiplier_ReturnsMinimumAtLevel0()
        {
            float bossMult = difficultyManager.GetBossMultiplier(0);

            Assert.That(bossMult, Is.EqualTo(1.5f).Within(0.01f),
                "Level 0 boss multiplier should be 1.5.");
        }

        [Test]
        public void Test_GetBossMultiplier_IncreasesWithLevel()
        {
            float boss0 = difficultyManager.GetBossMultiplier(0);
            float boss5 = difficultyManager.GetBossMultiplier(5);
            float boss9 = difficultyManager.GetBossMultiplier(9);

            Assert.That(boss5, Is.GreaterThan(boss0),
                "Level 5 boss should be harder than level 0.");
            Assert.That(boss9, Is.GreaterThan(boss5),
                "Level 9 boss should be harder than level 5.");
            Assert.That(boss9, Is.EqualTo(1.95f).Within(0.01f),
                "Level 9 boss multiplier should be 1.95.");
        }

        [Test]
        public void Test_GetBossMultiplier_AppliedOnTopOfLevelMultiplier()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.perLevelIncrease = 0.15f;

            float levelMult = difficultyManager.GetDifficultyForLevel(5);
            float bossMult = difficultyManager.GetBossMultiplier(5);
            float totalMult = levelMult * bossMult;

            Assert.That(totalMult, Is.EqualTo(1.6f * 1.75f).Within(0.01f),
                "Boss difficulty should compose with the level multiplier.");
        }

        [Test]
        public void Test_GetAllLevelMultipliers_Returns10Values()
        {
            float[] multipliers = difficultyManager.GetAllLevelMultipliers();

            Assert.That(multipliers, Is.Not.Null, "Result should not be null.");
            Assert.That(multipliers.Length, Is.EqualTo(10),
                "Should return exactly 10 level multipliers.");
        }

        [Test]
        public void Test_GetAllLevelMultipliers_MatchesIndividualCalls()
        {
            float[] allMultipliers = difficultyManager.GetAllLevelMultipliers();

            for (int i = 0; i < 10; i++)
            {
                float individual = difficultyManager.GetDifficultyForLevel(i);
                Assert.That(allMultipliers[i], Is.EqualTo(individual),
                    $"Level {i} multiplier should match individual call.");
            }
        }

        [Test]
        public void Test_DifficultyValues_WithinReasonableBounds()
        {
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 4.2f;

            float[] multipliers = difficultyManager.GetAllLevelMultipliers();

            for (int i = 0; i < multipliers.Length; i++)
            {
                Assert.That(multipliers[i], Is.GreaterThanOrEqualTo(1.0f),
                    $"Level {i} multiplier should be at least 1.0.");
                Assert.That(multipliers[i], Is.LessThanOrEqualTo(4.2f),
                    $"Level {i} multiplier should stay within the configured cap.");
            }
        }

        [Test]
        public void Test_BossMultiplier_LimitedRange()
        {
            float[] bossMults = new float[10];
            for (int i = 0; i < 10; i++)
            {
                bossMults[i] = difficultyManager.GetBossMultiplier(i);
            }

            for (int i = 0; i < 10; i++)
            {
                Assert.That(bossMults[i], Is.GreaterThanOrEqualTo(1.3f),
                    $"Level {i} boss multiplier should be at least 1.3.");
                Assert.That(bossMults[i], Is.LessThanOrEqualTo(2.5f),
                    $"Level {i} boss multiplier should not exceed 2.5.");
            }
        }
    }
}
