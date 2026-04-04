using UnityEngine;
using System;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Base class for all story event types.
    /// </summary>
    public abstract class StoryEvent : MonoBehaviour
    {
        public string eventId;
        public string eventName;
        public string description;
        public bool isOneShot = true;
        public bool isActive { get; protected set; }

        public event Action<StoryEvent> OnEventTriggered;

        /// <summary>
        /// Trigger the story event.
        /// </summary>
        public virtual void TriggerEvent()
        {
            isActive = true;
            OnEventTriggered?.Invoke(this);
            ExecuteEvent();
        }

        /// <summary>
        /// Implementation of event behavior.
        /// </summary>
        protected abstract void ExecuteEvent();

        /// <summary>
        /// Check if this event can be triggered right now.
        /// </summary>
        public abstract bool CanTrigger();

        /// <summary>
        /// Get data associated with this event.
        /// </summary>
        public abstract object GetEventData();
    }
}