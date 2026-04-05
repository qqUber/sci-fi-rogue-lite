using UnityEngine;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Dialogue manager for branch choice-based conversations.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        private DialogueNode currentNode;

        public event System.Action<DialogueNode> OnDialogueStarted;
        public event System.Action OnDialogueEnded;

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
        /// Start a dialogue conversation.
        /// </summary>
        public void StartDialogue(DialogueNode startNode)
        {
            currentNode = startNode;
            OnDialogueStarted?.Invoke(currentNode);
        }

        /// <summary>
        /// Select a dialogue choice.
        /// </summary>
        public void SelectChoice(DialogueChoice choice)
        {
            // Apply consequences
            if (!string.IsNullOrEmpty(choice.consequenceFlag))
            {
                StoryFlags.Instance.UnlockFlag(choice.consequenceFlag);
            }

            // Proceed to next node
            if (!string.IsNullOrEmpty(choice.nextNodeId))
            {
                // In full implementation: load next node from database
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
            OnDialogueEnded?.Invoke();
        }
    }
}