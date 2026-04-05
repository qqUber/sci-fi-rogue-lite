using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Dialogue manager for branch choice-based conversations.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        private DialogueNode currentNode;
        private Dictionary<string, DialogueNode> dialogueRegistry = new Dictionary<string, DialogueNode>();
        private List<DialogueNode> dialogueHistory = new List<DialogueNode>();

        public event System.Action<DialogueNode> OnDialogueStarted;
        public event System.Action<DialogueNode> OnDialogueNodeChanged;
        public event System.Action OnDialogueEnded;

        private bool isDialogueActive = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Register a dialogue node for lookup by ID.
        /// </summary>
        public void RegisterDialogueNode(DialogueNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.Id)) return;
            dialogueRegistry[node.Id] = node;
        }

        /// <summary>
        /// Start a dialogue conversation.
        /// </summary>
        public void StartDialogue(DialogueNode startNode)
        {
            if (startNode == null || isDialogueActive) return;
            
            currentNode = startNode;
            dialogueHistory.Clear();
            dialogueHistory.Add(currentNode);
            isDialogueActive = true;
            
            OnDialogueStarted?.Invoke(currentNode);
        }

        /// <summary>
        /// Select a dialogue choice.
        /// </summary>
        public void SelectOption(int optionIndex)
        {
            if (!isDialogueActive || currentNode == null) return;
            if (optionIndex < 0 || optionIndex >= currentNode.Options.Count) return;

            var selectedOption = currentNode.Options[optionIndex];
            
            // Apply flag requirements check first
            if (!string.IsNullOrEmpty(selectedOption.FlagRequired) && !StoryFlags.Instance.HasFlag(selectedOption.FlagRequired))
            {
                return; // Option not available
            }

            // Apply consequences
            if (!string.IsNullOrEmpty(selectedOption.FlagSet))
            {
                StoryFlags.Instance.SetFlag(selectedOption.FlagSet, true);
            }

            // Proceed to next node
            if (!string.IsNullOrEmpty(selectedOption.NextNodeId) && dialogueRegistry.TryGetValue(selectedOption.NextNodeId, out var nextNode))
            {
                currentNode = nextNode;
                dialogueHistory.Add(currentNode);
                OnDialogueNodeChanged?.Invoke(currentNode);
            }
            else
            {
                EndDialogue();
            }
        }

        /// <summary>
        /// End the current dialogue conversation.
        /// </summary>
        public void EndDialogue()
        {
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
        /// </summary>
        public DialogueNode GetCurrentNode() => currentNode;
        
        /// <summary>
        /// Get dialogue history for current conversation.
        /// </summary>
        public IReadOnlyList<DialogueNode> GetDialogueHistory() => dialogueHistory.AsReadOnly();
    }
}