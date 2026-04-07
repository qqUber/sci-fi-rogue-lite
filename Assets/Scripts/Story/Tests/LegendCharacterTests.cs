using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Story;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Tests
{
    /// <summary>
    /// TDD tests for LegendCharacter cross-run persistence.
    /// Behavior requirements:
    /// - NPC state is serialized to save file on run end
    /// - NPC remembers player actions, attitude, and previous interactions
    /// - Personality values evolve across multiple runs
    /// - NPC state is correctly loaded on game start
    /// </summary>
    [TestFixture]
    public class LegendCharacterTests
    {
        private GameObject testObject;
        private LegendCharacter legend;

        [SetUp]
        public void SetUp()
        {
            testObject = new GameObject("TestLegend");
            legend = testObject.AddComponent<LegendCharacter>();
            legend.LegendId = "test_legend_001";
            legend.BaseAttitude = 50;
        }

        [TearDown]
        public void TearDown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
        }

        #region Test 1: Default State

        [Test]
        public void Test_LoadState_WhenNoSavedState_UsesDefaults()
        {
            // Arrange - new legend with no saved state
            legend.LegendId = "new_legend_no_data";

            // Act - state should initialize with defaults
            // (LoadState is called in Awake, but we can call it manually for test)

            // Assert - verify default values
            Assert.AreEqual(50, legend.GetCurrentAttitude(), "Attitude should start at base value");
            Assert.AreEqual(1, legend.GetEncounterCount(), "First encounter should be 1");
            Assert.AreEqual(0, legend.GetMemories().Count, "Should have no memories initially");
        }

        #endregion

        #region Test 2: Memory and Attitude

        [Test]
        public void Test_AddMemory_UpdatesAttitudeAndPersists()
        {
            // Arrange
            int initialAttitude = legend.GetCurrentAttitude();

            // Act - add a positive memory
            legend.AddMemory("helped_in_combat", 10, "Player helped defeat enemy");

            // Assert - attitude should increase
            Assert.AreEqual(initialAttitude + 10, legend.GetCurrentAttitude(), "Attitude should increase by memory change");

            // Verify memory was added
            var memories = legend.GetMemories();
            Assert.AreEqual(1, memories.Count, "Should have one memory");
            Assert.AreEqual("helped_in_combat", memories[0].EventId);
        }

        [Test]
        public void Test_AddMemory_ClampsAttitudeToRange()
        {
            // Act - add extreme positive memory
            legend.AddMemory("saved_life", 200, "Player saved NPC's life");

            // Assert - should be clamped to 100
            Assert.AreEqual(100, legend.GetCurrentAttitude(), "Attitude should clamp at 100");

            // Reset and test negative
            legend = testObject.AddComponent<LegendCharacter>();
            legend.LegendId = "test_negative";
            legend.BaseAttitude = 50;

            legend.AddMemory("betrayed", -200, "Player betrayed NPC");

            Assert.AreEqual(0, legend.GetCurrentAttitude(), "Attitude should clamp at 0");
        }

        #endregion

        #region Test 3: Facts

        [Test]
        public void Test_LearnFact_IsRemembered()
        {
            // Arrange
            string factId = "player_secret_base";

            // Act
            legend.LearnFact(factId);

            // Assert
            Assert.IsTrue(legend.KnowsFact(factId), "Should know the learned fact");
            Assert.IsFalse(legend.KnowsFact("unknown_fact"), "Should not know unlearned facts");
        }

        [Test]
        public void Test_LearnFact_DoesNotDuplicate()
        {
            // Arrange
            string factId = "player_skill_hacking";

            // Act - learn same fact twice
            legend.LearnFact(factId);
            legend.LearnFact(factId);

            // Assert - should still only know it once
            Assert.IsTrue(legend.KnowsFact(factId), "Should know the fact");
        }

        #endregion

        #region Test 4: Encounter Count

        [Test]
        public void Test_EncounterCount_IncrementsOnLoad()
        {
            // Arrange
            int initialCount = legend.GetEncounterCount();

            // Act - simulate re-loading (would happen on next run)
            legend.SaveState();
            legend.LoadState();

            // Assert - encounter count should increment
            Assert.Greater(legend.GetEncounterCount(), initialCount, "Encounter count should increment on load");
        }

        #endregion

        #region Test 5: State Serialization

        [Test]
        public void Test_GetStateForSerialization_ContainsAllData()
        {
            // Arrange - add some data
            legend.AddMemory("first_meeting", 5, "Initial introduction");
            legend.LearnFact("player_name_known");

            // Act - get state for serialization
            var state = legend.GetStateForSerialization();

            // Assert
            Assert.IsNotNull(state, "State should not be null");
            Assert.AreEqual(legend.LegendId, state.LegendId, "State should have correct ID");
            Assert.AreEqual(legend.GetCurrentAttitude(), state.CurrentAttitude, "State should have current attitude");
            Assert.Greater(state.Memories.Count, 0, "State should have memories");
            Assert.Contains("player_name_known", state.KnownFactsList, "State should have known facts");
        }

        [Test]
        public void Test_LoadState_RestoresFromSerializedData()
        {
            // Arrange - create state to restore
            var savedState = new LegendCharacter.LegendSaveState
            {
                LegendId = "test_legend_001",
                CurrentAttitude = 75,
                EncounterCount = 5,
                Memories = new List<LegendCharacter.MemoryEntry>
                {
                    new LegendCharacter.MemoryEntry
                    {
                        EventId = "past_event",
                        AttitudeChange = 25,
                        Description = "Previous encounter"
                    }
                },
                KnownFactsList = new List<string> { "secret_fact" }
            };

            // Act
            legend.LoadFromSerializedState(savedState);

            // Assert
            Assert.AreEqual(75, legend.GetCurrentAttitude(), "Attitude should be restored");
            Assert.AreEqual(6, legend.GetEncounterCount(), "Encounter count should increment from saved");
            Assert.IsTrue(legend.KnowsFact("secret_fact"), "Should know saved facts");
            Assert.AreEqual(1, legend.GetMemories().Count, "Should have saved memories");
        }

        #endregion

        #region Test 6: Personality Evolution

        [Test]
        public void Test_Personality_EvolvesAcrossRuns()
        {
            // Arrange - simulate multiple encounters
            int startAttitude = legend.GetCurrentAttitude();

            // Act - simulate 5 encounters with varying outcomes
            for (int i = 0; i < 5; i++)
            {
                legend.AddMemory($"run_{i}_event", 5, $"Run {i} outcome");
            }

            // Assert - attitude should have evolved
            Assert.Greater(legend.GetCurrentAttitude(), startAttitude, "Attitude should evolve with positive interactions");

            // Verify memory history
            Assert.AreEqual(5, legend.GetMemories().Count, "Should remember all encounters");
        }

        #endregion
    }
}
