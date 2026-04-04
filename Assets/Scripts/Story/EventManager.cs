using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Central story event management system.
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        [Header("Dependencies")]
        public StoryFlags storyFlags;
        public NPCManager npcManager;
        public CraftingManager craftingManager;

        public List<StoryEvent> activeEvents = new List<StoryEvent>();
        public List<StoryEvent> completedEvents = new List<StoryEvent>();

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
    }
}