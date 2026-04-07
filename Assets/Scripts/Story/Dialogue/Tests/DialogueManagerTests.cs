using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Story.Dialogue;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Dialogue.Tests
{
    [TestFixture]
    public class DialogueManagerTests
    {
        private GameObject _testObject;
        private DialogueManager _dialogueManager;
        private DialogueNode _testNode;
        private DialogueNode _nextNode;

        [SetUp]
        public void SetUp()
        {
            // Create test object with DialogueManager
            _testObject = new GameObject("TestDialogueManager");
            _dialogueManager = _testObject.AddComponent<DialogueManager>();

            // Create test dialogue nodes
            _testNode = CreateTestNode("test_001", "Test NPC", "Hello, traveler!");
            _nextNode = CreateTestNode("test_002", "Test NPC", "Safe travels!");
        }

        [TearDown]
        public void TearDown()
        {
            if (_testObject != null)
            {
                Object.DestroyImmediate(_testObject);
            }
        }

        private DialogueNode CreateTestNode(string id, string speaker, string text)
        {
            var node = ScriptableObject.CreateInstance<DialogueNode>();
            node.Id = id;
            node.SpeakerName = speaker;
            node.Text = text;
            node.Options = new List<DialogueOption>();
            return node;
        }

        #region StartDialogue Tests

        [Test]
        public void StartDialogue_WithValidNode_SetsCurrentNode()
        {
            // Arrange
            bool eventFired = false;
            DialogueNode receivedNode = null;
            _dialogueManager.OnDialogueStarted += (node) => 
            { 
                eventFired = true; 
                receivedNode = node; 
            };

            // Act
            _dialogueManager.StartDialogue(_testNode);

            // Assert
            Assert.IsTrue(_dialogueManager.IsDialogueActive(), "Dialogue should be active");
            Assert.AreEqual(_testNode, _dialogueManager.GetCurrentNode(), "Current node should be the started node");
            Assert.IsTrue(eventFired, "OnDialogueStarted event should fire");
            Assert.AreEqual(_testNode, receivedNode, "Event should receive the correct node");
        }

        [Test]
        public void StartDialogue_WithNullNode_DoesNotActivate()
        {
            // Act
            _dialogueManager.StartDialogue(null);

            // Assert
            Assert.IsFalse(_dialogueManager.IsDialogueActive(), "Dialogue should not be active with null node");
            Assert.IsNull(_dialogueManager.GetCurrentNode(), "Current node should be null");
        }

        [Test]
        public void StartDialogue_WhenAlreadyActive_DoesNotChangeNode()
        {
            // Arrange
            _dialogueManager.StartDialogue(_testNode);
            var originalNode = _dialogueManager.GetCurrentNode();

            // Act
            _dialogueManager.StartDialogue(_nextNode);

            // Assert
            Assert.AreEqual(originalNode, _dialogueManager.GetCurrentNode(), "Node should not change when already active");
        }

        #endregion

        #region SelectOption Tests

        [Test]
        public void SelectOption_WithValidIndex_AdvancesToNextNode()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Goodbye", NextNodeId = "test_002" });
            _dialogueManager.RegisterDialogueNode(_testNode);
            _dialogueManager.RegisterDialogueNode(_nextNode);
            _dialogueManager.StartDialogue(_testNode);

            bool nodeChangedFired = false;
            _dialogueManager.OnDialogueNodeChanged += (node) => { nodeChangedFired = true; };

            // Act
            _dialogueManager.SelectOption(0);

            // Assert
            Assert.IsTrue(nodeChangedFired, "OnDialogueNodeChanged event should fire");
            Assert.AreEqual(_nextNode, _dialogueManager.GetCurrentNode(), "Should advance to next node");
        }

        [Test]
        public void SelectOption_WithNoNextNodeId_EndsDialogue()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Leave" });
            _dialogueManager.StartDialogue(_testNode);

            bool endedFired = false;
            _dialogueManager.OnDialogueEnded += () => { endedFired = true; };

            // Act
            _dialogueManager.SelectOption(0);

            // Assert
            Assert.IsTrue(endedFired, "OnDialogueEnded should fire when option has no next node");
            Assert.IsFalse(_dialogueManager.IsDialogueActive(), "Dialogue should end");
        }

        [Test]
        public void SelectOption_WhenNotActive_DoesNothing()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Test" });

            // Act - should not throw
            _dialogueManager.SelectOption(0);

            // Assert
            Assert.IsFalse(_dialogueManager.IsDialogueActive());
        }

        [Test]
        public void SelectOption_WithInvalidIndex_DoesNothing()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Test" });
            _dialogueManager.StartDialogue(_testNode);

            // Act - should not throw
            _dialogueManager.SelectOption(999);

            // Assert
            Assert.IsTrue(_dialogueManager.IsDialogueActive(), "Dialogue should still be active");
        }

        #endregion

        #region StoryFlags Integration Tests

        [Test]
        public void SelectOption_WithFlagSet_UpdatesStoryFlags()
        {
            // Arrange
            var storyFlagsObject = new GameObject("StoryFlags");
            var storyFlags = storyFlagsObject.AddComponent<StoryFlags>();
            
            _testNode.Options.Add(new DialogueOption 
            { 
                OptionText = "Accept quest", 
                FlagSet = "quest_accepted_001" 
            });
            _dialogueManager.StartDialogue(_testNode);

            // Act
            _dialogueManager.SelectOption(0);

            // Assert
            Assert.IsTrue(storyFlags.HasFlag("quest_accepted_001"), "Flag should be set");

            // Cleanup
            Object.DestroyImmediate(storyFlagsObject);
        }

        #endregion

        #region EndDialogue Tests

        [Test]
        public void EndDialogue_ClearsStateAndFiresEvent()
        {
            // Arrange
            _dialogueManager.StartDialogue(_testNode);
            bool endedFired = false;
            _dialogueManager.OnDialogueEnded += () => { endedFired = true; };

            // Act
            _dialogueManager.EndDialogue();

            // Assert
            Assert.IsFalse(_dialogueManager.IsDialogueActive(), "Dialogue should not be active");
            Assert.IsNull(_dialogueManager.GetCurrentNode(), "Current node should be null");
            Assert.IsTrue(endedFired, "OnDialogueEnded event should fire");
        }

        #endregion

        #region Dialogue History Tests

        [Test]
        public void GetDialogueHistory_TracksConversationFlow()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Continue", NextNodeId = "test_002" });
            _dialogueManager.RegisterDialogueNode(_testNode);
            _dialogueManager.RegisterDialogueNode(_nextNode);
            _dialogueManager.StartDialogue(_testNode);

            // Act
            _dialogueManager.SelectOption(0);

            // Assert
            var history = _dialogueManager.GetDialogueHistory();
            Assert.AreEqual(2, history.Count, "History should contain 2 nodes");
            Assert.AreEqual(_testNode, history[0], "First entry should be starting node");
            Assert.AreEqual(_nextNode, history[1], "Second entry should be next node");
        }

        [Test]
        public void StartDialogue_ClearsPreviousHistory()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "End", NextNodeId = "" });
            _dialogueManager.StartDialogue(_testNode);
            _dialogueManager.SelectOption(0); // Ends dialogue

            // Act - start new dialogue
            _dialogueManager.StartDialogue(_testNode);

            // Assert
            var history = _dialogueManager.GetDialogueHistory();
            Assert.AreEqual(1, history.Count, "History should be cleared and contain only current node");
        }

        #endregion

        #region RegisterDialogueNode Tests

        [Test]
        public void RegisterDialogueNode_StoresNodeForLookup()
        {
            // Arrange
            _testNode.Options.Add(new DialogueOption { OptionText = "Go", NextNodeId = "test_002" });

            // Act
            _dialogueManager.RegisterDialogueNode(_testNode);
            _dialogueManager.RegisterDialogueNode(_nextNode);
            _dialogueManager.StartDialogue(_testNode);
            _dialogueManager.SelectOption(0);

            // Assert - should successfully navigate to registered node
            Assert.AreEqual(_nextNode, _dialogueManager.GetCurrentNode());
        }

        [Test]
        public void RegisterDialogueNode_WithNullNode_DoesNotThrow()
        {
            // Act - should not throw
            _dialogueManager.RegisterDialogueNode(null);
        }

        #endregion
    }
}
