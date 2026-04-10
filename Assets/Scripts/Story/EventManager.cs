using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.AI;
using SciFiRogueLite.Crafting;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Central story event management system.
    /// Handles story events, quest tracking, and objective progress.
    /// Integrates with NarrativeGraph for cross-level story progression.
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance { get; private set; }

        [Header("Dependencies")]
        public StoryFlags storyFlags;
        public NPCManager npcManager;
        public CraftingManager craftingManager;

        public List<StoryEvent> activeEvents = new List<StoryEvent>();
        public List<StoryEvent> completedEvents = new List<StoryEvent>();

        // Quest tracking for current run
        private List<Quest> activeQuests = new List<Quest>();

        // Story event registry for narrative triggers
        private Dictionary<string, StoryEvent> _eventRegistry = new Dictionary<string, StoryEvent>();

        /// <summary>
        /// Fired when an enemy is killed. Used for kill quest objectives.
        /// </summary>
        public event System.Action<string> OnEnemyKilled;

        /// <summary>
        /// Fired when an item is collected. Used for collection quest objectives.
        /// </summary>
        public event System.Action<string> OnItemCollected;

        /// <summary>
        /// Fired when a location is visited. Used for location quest objectives.
        /// </summary>
        public event System.Action<string> OnLocationVisited;

        /// <summary>
        /// Fired when a quest objective is updated.
        /// </summary>
        public event System.Action<Quest, QuestObjective> OnQuestObjectiveUpdated;

        /// <summary>
        /// Fired when a quest is completed.
        /// </summary>
        public event System.Action<Quest> OnQuestCompleted;

        /// <summary>
        /// Fired when a story event is triggered by name.
        /// </summary>
        public event System.Action<string> OnStoryEventTriggered;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Register a new event with the manager.
        /// </summary>
        public void RegisterEvent(StoryEvent storyEvent)
        {
            if (!activeEvents.Contains(storyEvent))
            {
                activeEvents.Add(storyEvent);
                storyEvent.OnEventTriggered += HandleEventTriggered;
            }
        }

        /// <summary>
        /// Unregister an event from the manager.
        /// </summary>
        public void UnregisterEvent(StoryEvent storyEvent)
        {
            if (activeEvents.Remove(storyEvent))
            {
                storyEvent.OnEventTriggered -= HandleEventTriggered;
            }
        }

        private void HandleEventTriggered(StoryEvent storyEvent)
        {
            if (storyEvent.isOneShot)
            {
                completedEvents.Add(storyEvent);
                UnregisterEvent(storyEvent);
            }
        }

        #region Quest Tracking

        /// <summary>
        /// Register a quest for tracking. Called when quest starts.
        /// </summary>
        public void RegisterQuest(Quest quest)
        {
            if (!activeQuests.Contains(quest))
            {
                activeQuests.Add(quest);
                Debug.Log($"[EventManager] Quest registered: {quest.Title}");

                // Subscribe to quest completion
                quest.OnQuestCompleted += HandleQuestCompleted;
            }
        }

        /// <summary>
        /// Unregister a quest. Called when quest completes.
        /// </summary>
        public void UnregisterQuest(Quest quest)
        {
            if (activeQuests.Remove(quest))
            {
                quest.OnQuestCompleted -= HandleQuestCompleted;
                Debug.Log($"[EventManager] Quest unregistered: {quest.Title}");
            }
        }

        private void HandleQuestCompleted(Quest quest)
        {
            OnQuestCompleted?.Invoke(quest);
            UnregisterQuest(quest);
        }

        /// <summary>
        /// Get all currently active quests.
        /// </summary>
        public IReadOnlyList<Quest> GetActiveQuests()
        {
            return activeQuests.AsReadOnly();
        }

        /// <summary>
        /// Notify that an enemy was killed.
        /// Updates any active kill quest objectives.
        /// </summary>
        public void NotifyEnemyKilled(string enemyId)
        {
            OnEnemyKilled?.Invoke(enemyId);
            UpdateQuestObjectives(QuestObjectiveType.Kill, enemyId);
        }

        /// <summary>
        /// Notify that an item was collected.
        /// Updates any active collection quest objectives.
        /// </summary>
        public void NotifyItemCollected(string itemId)
        {
            OnItemCollected?.Invoke(itemId);
            UpdateQuestObjectives(QuestObjectiveType.Collect, itemId);
        }

        /// <summary>
        /// Notify that a location was visited.
        /// Updates any active location quest objectives.
        /// </summary>
        public void NotifyLocationVisited(string locationId)
        {
            OnLocationVisited?.Invoke(locationId);
            UpdateQuestObjectives(QuestObjectiveType.VisitLocation, locationId);
        }

        /// <summary>
        /// Update quest objectives that match the type and target.
        /// </summary>
        private void UpdateQuestObjectives(QuestObjectiveType type, string targetId)
        {
            foreach (var quest in activeQuests)
            {
                foreach (var objective in quest.Objectives)
                {
                    if (objective.Type == type && objective.TargetId == targetId)
                    {
                        quest.UpdateObjective(targetId, 1);
                        OnQuestObjectiveUpdated?.Invoke(quest, objective);
                    }
                }
            }
        }

        #endregion

        #region Story Event Triggers

        /// <summary>
        /// Register a story event by ID for lookup.
        /// </summary>
        public void RegisterStoryEvent(string eventId, StoryEvent storyEvent)
        {
            if (string.IsNullOrEmpty(eventId) || storyEvent == null) return;
            _eventRegistry[eventId] = storyEvent;
        }

        /// <summary>
        /// Unregister a story event.
        /// </summary>
        public void UnregisterStoryEvent(string eventId)
        {
            if (string.IsNullOrEmpty(eventId)) return;
            _eventRegistry.Remove(eventId);
        }

        /// <summary>
        /// Trigger a story event by ID.
        /// Used by NarrativeGraph to fire events from narrative nodes.
        /// </summary>
        public void TriggerEvent(string eventId)
        {
            if (string.IsNullOrEmpty(eventId))
            {
                Debug.LogWarning("[EventManager] Cannot trigger null/empty event ID");
                return;
            }

            OnStoryEventTriggered?.Invoke(eventId);

            if (_eventRegistry.TryGetValue(eventId, out StoryEvent storyEvent))
            {
                storyEvent.TriggerEvent();
                Debug.Log($"[EventManager] Triggered story event: {eventId}");
            }
            else
            {
                Debug.LogWarning($"[EventManager] No registered event found for ID: {eventId}");
            }
        }

        /// <summary>
        /// Check if an event ID is registered.
        /// </summary>
        public bool IsEventRegistered(string eventId)
        {
            return !string.IsNullOrEmpty(eventId) && _eventRegistry.ContainsKey(eventId);
        }

        #endregion

        /// <summary>
        /// Grant a crafting recipe to the player (called from events).
        /// </summary>
        public void GrantRecipe(CraftingRecipe recipe)
        {
            if (craftingManager != null && craftingManager.recipeDatabase != null)
            {
                craftingManager.recipeDatabase.DiscoverRecipe(recipe);
            }
        }

        /// <summary>
        /// Modify NPC behavior parameters (called from events).
        /// </summary>
        public void ModifyNPCBehavior(float aggressionMultiplier)
        {
            if (npcManager != null)
            {
                // In a full implementation, this would modify NPC behavior
                Debug.Log($"NPC aggression multiplier changed to: {aggressionMultiplier}");
            }
        }

        /// <summary>
        /// Clear all active quests (called on run end).
        /// </summary>
        public void ClearAllQuests()
        {
            foreach (var quest in activeQuests.ToArray())
            {
                quest.OnQuestCompleted -= HandleQuestCompleted;
            }
            activeQuests.Clear();
        }
    }
}