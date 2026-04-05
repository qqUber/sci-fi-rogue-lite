using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Manager for multiple ending paths based on player choices.
    /// </summary>
    public class EndingManager : MonoBehaviour
    {
        public static EndingManager Instance { get; private set; }

        public enum EndingType
        {
            Neutral,
            Heroic,
            Corrupted,
            Secret
        }

        [System.Serializable]
        public class EndingDefinition
        {
            public EndingType Type;
            public string Name;
            public string Description;
            public int MinimumThreshold;
            public List<string> RequiredFlags = new List<string>();
            public bool IsLocked = true;
            public int UnlockCount = 0;
        }

        public List<EndingDefinition> Endings = new List<EndingDefinition>();
        
        [System.Serializable]
        public class EndingSaveState
        {
            public HashSet<EndingType> UnlockedEndings = new HashSet<EndingType>();
            public Dictionary<EndingType, int> CompletionCount = new Dictionary<EndingType, int>();
        }

        private EndingSaveState _saveState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            LoadState();
        }

        private void LoadState()
        {
            _saveState = SaveSystem.Instance.LoadEndingState();
            
            if (_saveState == null)
            {
                _saveState = new EndingSaveState();
            }
            
            // Update ending definitions
            foreach (var ending in Endings)
            {
                ending.IsLocked = !_saveState.UnlockedEndings.Contains(ending.Type);
                ending.UnlockCount = _saveState.CompletionCount.TryGetValue(ending.Type, out int count) ? count : 0;
            }
        }

        private void SaveState()
        {
            SaveSystem.Instance.SaveEndingState(_saveState);
        }

        /// <summary>
        /// Calculate which ending the player qualifies for based on current run.
        /// </summary>
        public EndingDefinition CalculateEnding()
        {
            int karma = StoryFlags.Instance.CalculateKarma();
            var availableEndings = new List<EndingDefinition>();
            
            foreach (var ending in Endings)
            {
                if (karma >= ending.MinimumThreshold)
                {
                    bool requirementsMet = true;
                    foreach (var flag in ending.RequiredFlags)
                    {
                        if (!StoryFlags.Instance.HasFlag(flag))
                        {
                            requirementsMet = false;
                            break;
                        }
                    }
                    
                    if (requirementsMet)
                    {
                        availableEndings.Add(ending);
                    }
                }
            }
            
            // Sort by highest threshold
            availableEndings.Sort((a, b) => b.MinimumThreshold.CompareTo(a.MinimumThreshold));
            
            return availableEndings.Count > 0 ? availableEndings[0] : Endings.Find(e => e.Type == EndingType.Neutral);
        }

        /// <summary>
        /// Trigger ending sequence and unlock permanently.
        /// </summary>
        public void TriggerEnding(EndingDefinition ending)
        {
            if (!_saveState.UnlockedEndings.Contains(ending.Type))
            {
                _saveState.UnlockedEndings.Add(ending.Type);
                ending.IsLocked = false;
            }
            
            if (!_saveState.CompletionCount.ContainsKey(ending.Type))
            {
                _saveState.CompletionCount[ending.Type] = 0;
            }
            
            _saveState.CompletionCount[ending.Type]++;
            ending.UnlockCount = _saveState.CompletionCount[ending.Type];
            
            SaveState();
            
            // Trigger ending event
            EventManager.Instance.TriggerEvent("ENDING_" + ending.Type.ToString());
        }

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
    }
}
