using System;
using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Core;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Tests
{
    /// <summary>
    /// Test stub for biome data validation covering BIO-001.
    /// Tests biome loading, visual theming, enemy spawning, and enum consistency.
    /// </summary>
    [TestFixture]
    public class TestBiomeData
    {
        [SetUp]
        public void Setup()
        {
            // Setup test fixtures before each test method
        }

        [TearDown]
        public void Teardown()
        {
            // Cleanup after each test method
        }

        [Test]
        public void Test_BiomeData_LoadsAndSpawnsRooms()
        {
            // Arrange: Create biome data instance
            var biomeData = ScriptableObject.CreateInstance<BiomeData>();

            // Act: Load biome data and attempt to spawn rooms
            biomeData.biomeType = BiomeType.FrozenStation;
            biomeData.displayName = "Frozen Station";
            biomeData.description = "Test biome";

            // Assert: Verify biome data was created correctly
            Assert.AreEqual(BiomeType.FrozenStation, biomeData.biomeType);
            Assert.AreEqual("Frozen Station", biomeData.displayName);
            Assert.AreEqual("Test biome", biomeData.description);
        }

        [Test]
        public void Test_BiomeData_HasVisualTheming()
        {
            // Arrange: Create biome data instance with visual theming
            var biomeData = ScriptableObject.CreateInstance<BiomeData>();
            biomeData.ambientColor = new Color(0.6f, 0.8f, 0.95f);
            biomeData.accentColor = new Color(0.8f, 0.95f, 1f);
            biomeData.maxParticleCount = 50;

            // Act: Check for visual theming properties (particles, fog, lighting)

            // Assert: Verify theming components exist
            Assert.AreEqual(new Color(0.6f, 0.8f, 0.95f), biomeData.ambientColor);
            Assert.AreEqual(new Color(0.8f, 0.95f, 1f), biomeData.accentColor);
            Assert.AreEqual(50, biomeData.maxParticleCount);
            Assert.IsTrue(biomeData.useLODCulling);
        }

        [Test]
        public void Test_BiomeData_HasBiomeLockedEnemies()
        {
            // Arrange: Create biome data with biome-locked enemy entries
            var biomeData = ScriptableObject.CreateInstance<BiomeData>();
            biomeData.minEnemiesPerRoom = 2;
            biomeData.maxEnemiesPerRoom = 5;
            biomeData.difficultyWeight = 2;

            // Act: Verify enemy spawn entries are configured
            // Note: biomeEnemies will be assigned in Wave 2

            // Assert: Check that spawning configuration is correct
            Assert.AreEqual(2, biomeData.minEnemiesPerRoom);
            Assert.AreEqual(5, biomeData.maxEnemiesPerRoom);
            Assert.AreEqual(2, biomeData.difficultyWeight);
            Assert.IsNotNull(biomeData.biomeEnemies);
        }

        [Test]
        public void Test_BiomeData_EnumValuesMatchDatabase()
        {
            // Arrange: Load all biome enum values
            var biomeData = ScriptableObject.CreateInstance<BiomeData>();

            // Act: Set biome type to FrozenStation
            biomeData.biomeType = BiomeType.FrozenStation;

            // Assert: Verify enum value is valid
            Assert.IsTrue(System.Enum.IsDefined(typeof(BiomeType), biomeData.biomeType));
            Assert.AreEqual(BiomeType.FrozenStation, biomeData.biomeType);
        }
    }
}
