using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Legend character with cross-run persistence and memory system.
    /// </summary>
    public class LegendCharacter : NPC.NPCComponent
    {
        [Header("Legend Configuration")]
        public string LegendId;
        public int BaseAttitude = 50; // 0 = hostile, 100 = friendly
        public List<string> MemoryFlags = new List<string>();
        
        [System.Serializable]
        public class MemoryEntry
        {
            public string EventId;
            public long Timestamp;
            public int AttitudeChange;
            public string Description;
        }
        
        [System.Serializable]
        public class LegendSaveState
        {
            public string LegendId;
            public int CurrentAttitude;
            public List<MemoryEntry> Memories = new List<MemoryEntry>();
            public HashSet<string> KnownFacts = new HashSet<string>();
            public int EncounterCount;
        }
        
        private LegendSaveState _state;

        protected override void Awake()
        {
            base.Awake();
            LoadState();
        }

        /// <summary>
        /// Load saved state from persistent storage.
        /// </summary>
        public void LoadState()
        {
            _state = SaveSystem.Instance.LoadLegendState(LegendId);
            
            if (_state == null)
            {
                _state = new LegendSaveState
                {
                    LegendId = this.LegendId,
                    CurrentAttitude = BaseAttitude,
                    EncounterCount = 0
                };
            }
            
            BaseReputation = _state.CurrentAttitude;
            _state.EncounterCount++;
            
            SaveState();
        }

        /// <summary>
        /// Save current state to persistent storage.
        /// </summary>
        public void SaveState()
        {
            SaveSystem.Instance.SaveLegendState(LegendId, _state);
        }

        /// <summary>
        /// Add a memory to this character's history.
        /// </summary>
        public void AddMemory(string eventId, int attitudeChange, string description)
        {
            var memory = new MemoryEntry
            {
                EventId = eventId,
                Timestamp = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                AttitudeChange = attitudeChange,
                Description = description
            };
            
            _state.Memories.Add(memory);
            _state.CurrentAttitude = Mathf.Clamp(_state.CurrentAttitude + attitudeChange, 0, 100);
            BaseReputation = _state.CurrentAttitude;
            
            SaveState();
        }

        /// <summary>
        /// Check if this character knows a specific fact.
        /// </summary>
        public bool KnowsFact(string factId)
        {
            return _state.KnownFacts.Contains(factId);
        }

        /// <summary>
        /// Teach this character a new fact.
        /// </summary>
        public void LearnFact(string factId)
        {
            _state.KnownFacts.Add(factId);
            SaveState();
        }

        /// <summary>
        /// Get current attitude towards player.
        /// </summary>
        public int GetCurrentAttitude() => _state.CurrentAttitude;
        
        /// <summary>
        /// Get number of times player has encountered this character.
        /// </summary>
        public int GetEncounterCount() => _state.EncounterCount;
        
        /// <summary>
        /// Get all memories for this character.
        /// </summary>
        public IReadOnlyList<MemoryEntry> GetMemories() => _state.Memories.AsReadOnly();

        private void OnDestroy()
        {
            SaveState();
        }
    }
}
