using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Monitors player actions and triggers appropriate events.
    /// </summary>
    public class EventTriggerSystem : MonoBehaviour
    {
        public List<StoryEvent> eventsToMonitor = new List<StoryEvent>();

        private void Start()
        {
            // Subscribe to relevant game events
            var enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            if (enemyManager != null)
            {
                enemyManager.OnEnemyDied += HandleEnemyDeath;
            }

            var progressionManager = Object.FindAnyObjectByType<ProgressionManager>();
            if (progressionManager != null)
            {
                progressionManager.OnZoneChanged += HandleZoneChanged;
            }
        }

        private void HandleEnemyDeath()
        {
            CheckTriggers();
        }

        private void HandleZoneChanged(int newZone)
        {
            CheckTriggers();
        }

        /// <summary>
        /// Check all events to see if they should trigger.
        /// </summary>
        public void CheckTriggers()
        {
            foreach (var storyEvent in eventsToMonitor)
            {
                if (storyEvent.CanTrigger() && !storyEvent.isActive)
                {
                    storyEvent.TriggerEvent();
                }
            }
        }
    }
}
