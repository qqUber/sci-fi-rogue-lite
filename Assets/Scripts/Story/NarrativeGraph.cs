using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Procedural narrative graph system for emergent story delivery.
    /// </summary>
    public class NarrativeGraph : MonoBehaviour
    {
        public static NarrativeGraph Instance { get; private set; }

        [System.Serializable]
        public class NarrativeNode
        {
            public string NodeId;
            public int RequiredLevel;
            public List<string> RequiredFlags = new List<string>();
            public List<string> ProvidedFlags = new List<string>();
            public float Weight = 1f;
            public string EventId;
        }

        [System.Serializable]
        public class NarrativeConnection
        {
            public string FromNodeId;
            public string ToNodeId;
            public float Weight = 1f;
        }

        public List<NarrativeNode> AllNodes = new List<NarrativeNode>();
        public List<NarrativeConnection> Connections = new List<NarrativeConnection>();
        
        private HashSet<string> _completedNodes = new HashSet<string>();
        private Dictionary<string, NarrativeNode> _nodeLookup = new Dictionary<string, NarrativeNode>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            BuildLookupTable();
        }

        private void BuildLookupTable()
        {
            _nodeLookup.Clear();
            foreach (var node in AllNodes)
            {
                _nodeLookup[node.NodeId] = node;
            }
        }

        /// <summary>
        /// Get appropriate narrative events for current level and game state.
        /// </summary>
        public List<NarrativeNode> GetAvailableNodes(int currentLevel)
        {
            var available = new List<NarrativeNode>();
            
            foreach (var node in AllNodes)
            {
                if (_completedNodes.Contains(node.NodeId)) continue;
                if (node.RequiredLevel > currentLevel) continue;
                
                // Check required flags
                bool requirementsMet = true;
                foreach (var flag in node.RequiredFlags)
                {
                    if (!StoryFlags.Instance.HasFlag(flag))
                    {
                        requirementsMet = false;
                        break;
                    }
                }

                if (requirementsMet)
                {
                    available.Add(node);
                }
            }

            // Sort by weight
            available.Sort((a, b) => b.Weight.CompareTo(a.Weight));
            return available;
        }

        /// <summary>
        /// Trigger a narrative node execution.
        /// </summary>
        public void TriggerNode(NarrativeNode node)
        {
            if (_completedNodes.Contains(node.NodeId)) return;
            
            // Set provided flags
            foreach (var flag in node.ProvidedFlags)
            {
                StoryFlags.Instance.SetFlag(flag, true);
            }
            
            // Trigger event
            if (!string.IsNullOrEmpty(node.EventId))
            {
                EventManager.Instance.TriggerEvent(node.EventId);
            }
            
            _completedNodes.Add(node.NodeId);
        }

        /// <summary>
        /// Called when entering new level to place narrative elements.
        /// </summary>
        public void OnLevelGenerated(int levelNumber)
        {
            var availableNodes = GetAvailableNodes(levelNumber);
            
            // Select up to 3 nodes per level based on weighting
            int nodesToPlace = Mathf.Min(3, availableNodes.Count);
            
            for (int i = 0; i < nodesToPlace; i++)
            {
                float totalWeight = 0;
                foreach (var node in availableNodes)
                {
                    totalWeight += node.Weight;
                }
                
                float randomValue = Random.value * totalWeight;
                float cumulative = 0;
                
                foreach (var node in availableNodes)
                {
                    cumulative += node.Weight;
                    if (randomValue <= cumulative)
                    {
                        TriggerNode(node);
                        availableNodes.Remove(node);
                        break;
                    }
                }
            }
        }

        private void OnEnable()
        {
            EventManager.Instance.OnLevelGenerated += OnLevelGenerated;
        }

        private void OnDisable()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.OnLevelGenerated -= OnLevelGenerated;
            }
        }
    }
}
