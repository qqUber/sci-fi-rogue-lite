using System;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Represents a single dialogue choice/option in a branching conversation.
    /// Compatible with native DialogueNode structure (v2.0 - no Yarn Spinner).
    /// </summary>
    [Serializable]
    public class DialogueOption
    {
        /// <summary>
        /// The text displayed for this option.
        /// </summary>
        public string OptionText;

        /// <summary>
        /// The ID of the next dialogue node to advance to.
        /// If null or empty, this option ends the dialogue.
        /// </summary>
        public string NextNodeId;

        /// <summary>
        /// Optional flag required to show this option.
        /// If set, the option is hidden unless the player has this flag.
        /// </summary>
        public string FlagRequired;

        /// <summary>
        /// Optional flag to set when this option is selected.
        /// Triggers story state changes.
        /// </summary>
        public string FlagSet;

        /// <summary>
        /// Optional reputation change when selecting this option.
        /// Positive = favorable, Negative = unfavorable.
        /// </summary>
        public int ReputationChange;
    }
}
