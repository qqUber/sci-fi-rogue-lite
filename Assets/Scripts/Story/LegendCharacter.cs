using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Legend character with cross-run persistence and memory system.
    /// These NPCs remember player actions across multiple runs and evolve
    /// their attitude and behavior based on cumulative interactions.
    /// </summary>
    public class LegendCharacter : NPC.NPCComponent
    {
        [Header("Legend Configuration")]
        [Tooltip("Unique identifier for this legend (used for save/load)")]
        public string LegendId;

        [Tooltip("Starting attitude value (0 = hostile, 100 = friendly)")]
        [Range(0, 100)]
        public int BaseAttitude = 50;

        /// <summary>
        /// A single memory of an interaction with the player.
        /// </summary>
        [System.Serializable]
        public class MemoryEntry
        {
            public string EventId;
            public long Timestamp;
            public int AttitudeChange;
            public string Description;
        }

        /// <summary>
        /// Serializable state for cross-run persistence.
        /// </summary>
        [System.Serializable]
        public class LegendSaveState
        {
            public string LegendId;
            public int CurrentAttitude;
            public List<MemoryEntry> Memories = new List<MemoryEntry>();
            public List<string> KnownFactsList = new List<string>(); // Serialized form of KnownFacts
            public int EncounterCount;

            /// <summary>
            /// Non-serialized HashSet for runtime use.
            /// </summary>
            [System.NonSerialized]
            public HashSet<string> KnownFacts = new HashSet<string>();
        }

        private LegendSaveState _state;
        private bool _stateLoaded = false;

        protected override void Awake()
        {
            base.Awake();
            LoadState();
        }

        #region State Management

        /// <summary>
        /// Load saved state from persistent storage.
        /// If no saved state exists, initializes with defaults.
        /// </summary>
        public void LoadState()
        {
            if (string.IsNullOrEmpty(LegendId))
            {
                Debug.LogWarning($"[LegendCharacter] No LegendId set on {gameObject.name}");
                InitializeDefaultState();
                return;
            }

            // Try to load from SaveManager
            if (SaveManager.Instance != null)
            {
                var savedData = SaveManager.Instance.LoadLegendState(LegendId);
                if (savedData != null)
                {
                    LoadFromSavedData(savedData);
                    _stateLoaded = true;
                    return;
                }
            }

            // No saved state, initialize defaults
            InitializeDefaultState();
        }

        /// <summary>
        /// Initialize state with default values.
        /// </summary>
        private void InitializeDefaultState()
        {
            _state = new LegendSaveState
            {
                LegendId = this.LegendId,
                CurrentAttitude = BaseAttitude,
                EncounterCount = 0,
                Memories = new List<MemoryEntry>(),
                KnownFactsList = new List<string>(),
                KnownFacts = new HashSet<string>()
            };
            _stateLoaded = true;
        }

        /// <summary>
        /// Load state from saved data.
        /// </summary>
        private void LoadFromSavedData(LegendSaveData savedData)
        {
            _state = new LegendSaveState
            {
                LegendId = savedData.LegendId,
                CurrentAttitude = savedData.CurrentAttitude,
                EncounterCount = savedData.EncounterCount,
                Memories = new List<MemoryEntry>(),
                KnownFactsList = new List<string>(savedData.KnownFactsList),
                KnownFacts = new HashSet<string>(savedData.KnownFactsList)
            };

            // Convert LegendMemoryEntry to MemoryEntry
            foreach (var entry in savedData.Memories)
            {
                _state.Memories.Add(new MemoryEntry
                {
                    EventId = entry.EventId,
                    Timestamp = entry.Timestamp,
                    AttitudeChange = entry.AttitudeChange,
                    Description = entry.Description
                });
            }

            // Increment encounter count (player is meeting this legend again)
            _state.EncounterCount++;

            // Update reputation from loaded attitude
            BaseReputation = _state.CurrentAttitude;

            Debug.Log($"[LegendCharacter] Loaded state for {LegendId}: Attitude={_state.CurrentAttitude}, Encounters={_state.EncounterCount}");
        }

        /// <summary>
        /// Save current state to persistent storage.
        /// Called automatically on important events and on destruction.
        /// </summary>
        public void SaveState()
        {
            if (!_stateLoaded || _state == null) return;
            if (string.IsNullOrEmpty(LegendId)) return;

            if (SaveManager.Instance != null)
            {
                var saveData = GetStateForSerialization();
                SaveManager.Instance.SaveLegendState(LegendId, saveData);
            }
        }

        /// <summary>
        /// Get current state in serializable format.
        /// </summary>
        public LegendSaveData GetStateForSerialization()
        {
            if (_state == null) return null;

            // Sync KnownFacts to KnownFactsList for serialization
            _state.KnownFactsList = new List<string>(_state.KnownFacts);

            var saveData = new LegendSaveData
            {
                LegendId = _state.LegendId,
                CurrentAttitude = _state.CurrentAttitude,
                EncounterCount = _state.EncounterCount,
                KnownFactsList = new List<string>(_state.KnownFactsList)
            };

            // Convert memories
            foreach (var memory in _state.Memories)
            {
                saveData.Memories.Add(new LegendMemoryEntry
                {
                    EventId = memory.EventId,
                    Timestamp = memory.Timestamp,
                    AttitudeChange = memory.AttitudeChange,
                    Description = memory.Description
                });
            }

            return saveData;
        }

        /// <summary>
        /// Load state from a LegendSaveState object.
        /// Used for testing and state restoration.
        /// </summary>
        public void LoadFromSerializedState(LegendSaveState state)
        {
            if (state == null) return;

            _state = new LegendSaveState
            {
                LegendId = state.LegendId,
                CurrentAttitude = state.CurrentAttitude,
                EncounterCount = state.EncounterCount + 1, // Increment on load
                Memories = new List<MemoryEntry>(state.Memories),
                KnownFactsList = new List<string>(state.KnownFactsList),
                KnownFacts = new HashSet<string>(state.KnownFactsList)
            };

            BaseReputation = _state.CurrentAttitude;
            _stateLoaded = true;
        }

        #endregion

        #region Memory System

        /// <summary>
        /// Add a memory to this character's history.
        /// Memories affect attitude and persist across runs.
        /// </summary>
        /// <param name="eventId">Unique identifier for this event</param>
        /// <param name="attitudeChange">How this affects attitude (-100 to +100)</param>
        /// <param name="description">Human-readable description</param>
        public void AddMemory(string eventId, int attitudeChange, string description)
        {
            if (_state == null) return;

            var memory = new MemoryEntry
            {
                EventId = eventId,
                Timestamp = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                AttitudeChange = attitudeChange,
                Description = description
            };

            _state.Memories.Add(memory);

            // Update attitude with clamping
            _state.CurrentAttitude = Mathf.Clamp(_state.CurrentAttitude + attitudeChange, 0, 100);

            // Update reputation
            BaseReputation = _state.CurrentAttitude;

            // Auto-save on memory addition
            SaveState();

            Debug.Log($"[LegendCharacter] Memory added: {eventId} ({attitudeChange:+#;-#;0}) -> Attitude: {_state.CurrentAttitude}");
        }

        /// <summary>
        /// Get all memories for this character.
        /// </summary>
        public IReadOnlyList<MemoryEntry> GetMemories()
        {
            if (_state == null) return new List<MemoryEntry>().AsReadOnly();
            return _state.Memories.AsReadOnly();
        }

        #endregion

        #region Fact System

        /// <summary>
        /// Check if this character knows a specific fact.
        /// Facts represent knowledge the character has about the player or world.
        /// </summary>
        public bool KnowsFact(string factId)
        {
            if (_state == null || _state.KnownFacts == null) return false;
            return _state.KnownFacts.Contains(factId);
        }

        /// <summary>
        /// Teach this character a new fact.
        /// Facts persist across runs and affect dialogue options.
        /// </summary>
        public void LearnFact(string factId)
        {
            if (_state == null || _state.KnownFacts == null) return;
            if (string.IsNullOrEmpty(factId)) return;

            if (_state.KnownFacts.Add(factId))
            {
                SaveState();
                Debug.Log($"[LegendCharacter] {LegendId} learned fact: {factId}");
            }
        }

        /// <summary>
        /// Get all known facts for this character.
        /// </summary>
        public IReadOnlyCollection<string> GetKnownFacts()
        {
            if (_state == null || _state.KnownFacts == null) return new HashSet<string>();
            return _state.KnownFacts;
        }

        #endregion

        #region Queries

        /// <summary>
        /// Get current attitude towards player.
        /// 0 = Hostile, 50 = Neutral, 100 = Friendly.
        /// </summary>
        public int GetCurrentAttitude()
        {
            if (_state == null) return BaseAttitude;
            return _state.CurrentAttitude;
        }

        /// <summary>
        /// Get number of times player has encountered this character.
        /// </summary>
        public int GetEncounterCount()
        {
            if (_state == null) return 0;
            return _state.EncounterCount;
        }

        /// <summary>
        /// Check if this is the first encounter with this legend.
        /// </summary>
        public bool IsFirstEncounter()
        {
            return _state == null || _state.EncounterCount <= 1;
        }

        #endregion

        #region Cleanup

        private void OnDestroy()
        {
            SaveState();
        }

        #endregion
    }
}
