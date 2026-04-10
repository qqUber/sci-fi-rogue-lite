using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Dialogue manager for branch choice-based conversations.
    /// Singleton instance managing dialogue flow state.
    /// Integrates with StoryFlags for persistent narrative consequences.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        private static DialogueManager _instance;
        
        /// <summary>
        /// Singleton instance for global access.
        /// </summary>
        public static DialogueManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindAnyObjectByType<DialogueManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("DialogueManager");
                        _instance = go.AddComponent<DialogueManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        private DialogueNode currentNode;
        private Dictionary<string, DialogueNode> dialogueRegistry = new Dictionary<string, DialogueNode>();
        private List<DialogueNode> dialogueHistory = new List<DialogueNode>();
        private bool isDialogueActive = false;

        /// <summary>
        /// Fired when a dialogue conversation starts.
        /// </summary>
        public event System.Action<DialogueNode> OnDialogueStarted;
        
        /// <summary>
        /// Fired when the current dialogue node changes.
        /// </summary>
        public event System.Action<DialogueNode> OnDialogueNodeChanged;
        
        /// <summary>
        /// Fired when the dialogue conversation ends.
        /// </summary>
        public event System.Action OnDialogueEnded;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Register a dialogue node for lookup by ID.
        /// Required for branching to work correctly.
        /// </summary>
        public void RegisterDialogueNode(DialogueNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.Id)) return;
            
            if (!dialogueRegistry.ContainsKey(node.Id))
            {
                dialogueRegistry[node.Id] = node;
            }
        }

        /// <summary>
        /// Unregister a dialogue node.
        /// Used for cleanup when unloading dialogue assets.
        /// </summary>
        public void UnregisterDialogueNode(DialogueNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.Id)) return;
            dialogueRegistry.Remove(node.Id);
        }

        /// <summary>
        /// Clear all registered dialogue nodes.
        /// Used when loading a new scene or resetting state.
        /// </summary>
        public void ClearRegistry()
        {
            dialogueRegistry.Clear();
        }

        /// <summary>
        /// Start a dialogue conversation.
        /// Validates node, clears history, activates dialogue state.
        /// </summary>
        /// <param name="startNode">The root dialogue node to start from</param>
        public void StartDialogue(DialogueNode startNode)
        {
            if (startNode == null) 
            {
                Debug.LogWarning("DialogueManager: Cannot start dialogue with null node.");
                return;
            }
            
            if (isDialogueActive)
            {
                Debug.LogWarning("DialogueManager: Cannot start dialogue, already active.");
                return;
            }

            // Check flag requirement for node visibility
            if (!string.IsNullOrEmpty(startNode.FlagRequired) && 
                !StoryFlags.Instance.HasFlag(startNode.FlagRequired))
            {
                return; // Node not available - silent skip
            }

            currentNode = startNode;
            dialogueHistory.Clear();
            dialogueHistory.Add(currentNode);
            isDialogueActive = true;

            // Set node's flag if specified
            if (!string.IsNullOrEmpty(currentNode.FlagSet))
            {
                StoryFlags.Instance.SetFlag(currentNode.FlagSet, true);
            }

            OnDialogueStarted?.Invoke(currentNode);
        }

        /// <summary>
        /// Select a dialogue choice by index.
        /// Validates selection, applies flag changes, advances to next node.
        /// </summary>
        /// <param name="optionIndex">Index of the option in the current node's options list</param>
        public void SelectOption(int optionIndex)
        {
            if (!isDialogueActive || currentNode == null)
            {
                Debug.LogWarning("DialogueManager: Cannot select option, no active dialogue.");
                return;
            }
            
            if (optionIndex < 0 || optionIndex >= currentNode.Options.Count)
            {
                Debug.LogWarning($"DialogueManager: Invalid option index {optionIndex}");
                return;
            }

            var selectedOption = currentNode.Options[optionIndex];

            // Apply flag requirements check
            if (!string.IsNullOrEmpty(selectedOption.FlagRequired) && 
                !StoryFlags.Instance.HasFlag(selectedOption.FlagRequired))
            {
                Debug.LogWarning($"DialogueManager: Option requires flag '{selectedOption.FlagRequired}'");
                return;
            }

            // Apply consequences - set flag if specified
            if (!string.IsNullOrEmpty(selectedOption.FlagSet))
            {
                StoryFlags.Instance.SetFlag(selectedOption.FlagSet, true);
            }

            // Apply reputation change if specified
            // (Reputation system integration would go here)

            // Proceed to next node or end dialogue
            if (!string.IsNullOrEmpty(selectedOption.NextNodeId) && 
                dialogueRegistry.TryGetValue(selectedOption.NextNodeId, out var nextNode))
            {
                currentNode = nextNode;
                dialogueHistory.Add(currentNode);
                
                // Set node's flag if specified
                if (!string.IsNullOrEmpty(currentNode.FlagSet))
                {
                    StoryFlags.Instance.SetFlag(currentNode.FlagSet, true);
                }
                
                OnDialogueNodeChanged?.Invoke(currentNode);
            }
            else
            {
                EndDialogue();
            }
        }

        /// <summary>
        /// End the current dialogue conversation.
        /// Clears state and fires end event.
        /// </summary>
        public void EndDialogue()
        {
            if (!isDialogueActive) return;
            
            var previousNode = currentNode;
            currentNode = null;
            isDialogueActive = false;
            dialogueHistory.Clear();

            OnDialogueEnded?.Invoke();
        }

        /// <summary>
        /// Check if dialogue is currently active.
        /// </summary>
        public bool IsDialogueActive() => isDialogueActive;

        /// <summary>
        /// Get current active dialogue node.
        /// Returns null if no dialogue is active.
        /// </summary>
        public DialogueNode GetCurrentNode() => currentNode;

        /// <summary>
        /// Get dialogue history for current conversation.
        /// Used for "go back" functionality or history display.
        /// </summary>
        public IReadOnlyList<DialogueNode> GetDialogueHistory() => dialogueHistory.AsReadOnly();

        /// <summary>
        /// Go back to the previous dialogue node in history.
        /// Returns true if successful, false if at start or no history.
        /// </summary>
        public bool GoBack()
        {
            if (dialogueHistory.Count <= 1) return false;
            
            dialogueHistory.RemoveAt(dialogueHistory.Count - 1);
            currentNode = dialogueHistory[dialogueHistory.Count - 1];
            OnDialogueNodeChanged?.Invoke(currentNode);
            return true;
        }

        /// <summary>
        /// Get a registered dialogue node by ID.
        /// Returns null if not found.
        /// </summary>
        public DialogueNode GetNodeById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            dialogueRegistry.TryGetValue(id, out var node);
            return node;
        }
    }
}
