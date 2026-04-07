using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Dialogue node for branch choice-based conversation system.
    /// Native implementation for v2.0 (no Yarn Spinner integration).
    /// Supports branching choices with story flag consequences.
    /// </summary>
    [CreateAssetMenu(fileName = "DialogueNode", menuName = "Story/Dialogue Node")]
    public class DialogueNode : ScriptableObject
    {
        /// <summary>
        /// Unique identifier for this dialogue node.
        /// Used for navigation between nodes.
        /// </summary>
        [Tooltip("Unique ID for this dialogue node")]
        public string Id;

        /// <summary>
        /// Name of the speaker (NPC name).
        /// Displayed in the dialogue UI header.
        /// </summary>
        [Tooltip("Name of the speaker")]
        public string SpeakerName;

        /// <summary>
        /// The main dialogue text content.
        /// Supports multi-line text via TextArea.
        /// </summary>
        [TextArea(3, 10)]
        [Tooltip("The dialogue text to display")]
        public string Text;

        /// <summary>
        /// Available choices for this dialogue node.
        /// Each option can branch to a different node.
        /// </summary>
        [Tooltip("Available dialogue choices")]
        public List<DialogueOption> Options = new List<DialogueOption>();

        /// <summary>
        /// Optional flag required to show this node.
        /// If set, node is skipped unless player has this flag.
        /// </summary>
        [Tooltip("Flag required to display this node")]
        public string FlagRequired;

        /// <summary>
        /// Flag to set when this node is displayed.
        /// Used for tracking conversation progress.
        /// </summary>
        [Tooltip("Flag to set when this node is shown")]
        public string FlagSet;

        /// <summary>
        /// Get a deep clone of this node for runtime use.
        /// Prevents modification of original asset data.
        /// </summary>
        public DialogueNode Clone()
        {
            var clone = ScriptableObject.CreateInstance<DialogueNode>();
            clone.Id = this.Id;
            clone.SpeakerName = this.SpeakerName;
            clone.Text = this.Text;
            clone.FlagRequired = this.FlagRequired;
            clone.FlagSet = this.FlagSet;
            
            // Clone options list
            clone.Options = new List<DialogueOption>();
            foreach (var option in Options)
            {
                clone.Options.Add(new DialogueOption
                {
                    OptionText = option.OptionText,
                    NextNodeId = option.NextNodeId,
                    FlagRequired = option.FlagRequired,
                    FlagSet = option.FlagSet,
                    ReputationChange = option.ReputationChange
                });
            }
            
            return clone;
        }

        #if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-generate ID if empty
            if (string.IsNullOrEmpty(Id))
            {
                Id = $"dialogue_{System.IO.Path.GetFileNameWithoutExtension(UnityEditor.AssetDatabase.GetAssetPath(this))}";
            }
        }
        #endif
    }
}
