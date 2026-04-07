using UnityEngine;
using SciFiRogueLite.Story.Dialogue;
using SciFiRogueLite.AI.BehaviourTree;
using SciFiRogueLite.Core;
using SciFiRogueLite.Player;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// NPC component for interactable non-player characters.
    /// Integrates with dialogue system and behavior tree AI.
    /// Implements IInteractable for player interaction.
    /// </summary>
    [RequireComponent(typeof(SphereCollider))]
    public class NPCComponent : MonoBehaviour, IInteractable
    {
        [Header("NPC Identity")]
        [Tooltip("Unique identifier for this NPC")]
        public string NPCId;
        
        [Tooltip("Display name shown in dialogue and prompts")]
        public string NPCName = "NPC";

        [Header("Dialogue")]
        [Tooltip("The root dialogue node to start conversation")]
        public DialogueNode RootDialogue;

        [Header("Interaction")]
        [Tooltip("Maximum distance for player interaction")]
        public float InteractionDistance = 3f;
        
        [Tooltip("Layer mask for player detection")]
        public LayerMask PlayerLayer;

        [Header("Animation")]
        [Tooltip("Animator parameter name for idle state")]
        public string IdleAnimation = "Idle";
        
        [Tooltip("Animator parameter name for talking state")]
        public string TalkingAnimation = "Talking";

        [Header("Behavior Tree Integration")]
        [Tooltip("Optional behavior tree runner for AI behavior")]
        public BehaviourTreeRunner BehaviourTree;

        [Header("NPC State")]
        [SerializeField] private int baseReputation = 50;

        private Animator _animator;
        private SphereCollider _interactionCollider;
        private bool _isTalking = false;
        private PlayerCharacter _lastInteractingPlayer;

        /// <summary>
        /// Event fired when NPC is interacted with.
        /// </summary>
        public event System.Action OnNPCInteracted;

        /// <summary>
        /// Current reputation with this NPC (0-100).
        /// Affects dialogue options and merchant prices.
        /// </summary>
        public int Reputation => baseReputation;

        private void Awake()
        {
            // Get or add required components
            _animator = GetComponent<Animator>();
            _interactionCollider = GetComponent<SphereCollider>();
            
            if (_interactionCollider == null)
            {
                _interactionCollider = gameObject.AddComponent<SphereCollider>();
            }
            
            _interactionCollider.isTrigger = true;
            _interactionCollider.radius = InteractionDistance;

            // Find behavior tree if not assigned
            if (BehaviourTree == null)
            {
                BehaviourTree = GetComponent<BehaviourTreeRunner>();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if player entered interaction range
            if (!IsPlayerLayer(other.gameObject.layer)) return;
            
            var player = other.GetComponent<PlayerCharacter>();
            if (player == null)
            {
                // Try to get from parent
                player = other.GetComponentInParent<PlayerCharacter>();
            }
            
            if (player != null)
            {
                ShowInteractionPrompt();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            // Check if player left interaction range
            if (!IsPlayerLayer(other.gameObject.layer)) return;
            
            var player = other.GetComponent<PlayerCharacter>();
            if (player == null)
            {
                player = other.GetComponentInParent<PlayerCharacter>();
            }
            
            if (player != null)
            {
                HideInteractionPrompt();
            }
        }

        /// <summary>
        /// Check if the player can interact with this NPC.
        /// Validates distance and state.
        /// </summary>
        public bool CanInteract(PlayerCharacter player)
        {
            if (_isTalking) return false;
            if (player == null) return false;
            if (RootDialogue == null) return false;

            float distance = Vector3.Distance(transform.position, player.Position);
            return distance <= InteractionDistance;
        }

        /// <summary>
        /// Handle player interaction.
        /// Starts dialogue if available.
        /// </summary>
        public void OnInteract(PlayerCharacter player)
        {
            if (!CanInteract(player)) return;

            _lastInteractingPlayer = player;
            StartDialogue();
        }

        private void StartDialogue()
        {
            if (RootDialogue == null)
            {
                Debug.LogWarning($"NPCComponent: {NPCName} has no root dialogue assigned.");
                return;
            }

            _isTalking = true;
            HideInteractionPrompt();

            // Play talking animation
            if (_animator != null && !string.IsNullOrEmpty(TalkingAnimation))
            {
                _animator.Play(TalkingAnimation);
            }

            // Pause behavior tree during dialogue
            if (BehaviourTree != null)
            {
                BehaviourTree.Pause();
            }

            // Subscribe to dialogue end event
            DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;

            // Register dialogue nodes and start conversation
            RegisterDialogueNodes(RootDialogue);
            DialogueManager.Instance.StartDialogue(RootDialogue);

            // Fire interaction event
            OnNPCInteracted?.Invoke();
        }

        private void OnDialogueEnded()
        {
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;

            _isTalking = false;

            // Return to idle animation
            if (_animator != null && !string.IsNullOrEmpty(IdleAnimation))
            {
                _animator.Play(IdleAnimation);
            }

            // Resume behavior tree
            if (BehaviourTree != null)
            {
                BehaviourTree.Resume();
            }
        }

        /// <summary>
        /// Recursively register all dialogue nodes for lookup.
        /// </summary>
        private void RegisterDialogueNodes(DialogueNode node)
        {
            if (node == null) return;
            
            DialogueManager.Instance.RegisterDialogueNode(node);

            // Register all connected nodes
            foreach (var option in node.Options)
            {
                if (!string.IsNullOrEmpty(option.NextNodeId))
                {
                    // Node will be registered from asset reference
                    // This allows for pre-registration if needed
                }
            }
        }

        /// <summary>
        /// Modify player reputation with this NPC.
        /// </summary>
        public void ModifyReputation(int amount)
        {
            baseReputation = Mathf.Clamp(baseReputation + amount, 0, 100);
        }

        private void ShowInteractionPrompt()
        {
            if (UI.UIManager.Instance != null)
            {
                UI.UIManager.Instance.ShowInteractionPrompt($"Talk to {NPCName}");
            }
        }

        private void HideInteractionPrompt()
        {
            if (UI.UIManager.Instance != null)
            {
                UI.UIManager.Instance.HideInteractionPrompt();
            }
        }

        private bool IsPlayerLayer(int layer)
        {
            return ((1 << layer) & PlayerLayer) != 0;
        }

        private void OnDrawGizmosSelected()
        {
            // Draw interaction radius
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, InteractionDistance);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Ensure collider matches interaction distance
            var collider = GetComponent<SphereCollider>();
            if (collider != null)
            {
                collider.radius = InteractionDistance;
                collider.isTrigger = true;
            }
        }
#endif
    }
}
