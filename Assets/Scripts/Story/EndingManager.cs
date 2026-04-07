using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Manager for multiple ending paths based on player choices.
    /// Requirements:
    /// - 3 distinct endings calculated based on story flag thresholds
    /// - Ending requirements are not explicitly revealed to player
    /// - Endings unlock progressively across multiple runs
    /// - Ending state is persisted permanently
    /// </summary>
    public class EndingManager : MonoBehaviour
    {
        public static EndingManager Instance { get; private set; }

        /// <summary>
        /// Available ending types. Requirements are hidden from player.
        /// </summary>
        public enum EndingType
        {
            Neutral,     // Default ending - complete the run without significant karma
            Heroic,      // High positive karma - saved crew, spared enemies
            Corrupted,   // High negative karma - ruthless choices, betrayed allies
            Secret       // Hidden ending - specific flag combination
        }

        [System.Serializable]
        public class EndingDefinition
        {
            public EndingType Type;
            public string Name;
            [TextArea(2, 4)] public string Description;
            [TextArea(3, 6)] public string EpilogueText;

            [Header("Requirements (Hidden from Player)")]
            [Tooltip("Minimum karma score needed")]
            public int MinimumKarma;
            [Tooltip("Maximum karma score (for negative endings)")]
            public int MaximumKarma = int.MaxValue;
            [Tooltip("Required story flags for this ending")]
            public List<string> RequiredFlags = new List<string>();
            [Tooltip("Flags that block this ending")]
            public List<string> BlockingFlags = new List<string>();

            [Header("State")]
            public bool IsLocked = true;
            public int UnlockCount = 0;
            public System.DateTime FirstUnlockDate;
        }

        [Header("Endings Configuration")]
        public List<EndingDefinition> Endings = new List<EndingDefinition>();

        [Header("Events")]
        /// <summary>
        /// Fired when an ending is unlocked for the first time.
        /// </summary>
        public event System.Action<EndingDefinition> OnEndingUnlocked;

        /// <summary>
        /// Fired when the player reaches an ending.
        /// </summary>
        public event System.Action<EndingDefinition> OnEndingReached;

        private EndingSaveState _saveState;
        private const string SAVE_FILE = "save_endings.json";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeDefaultEndings();
            LoadState();
        }

        /// <summary>
        /// Initialize default ending definitions if not configured.
        /// </summary>
        private void InitializeDefaultEndings()
        {
            if (Endings.Count > 0) return;

            Endings = new List<EndingDefinition>
            {
                new EndingDefinition
                {
                    Type = EndingType.Neutral,
                    Name = "Survivor's End",
                    Description = "You completed your journey through the station.",
                    EpilogueText = "The escape pod drifted into the void. Behind you, the station's lights flickered and died. You survived, but at what cost?",
                    MinimumKarma = -30,
                    MaximumKarma = 30
                },
                new EndingDefinition
                {
                    Type = EndingType.Heroic,
                    Name = "Redemption",
                    Description = "Your choices saved those who could be saved.",
                    EpilogueText = "The station's survivors gathered in the hangar. Because of you, they would see another dawn. Your name would be remembered.",
                    MinimumKarma = 30,
                    MaximumKarma = int.MaxValue
                },
                new EndingDefinition
                {
                    Type = EndingType.Corrupted,
                    Name = "What Remains",
                    Description = "Power at any cost leaves nothing worth having.",
                    EpilogueText = "The station fell silent. Those who opposed you were gone. In the end, you were alone with your choices.",
                    MinimumKarma = int.MinValue,
                    MaximumKarma = -30
                },
                new EndingDefinition
                {
                    Type = EndingType.Secret,
                    Name = "The Truth",
                    Description = "Some secrets were meant to stay buried.",
                    EpilogueText = "You found what others had forgotten. The station's purpose was never what they claimed. Now you understand why it had to be abandoned.",
                    MinimumKarma = -100,
                    MaximumKarma = 100,
                    RequiredFlags = new List<string> { "found_all_logs", "discovered_secret_room" }
                }
            };
        }

        #region State Persistence

        private void LoadState()
        {
            _saveState = LoadEndingState();

            if (_saveState == null)
            {
                _saveState = new EndingSaveState();
            }

            // Update ending definitions from loaded state
            foreach (var ending in Endings)
            {
                ending.IsLocked = !_saveState.UnlockedEndings.Contains(ending.Type);
                ending.UnlockCount = _saveState.CompletionCount.TryGetValue(ending.Type, out int count) ? count : 0;

                if (_saveState.UnlockDates.TryGetValue(ending.Type, out long ticks))
                {
                    ending.FirstUnlockDate = new System.DateTime(ticks);
                }
            }
        }

        private void SaveState()
        {
            SaveEndingState(_saveState);
        }

        /// <summary>
        /// Load ending state from save system.
        /// </summary>
        private EndingSaveState LoadEndingState()
        {
            // Use SaveManager for persistence
            string path = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);

            if (!System.IO.File.Exists(path))
            {
                Debug.Log("[EndingManager] No ending save found");
                return null;
            }

            try
            {
                string json = System.IO.File.ReadAllText(path);
                return JsonUtility.FromJson<EndingSaveState>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[EndingManager] Failed to load ending state: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Save ending state to disk.
        /// </summary>
        private void SaveEndingState(EndingSaveState state)
        {
            string path = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);

            try
            {
                string json = JsonUtility.ToJson(state, true);
                System.IO.File.WriteAllText(path, json);
                Debug.Log($"[EndingManager] Saved ending state");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[EndingManager] Failed to save ending state: {e.Message}");
            }
        }

        #endregion

        #region Ending Calculation

        /// <summary>
        /// Calculate which ending the player qualifies for based on current run.
        /// Uses karma score and required flags to determine ending.
        /// </summary>
        public EndingDefinition CalculateEnding()
        {
            int karma = StoryFlags.Instance.CalculateKarma();
            Debug.Log($"[EndingManager] Calculating ending with karma: {karma}");

            var qualifiedEndings = new List<EndingDefinition>();

            foreach (var ending in Endings)
            {
                // Check karma range
                if (karma < ending.MinimumKarma || karma > ending.MaximumKarma)
                    continue;

                // Check required flags
                bool requirementsMet = true;
                foreach (var flag in ending.RequiredFlags)
                {
                    if (!StoryFlags.Instance.HasFlag(flag))
                    {
                        requirementsMet = false;
                        break;
                    }
                }

                if (!requirementsMet) continue;

                // Check blocking flags
                bool blocked = false;
                foreach (var flag in ending.BlockingFlags)
                {
                    if (StoryFlags.Instance.HasFlag(flag))
                    {
                        blocked = true;
                        break;
                    }
                }

                if (blocked) continue;

                qualifiedEndings.Add(ending);
            }

            // Priority: Secret > Heroic/Corrupted > Neutral
            // This ensures secret ending is chosen if all requirements met
            EndingDefinition selectedEnding = null;

            // Check secret ending first
            var secretEnding = qualifiedEndings.Find(e => e.Type == EndingType.Secret);
            if (secretEnding != null)
            {
                selectedEnding = secretEnding;
            }
            else
            {
                // For heroic/corrupted, pick the one with stronger karma alignment
                var karmaEndings = qualifiedEndings.FindAll(e => e.Type == EndingType.Heroic || e.Type == EndingType.Corrupted);
                if (karmaEndings.Count > 0)
                {
                    // Pick ending furthest from neutral (highest absolute karma threshold)
                    karmaEndings.Sort((a, b) => Mathf.Abs(b.MinimumKarma).CompareTo(Mathf.Abs(a.MinimumKarma)));
                    selectedEnding = karmaEndings[0];
                }
            }

            // Default to neutral if nothing else qualifies
            if (selectedEnding == null)
            {
                selectedEnding = Endings.Find(e => e.Type == EndingType.Neutral);
            }

            Debug.Log($"[EndingManager] Calculated ending: {selectedEnding?.Name ?? "None"}");
            return selectedEnding;
        }

        /// <summary>
        /// Trigger ending sequence and unlock permanently.
        /// Called when player completes the final level.
        /// </summary>
        public void TriggerEnding(EndingDefinition ending)
        {
            if (ending == null)
            {
                Debug.LogError("[EndingManager] Cannot trigger null ending");
                return;
            }

            bool firstUnlock = !_saveState.UnlockedEndings.Contains(ending.Type);

            // Unlock ending if new
            if (firstUnlock)
            {
                _saveState.UnlockedEndings.Add(ending.Type);
                ending.IsLocked = false;
                ending.FirstUnlockDate = System.DateTime.Now;
                _saveState.UnlockDates[ending.Type] = ending.FirstUnlockDate.Ticks;

                Debug.Log($"[EndingManager] NEW ENDING UNLOCKED: {ending.Name}");
                OnEndingUnlocked?.Invoke(ending);
            }

            // Track completion count
            if (!_saveState.CompletionCount.ContainsKey(ending.Type))
            {
                _saveState.CompletionCount[ending.Type] = 0;
            }
            _saveState.CompletionCount[ending.Type]++;
            ending.UnlockCount = _saveState.CompletionCount[ending.Type];

            SaveState();

            // Fire event for UI
            OnEndingReached?.Invoke(ending);

            // Trigger narrative event
            if (EventManager.Instance != null)
            {
                EventManager.Instance.TriggerEvent("ENDING_" + ending.Type.ToString().ToUpper());
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Check if an ending has been unlocked permanently.
        /// </summary>
        public bool IsEndingUnlocked(EndingType type)
        {
            return _saveState.UnlockedEndings.Contains(type);
        }

        /// <summary>
        /// Get number of times an ending has been completed.
        /// </summary>
        public int GetEndingCompletionCount(EndingType type)
        {
            return _saveState.CompletionCount.TryGetValue(type, out int count) ? count : 0;
        }

        /// <summary>
        /// Get all ending definitions.
        /// </summary>
        public IReadOnlyList<EndingDefinition> GetAllEndings() => Endings.AsReadOnly();

        /// <summary>
        /// Get all unlocked ending types.
        /// </summary>
        public IEnumerable<EndingType> GetUnlockedEndings() => _saveState.UnlockedEndings;

        /// <summary>
        /// Get count of unique endings unlocked.
        /// </summary>
        public int GetUnlockedCount() => _saveState.UnlockedEndings.Count;

        /// <summary>
        /// Check if all endings have been unlocked.
        /// </summary>
        public bool HasAllEndings() => _saveState.UnlockedEndings.Count >= Endings.Count;

        /// <summary>
        /// Get total runs completed across all endings.
        /// </summary>
        public int GetTotalRuns()
        {
            int total = 0;
            foreach (var count in _saveState.CompletionCount.Values)
            {
                total += count;
            }
            return total;
        }

        /// <summary>
        /// Get ending definition by type.
        /// </summary>
        public EndingDefinition GetEnding(EndingType type)
        {
            return Endings.Find(e => e.Type == type);
        }

        /// <summary>
        /// Reset all ending progress (for new game).
        /// </summary>
        public void ResetProgress()
        {
            _saveState = new EndingSaveState();
            foreach (var ending in Endings)
            {
                ending.IsLocked = true;
                ending.UnlockCount = 0;
            }
            SaveState();
            Debug.Log("[EndingManager] Progress reset");
        }

        #endregion
    }

    /// <summary>
    /// Serializable save state for ending progress.
    /// </summary>
    [System.Serializable]
    public class EndingSaveState
    {
        public List<EndingManager.EndingType> UnlockedEndings = new List<EndingManager.EndingType>();
        public Dictionary<EndingManager.EndingType, int> CompletionCount = new Dictionary<EndingManager.EndingType, int>();
        public Dictionary<EndingManager.EndingType, long> UnlockDates = new Dictionary<EndingManager.EndingType, long>();
    }
}
