using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.Dialogue
{
    /// <summary>
    /// Dialogue node for branch choice-based conversation system.
    /// </summary>
    [System.Serializable]
    public class DialogueNode
    {
        public string nodeId;
        public string speakerName;
        [TextArea(3, 10)]
        public string dialogueText;
        public List<DialogueChoice> choices = new List<DialogueChoice>();
    }

    /// <summary>
    /// Dialogue choice with consequence tracking.
    /// </summary>
    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public string nextNodeId;
        public string consequenceFlag;
        public int reputationChange;
    }
}