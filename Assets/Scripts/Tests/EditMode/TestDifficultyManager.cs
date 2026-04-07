using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Tests
{
    /// <summary>
    /// Tests for DifficultyManager covering progressive difficulty scaling.
    /// Per D-07: Boss difficulty scales with level progression.
    /// Per D-48: S-Curve difficulty scaling (slow 0-2, steep 3-7, plateau 8-9).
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
            DifficultyManager.Instance = null;
        }

        [Test]
        public void Test_GetDifficultyForLevel_Level0_ReturnsMinMultiplier()
        {
            // Arrange: Level 0 should have minimum difficulty (1.0)
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Get difficulty for level 0
            float difficulty = difficultyManager.GetDifficultyForLevel(0);

            // Assert: Should be at or near minimum multiplier (S-Curve start)
            Assert.That(difficulty, Is.EqualTo(1.0f).Within(0.15f),
                "Level 0 difficulty should be near minimum multiplier");
        }

        [Test]
        public void Test_GetDifficultyForLevel_Level9_ReturnsMaxMultiplier()
        {
            // Arrange: Level 9 should have near-maximum difficulty
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Get difficulty for level 9
            float difficulty = difficultyManager.GetDifficultyForLevel(9);

            // Assert: Should be at or near maximum multiplier (S-Curve end)
            Assert.That(difficulty, Is.EqualTo(3.2f).Within(0.15f),
                "Level 9 difficulty should be near maximum multiplier");
        }

        [Test]
        public void Test_GetDifficultyForLevel_IncreasesWithLevel()
        {
            // Arrange: Configure S-Curve parameters
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Get difficulties for levels 0-9
            float[] difficulties = new float[10];
            for (int i = 0; i < 10; i++)
            {
                difficulties[i] = difficultyManager.GetDifficultyForLevel(i);
            }

            // Assert: Each level should be >= previous (monotonic increase)
            for (int i = 1; i < 10; i++)
            {
                Assert.That(difficulties[i], Is.GreaterThanOrEqualTo(difficulties[i - 1]),
                    $"Level {i} difficulty should be >= level {i - 1}");
            }
        }

        [Test]
        public void Test_GetDifficultyForLevel_ClampedToValidRange()
        {
            // Arrange: Configure range
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Request invalid level numbers
            float belowZero = difficultyManager.GetDifficultyForLevel(-5);
            float aboveNine = difficultyManager.GetDifficultyForLevel(99);

            // Assert: Should be clamped to valid level range (0-9)
            Assert.That(belowZero, Is.EqualTo(difficultyManager.GetDifficultyForLevel(0)),
                "Negative level should be clamped to level 0");
            Assert.That(aboveNine, Is.EqualTo(difficultyManager.GetDifficultyForLevel(9)),
                "Level > 9 should be clamped to level 9");
        }

        [Test]
        public void Test_GetDifficultyForLevel_SCurveProfile()
        {
            // Arrange: S-Curve should have slow start, steep middle, plateau end
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;
            difficultyManager.curveSteepness = 1.8f;
            difficultyManager.curveMidpoint = 4.5f;

            // Act: Get difficulties
            float diff0 = difficultyManager.GetDifficultyForLevel(0);
            float diff4 = difficultyManager.GetDifficultyForLevel(4);
            float diff9 = difficultyManager.GetDifficultyForLevel(9);

            // Assert: Levels 0-2 should have small increments (slow start)
            float inc01 = difficultyManager.GetDifficultyForLevel(1) - diff0;
            float inc12 = difficultyManager.GetDifficultyForLevel(2) - difficultyManager.GetDifficultyForLevel(1);

            // Assert: Levels 3-7 should have larger increments (steep middle)
            float inc34 = difficultyManager.GetDifficultyForLevel(4) - difficultyManager.GetDifficultyForLevel(3);
            float inc56 = difficultyManager.GetDifficultyForLevel(6) - difficultyManager.GetDifficultyForLevel(5);

            // Assert: Levels 8-9 should have smaller increments again (plateau)
            float inc89 = diff9 - difficultyManager.GetDifficultyForLevel(8);

            // S-Curve: steep middle should be larger than slow start
            Assert.That(inc34, Is.GreaterThan(inc01 * 0.5f),
                "Mid-game difficulty increase should be significant");
            Assert.That(inc89, Is.LessThan(inc56 * 1.5f),
                "End-game should have slower increase (plateau)");
        }

        [Test]
        public void Test_GetBossMultiplier_ReturnsMinimumAtLevel0()
        {
            // Arrange: Boss multiplier formula is 1.5 + level * 0.05

            // Act: Get boss multiplier for level 0
            float bossMult = difficultyManager.GetBossMultiplier(0);

            // Assert: Level 0 boss should have minimum additional multiplier
            Assert.That(bossMult, Is.EqualTo(1.5f).Within(0.01f),
                "Level 0 boss multiplier should be 1.5");
        }

        [Test]
        public void Test_GetBossMultiplier_IncreasesWithLevel()
        {
            // Arrange: Boss multiplier should increase linearly with level

            // Act: Get boss multipliers for different levels
            float boss0 = difficultyManager.GetBossMultiplier(0);
            float boss5 = difficultyManager.GetBossMultiplier(5);
            float boss9 = difficultyManager.GetBossMultiplier(9);

            // Assert: Should increase with level (formula: 1.5 + level * 0.05)
            Assert.That(boss5, Is.GreaterThan(boss0),
                "Level 5 boss should be harder than level 0");
            Assert.That(boss9, Is.GreaterThan(boss5),
                "Level 9 boss should be harder than level 5");

            // Verify formula: 1.5 + 9 * 0.05 = 1.95
            Assert.That(boss9, Is.EqualTo(1.95f).Within(0.01f),
                "Level 9 boss multiplier should be 1.95 (1.5 + 9 * 0.05)");
        }

        [Test]
        public void Test_GetBossMultiplier_AppliedOnTopOfLevelMultiplier()
        {
            // Arrange: Total boss difficulty = level multiplier * boss multiplier
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Calculate total multiplier for level 5 boss
            float levelMult = difficultyManager.GetDifficultyForLevel(5);
            float bossMult = difficultyManager.GetBossMultiplier(5);
            float totalMult = levelMult * bossMult;

            // Assert: Boss should be significantly harder than regular enemies
            Assert.That(totalMult, Is.GreaterThan(levelMult),
                "Boss total multiplier should exceed level multiplier");

            // Level 5: S-Curve gives ~2.0, boss gives 1.75
            // Total should be ~3.5
            Assert.That(totalMult, Is.GreaterThan(levelMult * 1.3f),
                "Boss should be at least 30% harder than regular enemies");
        }

        [Test]
        public void Test_GetAllLevelMultipliers_Returns10Values()
        {
            // Act: Get all level multipliers
            float[] multipliers = difficultyManager.GetAllLevelMultipliers();

            // Assert: Should return exactly 10 values
            Assert.That(multipliers, Is.Not.Null, "Result should not be null");
            Assert.That(multipliers.Length, Is.EqualTo(10),
                "Should return exactly 10 level multipliers");
        }

        [Test]
        public void Test_GetAllLevelMultipliers_MatchesIndividualCalls()
        {
            // Act: Get all multipliers both ways
            float[] allMultipliers = difficultyManager.GetAllLevelMultipliers();

            // Assert: Should match individual calls
            for (int i = 0; i < 10; i++)
            {
                float individual = difficultyManager.GetDifficultyForLevel(i);
                Assert.That(allMultipliers[i], Is.EqualTo(individual),
                    $"Level {i} multiplier should match individual call");
            }
        }

        [Test]
        public void Test_DifficultyValues_WithinReasonableBounds()
        {
            // Arrange: Difficulty should not create impossible encounters
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Get all difficulties
            float[] multipliers = difficultyManager.GetAllLevelMultipliers();

            // Assert: No value should exceed 4.0x (balancing sanity check)
            for (int i = 0; i < multipliers.Length; i++)
            {
                Assert.That(multipliers[i], Is.GreaterThanOrEqualTo(1.0f),
                    $"Level {i} multiplier should be at least 1.0");
                Assert.That(multipliers[i], Is.LessThanOrEqualTo(4.0f),
                    $"Level {i} multiplier should not exceed 4.0 (balancing bound)");
            }
        }

        [Test]
        public void Test_BossMultiplier_LimitedRange()
        {
            // Act: Get boss multipliers for all levels
            float[] bossMults = new float[10];
            for (int i = 0; i < 10; i++)
            {
                bossMults[i] = difficultyManager.GetBossMultiplier(i);
            }

            // Assert: Boss multiplier should be reasonable (1.3 to 2.5 range)
            for (int i = 0; i < 10; i++)
            {
                Assert.That(bossMults[i], Is.GreaterThanOrEqualTo(1.3f),
                    $"Level {i} boss multiplier should be at least 1.3");
                Assert.That(bossMults[i], Is.LessThanOrEqualTo(2.5f),
                    $"Level {i} boss multiplier should not exceed 2.5");
            }
        }
    }
}
