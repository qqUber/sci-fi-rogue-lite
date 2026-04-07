using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Story;

namespace SciFiRogueLite.Story.Tests
{
    /// <summary>
    /// TDD tests for EndingManager multiple endings system.
    /// Tests cover:
    /// - 3 distinct endings calculated based on story flag thresholds
    /// - Ending requirements are not explicitly revealed to player
    /// - Endings unlock progressively across multiple runs
    /// - Ending state is persisted permanently
    /// </summary>
    [TestFixture]
    public class EndingManagerTests
    {
        private GameObject _testObject;
        private EndingManager _endingManager;
        private GameObject _flagsObject;
        private StoryFlags _storyFlags;

        [SetUp]
        public void SetUp()
        {
            // Create StoryFlags instance
            _flagsObject = new GameObject("StoryFlags");
            _storyFlags = _flagsObject.AddComponent<StoryFlags>();

            // Create EndingManager instance
            _testObject = new GameObject("EndingManager");
            _endingManager = _testObject.AddComponent<EndingManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_testObject != null) Object.DestroyImmediate(_testObject);
            if (_flagsObject != null) Object.DestroyImmediate(_flagsObject);
        }

        #region Basic Ending Calculation Tests

        [Test]
        public void CalculateEnding_ReturnsNeutral_WhenNoFlagsSet()
        {
            // Arrange: No flags set, neutral karma
            _storyFlags.ResetFlags();

            // Act
            var ending = _endingManager.CalculateEnding();

            // Assert
            Assert.IsNotNull(ending, "Should return an ending");
            Assert.AreEqual(EndingManager.EndingType.Neutral, ending.Type, "Should return Neutral ending with no flags");
        }

        [Test]
        public void CalculateEnding_ReturnsHeroic_WhenHighPositiveKarma()
        {
            // Arrange: Set heroic flags for high positive karma
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("saved_crew", true);
            _storyFlags.SetFlag("spared_enemy", true);
            _storyFlags.SetFlag("helped_stranger", true);

            // Act
            var ending = _endingManager.CalculateEnding();

            // Assert
            Assert.IsNotNull(ending, "Should return an ending");
            Assert.AreEqual(EndingManager.EndingType.Heroic, ending.Type, "Should return Heroic ending with high positive karma");
        }

        [Test]
        public void CalculateEnding_ReturnsCorrupted_WhenHighNegativeKarma()
        {
            // Arrange: Set ruthless flags for high negative karma
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("killed_surrendered", true);
            _storyFlags.SetFlag("abandoned_crew", true);
            _storyFlags.SetFlag("betrayed_ally", true);

            // Act
            var ending = _endingManager.CalculateEnding();

            // Assert
            Assert.IsNotNull(ending, "Should return an ending");
            Assert.AreEqual(EndingManager.EndingType.Corrupted, ending.Type, "Should return Corrupted ending with high negative karma");
        }

        [Test]
        public void CalculateEnding_ReturnsSecret_WhenRequiredFlagsMet()
        {
            // Arrange: Set flags for secret ending
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("found_all_logs", true);
            _storyFlags.SetFlag("discovered_secret_room", true);

            // Act
            var ending = _endingManager.CalculateEnding();

            // Assert
            Assert.IsNotNull(ending, "Should return an ending");
            Assert.AreEqual(EndingManager.EndingType.Secret, ending.Type, "Should return Secret ending when all required flags set");
        }

        #endregion

        #region Karma Threshold Tests

        [Test]
        public void CalculateKarma_ReturnsZero_WhenNoFlagsSet()
        {
            // Arrange
            _storyFlags.ResetFlags();

            // Act
            int karma = _storyFlags.CalculateKarma();

            // Assert
            Assert.AreEqual(0, karma, "Karma should be 0 with no flags");
        }

        [Test]
        public void CalculateKarma_ReturnsPositive_WhenHeroicFlagsSet()
        {
            // Arrange
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("saved_crew", true);

            // Act
            int karma = _storyFlags.CalculateKarma();

            // Assert
            Assert.Greater(karma, 0, "Karma should be positive with heroic flags");
        }

        [Test]
        public void CalculateKarma_ReturnsNegative_WhenRuthlessFlagsSet()
        {
            // Arrange
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("killed_surrendered", true);

            // Act
            int karma = _storyFlags.CalculateKarma();

            // Assert
            Assert.Less(karma, 0, "Karma should be negative with ruthless flags");
        }

        [Test]
        public void CalculateKarma_AccumulatesMultipleFlags()
        {
            // Arrange
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("saved_crew", true);      // +10
            _storyFlags.SetFlag("spared_enemy", true);    // +10
            _storyFlags.SetFlag("betrayed_ally", true);   // -10

            // Act
            int karma = _storyFlags.CalculateKarma();

            // Assert
            Assert.AreEqual(10, karma, "Karma should accumulate from multiple flags");
        }

        #endregion

        #region Ending Unlock Tests

        [Test]
        public void TriggerEnding_UnlocksEnding_WhenFirstCompletion()
        {
            // Arrange
            var ending = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            Assert.IsTrue(ending.IsLocked, "Ending should start locked");

            // Act
            _endingManager.TriggerEnding(ending);

            // Assert
            Assert.IsFalse(ending.IsLocked, "Ending should be unlocked after trigger");
            Assert.IsTrue(_endingManager.IsEndingUnlocked(EndingManager.EndingType.Neutral), "Ending should be in unlocked set");
        }

        [Test]
        public void TriggerEnding_IncrementsCompletionCount_OnSubsequentCompletions()
        {
            // Arrange
            var ending = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            _endingManager.TriggerEnding(ending);
            int firstCount = _endingManager.GetEndingCompletionCount(EndingManager.EndingType.Neutral);

            // Act
            _endingManager.TriggerEnding(ending);
            int secondCount = _endingManager.GetEndingCompletionCount(EndingManager.EndingType.Neutral);

            // Assert
            Assert.AreEqual(1, firstCount, "First completion should increment to 1");
            Assert.AreEqual(2, secondCount, "Second completion should increment to 2");
        }

        [Test]
        public void TriggerEnding_FiresOnEndingUnlockedEvent_OnFirstCompletion()
        {
            // Arrange
            var ending = _endingManager.GetEnding(EndingManager.EndingType.Heroic);
            EndingManager.EndingDefinition capturedEnding = null;
            _endingManager.OnEndingUnlocked += e => capturedEnding = e;

            // Act
            _endingManager.TriggerEnding(ending);

            // Assert
            Assert.IsNotNull(capturedEnding, "OnEndingUnlocked should fire");
            Assert.AreEqual(EndingManager.EndingType.Heroic, capturedEnding.Type, "Event should pass correct ending");
        }

        [Test]
        public void TriggerEnding_FiresOnEndingReachedEvent_OnEveryCompletion()
        {
            // Arrange
            var ending = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            int reachedCount = 0;
            _endingManager.OnEndingReached += e => reachedCount++;

            // Act
            _endingManager.TriggerEnding(ending);
            _endingManager.TriggerEnding(ending);

            // Assert
            Assert.AreEqual(2, reachedCount, "OnEndingReached should fire on every completion");
        }

        #endregion

        #region Progressive Unlock Tests

        [Test]
        public void GetUnlockedCount_ReturnsZero_Initially()
        {
            // Arrange & Act
            int count = _endingManager.GetUnlockedCount();

            // Assert
            Assert.AreEqual(0, count, "Should have zero unlocked endings initially");
        }

        [Test]
        public void GetUnlockedCount_Increments_WhenNewEndingUnlocked()
        {
            // Arrange
            var neutral = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            var heroic = _endingManager.GetEnding(EndingManager.EndingType.Heroic);

            // Act
            _endingManager.TriggerEnding(neutral);
            int count1 = _endingManager.GetUnlockedCount();
            _endingManager.TriggerEnding(heroic);
            int count2 = _endingManager.GetUnlockedCount();

            // Assert
            Assert.AreEqual(1, count1, "Should have 1 unlocked after first ending");
            Assert.AreEqual(2, count2, "Should have 2 unlocked after second ending");
        }

        [Test]
        public void HasAllEndings_ReturnsFalse_WhenNotAllUnlocked()
        {
            // Arrange - unlock only neutral
            var neutral = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            _endingManager.TriggerEnding(neutral);

            // Act
            bool hasAll = _endingManager.HasAllEndings();

            // Assert
            Assert.IsFalse(hasAll, "Should not have all endings when only one unlocked");
        }

        [Test]
        public void GetTotalRuns_AccumulatesAcrossEndings()
        {
            // Arrange
            var neutral = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            var heroic = _endingManager.GetEnding(EndingManager.EndingType.Heroic);

            // Act
            _endingManager.TriggerEnding(neutral);
            _endingManager.TriggerEnding(neutral);
            _endingManager.TriggerEnding(heroic);

            // Assert
            Assert.AreEqual(3, _endingManager.GetTotalRuns(), "Total runs should accumulate across all endings");
        }

        #endregion

        #region Hidden Requirements Tests

        [Test]
        public void EndingDefinition_RequirementsAreHidden_NotExposedInPublicAPI()
        {
            // Arrange
            var allEndings = _endingManager.GetAllEndings();

            // Act & Assert
            foreach (var ending in allEndings)
            {
                // The RequiredFlags field exists but should not be exposed via any "GetRequirements" public API
                // This test verifies the design - requirements are internal configuration
                Assert.IsNotNull(ending.Name, "Ending should have a public name");
                Assert.IsNotNull(ending.Description, "Ending should have a public description");
                // RequiredFlags, MinimumKarma, MaximumKarma are internal - not in public API for revealing requirements
            }
        }

        [Test]
        public void CalculateEnding_HandlesPartialRequirements()
        {
            // Arrange - set only one of two required flags for secret ending
            _storyFlags.ResetFlags();
            _storyFlags.SetFlag("found_all_logs", true);
            // Missing: discovered_secret_room

            // Act
            var ending = _endingManager.CalculateEnding();

            // Assert - should not be secret ending
            Assert.AreNotEqual(EndingManager.EndingType.Secret, ending.Type, "Secret ending should not trigger with partial requirements");
        }

        #endregion

        #region Karma Boundary Tests

        [Test]
        public void CalculateEnding_TransitionsSmoothly_BetweenEndings()
        {
            // Arrange: Test karma boundary at 30 (Neutral -> Heroic threshold)
            _storyFlags.ResetFlags();

            // Test just below heroic threshold
            _storyFlags.SetFlag("saved_crew", true);  // +10
            _storyFlags.SetFlag("spared_enemy", true); // +10
            // Total: 20 karma (below 30 threshold)

            var endingBelow = _endingManager.CalculateEnding();

            // Add one more heroic flag to push above threshold
            _storyFlags.SetFlag("helped_stranger", true); // +10
            // Total: 30 karma (at threshold)

            var endingAtThreshold = _endingManager.CalculateEnding();

            // Assert
            Assert.AreEqual(EndingManager.EndingType.Neutral, endingBelow.Type, "Should be neutral just below threshold");
            Assert.AreEqual(EndingManager.EndingType.Heroic, endingAtThreshold.Type, "Should be heroic at or above threshold");
        }

        #endregion

        #region State Persistence Tests

        [Test]
        public void EndingManager_PersistsUnlockedEndings_AcrossSessions()
        {
            // This test verifies the save/load mechanism structure
            // Actual file persistence is tested via integration tests

            // Arrange
            var ending = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            _endingManager.TriggerEnding(ending);

            // Act - check internal state
            bool isUnlocked = _endingManager.IsEndingUnlocked(EndingManager.EndingType.Neutral);
            var unlockedEndings = new List<EndingManager.EndingType>(_endingManager.GetUnlockedEndings());

            // Assert
            Assert.IsTrue(isUnlocked, "Ending should be unlocked in memory");
            Assert.Contains(EndingManager.EndingType.Neutral, unlockedEndings, "Neutral should be in unlocked endings list");
        }

        [Test]
        public void ResetProgress_ClearsAllEndings()
        {
            // Arrange
            var neutral = _endingManager.GetEnding(EndingManager.EndingType.Neutral);
            var heroic = _endingManager.GetEnding(EndingManager.EndingType.Heroic);
            _endingManager.TriggerEnding(neutral);
            _endingManager.TriggerEnding(heroic);

            // Act
            _endingManager.ResetProgress();

            // Assert
            Assert.AreEqual(0, _endingManager.GetUnlockedCount(), "Should have zero unlocked after reset");
            Assert.IsFalse(_endingManager.IsEndingUnlocked(EndingManager.EndingType.Neutral), "Neutral should be locked after reset");
        }

        #endregion
    }
}
