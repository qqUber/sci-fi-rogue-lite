using UnityEngine;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// NPC component for interactable non-player characters.
    /// </summary>
    public class NPCComponent : MonoBehaviour
    {
        public string npcId;
        public string npcName;
        public Dialogue.DialogueNode dialogueTreeRoot;
        public int baseReputation = 50;

        public event System.Action OnNPCInteracted;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // Show interaction prompt
            }
        }

        /// <summary>
        /// Start interaction with this NPC.
        /// </summary>
        public void Interact()
        {
            OnNPCInteracted?.Invoke();
            Dialogue.DialogueManager.Instance.StartDialogue(dialogueTreeRoot);
        }

        /// <summary>
        /// Modify player reputation with this NPC.
        /// </summary>
        public void ModifyReputation(int amount)
        {
            baseReputation = Mathf.Clamp(baseReputation + amount, 0, 100);
        }
    }
}