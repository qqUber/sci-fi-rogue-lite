using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Tests
{
    /// <summary>
    /// Tests for EnemySpawner difficulty integration.
    /// Per D-07: Difficulty scaling applied consistently for all enemies in same level.
    /// </summary>
    [TestFixture]
    public class TestEnemySpawnerDifficulty
    {
        private GameObject spawnerObject;
        private EnemySpawner spawner;
        private GameObject managerObject;
        private DifficultyManager difficultyManager;
        private GameObject enemyPrefab;

        [SetUp]
        public void Setup()
        {
            // Create DifficultyManager
            managerObject = new GameObject("DifficultyManager");
            difficultyManager = managerObject.AddComponent<DifficultyManager>();

            // Create EnemySpawner
            spawnerObject = new GameObject("EnemySpawner");
            spawner = spawnerObject.AddComponent<EnemySpawner>();

            // Create basic enemy prefab
            enemyPrefab = new GameObject("TestEnemy");
            enemyPrefab.AddComponent<HitDetection>();
            enemyPrefab.AddComponent<EnemyManager>();
        }

        [TearDown]
        public void Teardown()
        {
            if (spawnerObject != null) Object.DestroyImmediate(spawnerObject);
            if (managerObject != null) Object.DestroyImmediate(managerObject);
            if (enemyPrefab != null) Object.DestroyImmediate(enemyPrefab);
            DifficultyManager.Instance = null;
            EnemySpawner.Instance = null;
        }

        [Test]
        public void Test_SpawnEnemy_AppliesDifficultyScaling()
        {
            // Arrange: Configure difficulty for level 5
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;
            float expectedMult = difficultyManager.GetDifficultyForLevel(5);

            // Act: Spawn enemy at level 5
            Vector3 spawnPos = Vector3.zero;
            GameObject enemy = spawner.SpawnEnemy(enemyPrefab, spawnPos, 5);

            // Assert: Enemy should have scaled stats
            Assert.That(enemy, Is.Not.Null, "Enemy should be spawned");

            var hitDetection = enemy.GetComponent<HitDetection>();
            Assert.That(hitDetection, Is.Not.Null, "Enemy should have HitDetection");

            // Health should be scaled
            float baseHealth = enemyPrefab.GetComponent<HitDetection>().maxHealth;
            float expectedHealth = Mathf.Round(baseHealth * expectedMult);
            Assert.That(hitDetection.maxHealth, Is.EqualTo(expectedHealth),
                "Enemy health should be scaled by difficulty multiplier");
        }

        [Test]
        public void Test_SpawnEnemy_HigherLevel_HarderEnemy()
        {
            // Arrange: Configure difficulty
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Spawn enemies at different levels
            GameObject enemy1 = spawner.SpawnEnemy(enemyPrefab, Vector3.zero, 1);
            GameObject enemy5 = spawner.SpawnEnemy(enemyPrefab, Vector3.zero, 5);

            // Assert: Level 5 enemy should be harder than level 1
            var hit1 = enemy1.GetComponent<HitDetection>();
            var hit5 = enemy5.GetComponent<HitDetection>();

            Assert.That(hit5.maxHealth, Is.GreaterThan(hit1.maxHealth),
                "Level 5 enemy should have more health than level 1 enemy");
        }

        [Test]
        public void Test_SpawnEnemy_SameLevelConsistentDifficulty()
        {
            // Arrange: Configure difficulty
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Spawn multiple enemies at same level
            GameObject enemy1 = spawner.SpawnEnemy(enemyPrefab, Vector3.zero, 3);
            GameObject enemy2 = spawner.SpawnEnemy(enemyPrefab, Vector3.zero, 3);
            GameObject enemy3 = spawner.SpawnEnemy(enemyPrefab, Vector3.zero, 3);

            // Assert: All enemies at same level should have same difficulty
            var hit1 = enemy1.GetComponent<HitDetection>();
            var hit2 = enemy2.GetComponent<HitDetection>();
            var hit3 = enemy3.GetComponent<HitDetection>();

            Assert.That(hit1.maxHealth, Is.EqualTo(hit2.maxHealth),
                "Enemies at same level should have same health");
            Assert.That(hit2.maxHealth, Is.EqualTo(hit3.maxHealth),
                "Enemies at same level should have same health");
        }
    }

    /// <summary>
    /// Tests for BossSpawner difficulty integration.
    /// Per D-07: Boss difficulty scales with level progression.
    /// </summary>
    [TestFixture]
    public class TestBossSpawnerDifficulty
    {
        private GameObject spawnerObject;
        private BossSpawner spawner;
        private GameObject managerObject;
        private DifficultyManager difficultyManager;

        [SetUp]
        public void Setup()
        {
            // Create DifficultyManager
            managerObject = new GameObject("DifficultyManager");
            difficultyManager = managerObject.AddComponent<DifficultyManager>();
        }

        [TearDown]
        public void Teardown()
        {
            if (spawnerObject != null) Object.DestroyImmediate(spawnerObject);
            if (managerObject != null) Object.DestroyImmediate(managerObject);
            DifficultyManager.Instance = null;
            BossSpawner.Instance = null;
        }

        [Test]
        public void Test_BossDifficulty_CompositeScaling()
        {
            // Arrange: Configure difficulty
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Calculate total boss difficulty for level 5
            float levelMult = difficultyManager.GetDifficultyForLevel(5);
            float bossMult = difficultyManager.GetBossMultiplier(5);
            float totalMult = levelMult * bossMult;

            // Assert: Boss should have both level and boss multipliers applied
            // Level 5: ~2.0 S-Curve, Boss: 1.75 (1.5 + 5*0.05)
            Assert.That(totalMult, Is.GreaterThan(levelMult),
                "Boss total multiplier should include boss multiplier on top of level");
            Assert.That(bossMult, Is.EqualTo(1.75f).Within(0.01f),
                "Level 5 boss multiplier should be 1.75");
        }

        [Test]
        public void Test_BossDifficulty_HigherLevel_HarderBoss()
        {
            // Arrange: Configure difficulty
            difficultyManager.minMultiplier = 1.0f;
            difficultyManager.maxMultiplier = 3.2f;

            // Act: Calculate boss difficulties for different levels
            float total1 = difficultyManager.GetDifficultyForLevel(1) * difficultyManager.GetBossMultiplier(1);
            float total5 = difficultyManager.GetDifficultyForLevel(5) * difficultyManager.GetBossMultiplier(5);
            float total9 = difficultyManager.GetDifficultyForLevel(9) * difficultyManager.GetBossMultiplier(9);

            // Assert: Higher level bosses should be harder
            Assert.That(total5, Is.GreaterThan(total1),
                "Level 5 boss should be harder than level 1 boss");
            Assert.That(total9, Is.GreaterThan(total5),
                "Level 9 boss should be harder than level 5 boss");
        }

        [Test]
        public void Test_BossDifficulty_ScalingFormula()
        {
            // Arrange: Boss multiplier formula: 1.5 + level * 0.05

            // Act & Assert: Verify formula for all levels
            for (int level = 0; level < 10; level++)
            {
                float expected = 1.5f + (level * 0.05f);
                float actual = difficultyManager.GetBossMultiplier(level);
                Assert.That(actual, Is.EqualTo(expected).Within(0.001f),
                    $"Level {level} boss multiplier should match formula");
            }
        }
    }
}
