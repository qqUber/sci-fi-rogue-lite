using UnityEngine;
using SciFiRogueLite.Story.Dialogue;
using SciFiRogueLite.AI.BehaviourTree;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// NPC component for interactable non-player characters.
    /// </summary>
    public class NPCComponent : MonoBehaviour, IInteractable
    {
        [Header("NPC Configuration")]
        public string NPCId;
        public string NPCName;
        public DialogueNode RootDialogue;
        public int BaseReputation = 50;
        public float InteractionDistance = 3f;
        
        [Header("Animation States")]
        public string IdleAnimation = "Idle";
        public string TalkingAnimation = "Talking";
        
        private Animator _animator;
        private BehaviourTreeRunner _behaviourTree;
        private bool _isTalking = false;

        public event System.Action OnNPCInteracted;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _behaviourTree = GetComponent<BehaviourTreeRunner>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                // Show interaction prompt via UI system
                UIManager.Instance.ShowInteractionPrompt("Talk to " + NPCName);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                UIManager.Instance.HideInteractionPrompt();
            }
        }

        public bool CanInteract(Player player)
        {
            if (_isTalking) return false;
            if (player == null) return false;
            
            float distance = Vector3.Distance(transform.position, player.transform.position);
            return distance <= InteractionDistance;
        }

        public void OnInteract(Player player)
        {
            if (!CanInteract(player)) return;
            
            StartDialogue();
        }

        private void StartDialogue()
        {
            if (RootDialogue == null) return;
            
            _isTalking = true;
            
            if (_animator != null && !string.IsNullOrEmpty(TalkingAnimation))
            {
                _animator.Play(TalkingAnimation);
            }
            
            if (_behaviourTree != null)
            {
                _behaviourTree.Pause();
            }

            DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;
            DialogueManager.Instance.StartDialogue(RootDialogue);
            
            OnNPCInteracted?.Invoke();
        }

        private void OnDialogueEnded()
        {
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;
            
            _isTalking = false;
            
            if (_animator != null && !string.IsNullOrEmpty(IdleAnimation))
            {
                _animator.Play(IdleAnimation);
            }
            
            if (_behaviourTree != null)
            {
                _behaviourTree.Resume();
            }
        }

        /// <summary>
        /// Modify player reputation with this NPC.
        /// </summary>
        public void ModifyReputation(int amount)
        {
            BaseReputation = Mathf.Clamp(BaseReputation + amount, 0, 100);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, InteractionDistance);
        }
    }
}