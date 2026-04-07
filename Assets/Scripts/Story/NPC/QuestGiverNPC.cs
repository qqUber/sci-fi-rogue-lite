using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Player;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// Quest giver NPC implementation.
    /// Provides quests with objectives that persist for the duration of a run.
    /// Supports kill quests, collection quests, and location visit objectives.
    /// </summary>
    public class QuestGiverNPC : NPCComponent
    {
        [Header("Quest Configuration")]
        [Tooltip("Quests available from this NPC")]
        public List<Quest> AvailableQuests = new List<Quest>();

        [Header("Quest Markers")]
        [Tooltip("Prefab for quest marker attached to world objects")]
        public GameObject QuestMarkerPrefab;

        [Tooltip("Quest marker height offset")]
        public float MarkerHeightOffset = 2f;

        // Track completed quests for this NPC (per-run, not persistent)
        private HashSet<string> _completedQuestIds = new HashSet<string>();

        // Track currently active quest from this NPC
        private Quest _activeQuest;

        // Active quest markers in the world
        private List<GameObject> _questMarkers = new List<GameObject>();

        /// <summary>
        /// Fired when a quest is accepted from this NPC.
        /// </summary>
        public event System.Action<Quest> OnQuestAccepted;

        /// <summary>
        /// Fired when a quest is turned in for rewards.
        /// </summary>
        public event System.Action<Quest> OnQuestTurnedIn;

        #region Quest Availability

        /// <summary>
        /// Get quests available for this NPC.
        /// Excludes completed quests and quests already in progress.
        /// </summary>
        public List<Quest> GetAvailableQuests()
        {
            var available = new List<Quest>();

            foreach (var quest in AvailableQuests)
            {
                // Skip if already completed with this NPC
                if (_completedQuestIds.Contains(quest.QuestId)) continue;

                // Skip if already in progress
                if (quest.State != QuestState.NotStarted) continue;

                // TODO: Implement prerequisite checking when quest prerequisites are added
                // if (!CheckPrerequisites(quest)) continue;

                available.Add(quest);
            }

            return available;
        }

        /// <summary>
        /// Check if a specific quest is available.
        /// </summary>
        public bool IsQuestAvailable(Quest quest)
        {
            if (quest == null) return false;
            if (!AvailableQuests.Contains(quest)) return false;
            if (_completedQuestIds.Contains(quest.QuestId)) return false;
            return quest.State == QuestState.NotStarted;
        }

        /// <summary>
        /// Check if this NPC has an active quest.
        /// </summary>
        public bool HasActiveQuest()
        {
            return _activeQuest != null && _activeQuest.State == QuestState.InProgress;
        }

        /// <summary>
        /// Get the currently active quest from this NPC.
        /// </summary>
        public Quest GetActiveQuest()
        {
            return _activeQuest;
        }

        #endregion

        #region Quest Acceptance

        /// <summary>
        /// Accept a quest from this NPC.
        /// Starts the quest and creates quest markers for objectives.
        /// </summary>
        public void AcceptQuest(Quest quest)
        {
            if (!IsQuestAvailable(quest))
            {
                Debug.LogWarning($"[QuestGiverNPC] Cannot accept quest: {quest?.Title ?? "null"}");
                return;
            }

            // Set as active quest
            _activeQuest = quest;
            quest.StartQuest();

            // Subscribe to quest completion
            quest.OnQuestCompleted += HandleQuestCompletion;

            // Create quest markers for objectives
            CreateQuestMarkers(quest);

            // Fire event
            OnQuestAccepted?.Invoke(quest);
            Debug.Log($"[QuestGiverNPC] Quest accepted: {quest.Title}");
        }

        /// <summary>
        /// Accept quest by index (for UI integration).
        /// </summary>
        public void AcceptQuestByIndex(int index)
        {
            var available = GetAvailableQuests();
            if (index >= 0 && index < available.Count)
            {
                AcceptQuest(available[index]);
            }
        }

        #endregion

        #region Quest Completion

        private void HandleQuestCompletion(Quest quest)
        {
            // Quest is completed but player needs to return to turn it in
            Debug.Log($"[QuestGiverNPC] Quest completed: {quest.Title} - Return to turn in");
        }

        /// <summary>
        /// Turn in a completed quest for rewards.
        /// </summary>
        public bool TurnInQuest(Quest quest)
        {
            if (quest == null) return false;
            if (quest.State != QuestState.Completed) return false;
            if (quest != _activeQuest) return false;

            // Mark as completed for this NPC
            _completedQuestIds.Add(quest.QuestId);

            // Clean up
            quest.OnQuestCompleted -= HandleQuestCompletion;
            ClearQuestMarkers();
            _activeQuest = null;

            // Fire event
            OnQuestTurnedIn?.Invoke(quest);
            Debug.Log($"[QuestGiverNPC] Quest turned in: {quest.Title}");

            return true;
        }

        /// <summary>
        /// Check if active quest can be turned in.
        /// </summary>
        public bool CanTurnInQuest()
        {
            return _activeQuest != null && _activeQuest.State == QuestState.Completed;
        }

        #endregion

        #region Quest Markers

        /// <summary>
        /// Create quest markers for quest objectives.
        /// Markers are attached to world objects to guide the player.
        /// </summary>
        private void CreateQuestMarkers(Quest quest)
        {
            if (QuestMarkerPrefab == null) return;

            foreach (var objective in quest.Objectives)
            {
                // Quest markers are created at objective locations
                // For location objectives, we'd create at the target location
                // For kill/collect objectives, markers appear dynamically
                if (objective.Type == QuestObjectiveType.VisitLocation)
                {
                    // Location markers would be created by the location trigger
                    // This is a placeholder for integration with location system
                    Debug.Log($"[QuestGiverNPC] Location marker needed for: {objective.TargetId}");
                }
            }
        }

        /// <summary>
        /// Clear all quest markers.
        /// </summary>
        private void ClearQuestMarkers()
        {
            foreach (var marker in _questMarkers)
            {
                if (marker != null)
                {
                    Destroy(marker);
                }
            }
            _questMarkers.Clear();
        }

        /// <summary>
        /// Show a quest marker at a specific position.
        /// Called by location triggers or other systems.
        /// </summary>
        public void ShowQuestMarker(Vector3 position, string objectiveId)
        {
            if (QuestMarkerPrefab == null) return;

            Vector3 markerPos = position + Vector3.up * MarkerHeightOffset;
            GameObject marker = Instantiate(QuestMarkerPrefab, markerPos, Quaternion.identity);
            marker.name = $"QuestMarker_{objectiveId}";
            _questMarkers.Add(marker);
        }

        #endregion

        #region Objective Progress

        /// <summary>
        /// Get progress string for active quest.
        /// </summary>
        public string GetQuestProgressString()
        {
            if (_activeQuest == null) return "No active quest";

            int completed = 0;
            foreach (var obj in _activeQuest.Objectives)
            {
                if (obj.IsComplete) completed++;
            }

            return $"{_activeQuest.Title}: {completed}/{_activeQuest.Objectives.Count} objectives";
        }

        /// <summary>
        /// Get human-readable description of quest rewards.
        /// Used for dialogue integration to display what player will receive.
        /// </summary>
        public string GetRewardDescription(Quest quest)
        {
            if (quest == null || quest.Rewards == null || quest.Rewards.Count == 0)
            {
                return "No rewards";
            }

            var descriptions = new List<string>();

            foreach (var reward in quest.Rewards)
            {
                if (reward is AllySpawnReward allyReward)
                {
                    // Ally reward - use built-in description method
                    descriptions.Add(allyReward.GetRewardDescription());
                }
                else if (reward is CurrencyReward currency)
                {
                    descriptions.Add($"{currency.Amount} credits");
                }
                else if (reward is ItemReward item)
                {
                    string quantity = item.Quantity > 1 ? $" x{item.Quantity}" : "";
                    descriptions.Add($"{item.Item?.ItemName ?? "Item"}{quantity}");
                }
                else
                {
                    // Generic reward type
                    descriptions.Add(reward.GetType().Name.Replace("Reward", ""));
                }
            }

            return string.Join(", ", descriptions);
        }

        /// <summary>
        /// Get full quest info including rewards for dialogue display.
        /// </summary>
        public string GetQuestInfoString(Quest quest)
        {
            if (quest == null) return "No quest selected";

            string rewardText = GetRewardDescription(quest);
            string objectiveText = GetQuestProgressString();

            return $"{quest.Title}\n{quest.Description}\n\nRewards: {rewardText}\n\n{objectiveText}";
        }

        #endregion

        #region Cleanup

        private void OnDestroy()
        {
            if (_activeQuest != null)
            {
                _activeQuest.OnQuestCompleted -= HandleQuestCompletion;
            }
            ClearQuestMarkers();
        }

        #endregion
    }
}
