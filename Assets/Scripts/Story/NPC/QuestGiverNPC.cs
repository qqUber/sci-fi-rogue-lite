using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// Quest giver NPC implementation.
    /// </summary>
    public class QuestGiverNPC : NPCComponent
    {
        [Header("Quest Configuration")]
        public List<Quest> AvailableQuests;
        
        private HashSet<string> _completedQuests = new HashSet<string>();

        /// <summary>
        /// Get quests available for this NPC.
        /// </summary>
        public List<Quest> GetAvailableQuests()
        {
            var available = new List<Quest>();
            
            foreach (var quest in AvailableQuests)
            {
                if (_completedQuests.Contains(quest.QuestId)) continue;
                if (quest.State != QuestState.NotStarted) continue;
                
                // Check quest prerequisites
                bool prerequisitesMet = true;
                // TODO: Implement prerequisite checking
                
                if (prerequisitesMet)
                {
                    available.Add(quest);
                }
            }
            
            return available;
        }

        /// <summary>
        /// Accept a quest from this NPC.
        /// </summary>
        public void AcceptQuest(Quest quest)
        {
            if (!AvailableQuests.Contains(quest)) return;
            if (quest.State != QuestState.NotStarted) return;
            
            quest.StartQuest();
        }

        /// <summary>
        /// Mark quest as completed for this NPC.
        /// </summary>
        public void CompleteQuest(Quest quest)
        {
            if (!AvailableQuests.Contains(quest)) return;
            if (quest.State != QuestState.Completed) return;
            
            _completedQuests.Add(quest.QuestId);
        }
    }
}
