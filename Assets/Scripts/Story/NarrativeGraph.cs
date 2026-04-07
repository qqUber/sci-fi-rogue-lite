using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Procedural narrative graph system for emergent story delivery.
    /// Tracks story progress across 10 levels and triggers narrative events based on accumulated flags.
    /// Performance budget: <1ms per frame during level transitions.
    /// </summary>
    public class NarrativeGraph : MonoBehaviour
    {
        public static NarrativeGraph Instance { get; private set; }

        /// <summary>
        /// Fired when a narrative event is triggered. Allows UI and other systems to respond.
        /// </summary>
        public event System.Action<NarrativeNode> OnNarrativeEventTriggered;

        [System.Serializable]
        public class NarrativeNode
        {
            public string NodeId;
            public int RequiredLevel;
            public List<string> RequiredFlags = new List<string>();
            public List<string> ProvidedFlags = new List<string>();
            public float Weight = 1f;
            public string EventId;
            [TextArea(2, 4)] public string Description;
        }

        [System.Serializable]
        public class NarrativeConnection
        {
            public string FromNodeId;
            public string ToNodeId;
            public float Weight = 1f;
        }

        [Header("Narrative Content")]
        public List<NarrativeNode> AllNodes = new List<NarrativeNode>();
        public List<NarrativeConnection> Connections = new List<NarrativeConnection>();

        [Header("Settings")]
        [Tooltip("Maximum narrative events to trigger per level")]
        public int maxEventsPerLevel = 3;

        [Header("Performance Tracking")]
        public bool enablePerformanceLogging = true;

        private HashSet<string> _completedNodes = new HashSet<string>();
        private Dictionary<string, NarrativeNode> _nodeLookup = new Dictionary<string, NarrativeNode>();
        private int _currentLevel = 0;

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
        /// Uses weighted selection for emergent variety.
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

            // Sort by weight (higher weight = more likely)
            available.Sort((a, b) => b.Weight.CompareTo(a.Weight));
            return available;
        }

        /// <summary>
        /// Trigger a narrative node execution.
        /// Sets provided flags and fires event for subscribers.
        /// </summary>
        public void TriggerNode(NarrativeNode node)
        {
            if (_completedNodes.Contains(node.NodeId))
            {
                Debug.LogWarning($"[NarrativeGraph] Node {node.NodeId} already completed, skipping");
                return;
            }

            Debug.Log($"[NarrativeGraph] Triggering narrative node: {node.NodeId} - {node.Description}");

            // Set provided flags for future narrative branching
            foreach (var flag in node.ProvidedFlags)
            {
                StoryFlags.Instance.SetFlag(flag, true);
                Debug.Log($"[NarrativeGraph] Set flag: {flag}");
            }

            // Mark as completed to prevent retriggering
            _completedNodes.Add(node.NodeId);

            // Fire event for UI/audio systems to respond
            OnNarrativeEventTriggered?.Invoke(node);

            // Log completion for debugging
            Debug.Log($"[NarrativeGraph] Node {node.NodeId} completed. Total completed: {_completedNodes.Count}");
        }

        /// <summary>
        /// Called by LevelManager when a new level starts.
        /// Selects and triggers narrative events based on current state.
        /// </summary>
        public void OnLevelStart(int levelNumber)
        {
            System.Diagnostics.Stopwatch sw = null;
            if (enablePerformanceLogging)
            {
                sw = System.Diagnostics.Stopwatch.StartNew();
            }

            _currentLevel = levelNumber;
            var availableNodes = GetAvailableNodes(levelNumber);

            if (availableNodes.Count == 0)
            {
                Debug.Log($"[NarrativeGraph] No narrative events available for level {levelNumber}");
                return;
            }

            // Select nodes based on weighted random selection
            int nodesToTrigger = Mathf.Min(maxEventsPerLevel, availableNodes.Count);
            var selectedNodes = new List<NarrativeNode>();

            for (int i = 0; i < nodesToTrigger && availableNodes.Count > 0; i++)
            {
                float totalWeight = 0f;
                foreach (var node in availableNodes)
                {
                    totalWeight += node.Weight;
                }

                if (totalWeight <= 0f) break;

                float randomValue = Random.value * totalWeight;
                float cumulative = 0f;

                NarrativeNode selectedNode = null;
                foreach (var node in availableNodes)
                {
                    cumulative += node.Weight;
                    if (randomValue <= cumulative)
                    {
                        selectedNode = node;
                        break;
                    }
                }

                if (selectedNode != null)
                {
                    selectedNodes.Add(selectedNode);
                    availableNodes.Remove(selectedNode);
                }
            }

            // Trigger selected nodes
            foreach (var node in selectedNodes)
            {
                TriggerNode(node);
            }

            if (enablePerformanceLogging && sw != null)
            {
                sw.Stop();
                Debug.Log($"[NarrativeGraph] Level {levelNumber} narrative setup took {sw.ElapsedMilliseconds}ms");
            }
        }

        /// <summary>
        /// Get count of narrative events triggered this run.
        /// </summary>
        public int GetCompletedCount() => _completedNodes.Count;

        /// <summary>
        /// Check if a specific narrative node has been completed.
        /// </summary>
        public bool IsNodeCompleted(string nodeId) => _completedNodes.Contains(nodeId);

        /// <summary>
        /// Get all completed node IDs for save system.
        /// </summary>
        public IEnumerable<string> GetCompletedNodeIds() => _completedNodes;

        /// <summary>
        /// Load completed nodes from save data.
        /// </summary>
        public void LoadCompletedNodes(IEnumerable<string> nodeIds)
        {
            _completedNodes.Clear();
            if (nodeIds != null)
            {
                foreach (var nodeId in nodeIds)
                {
                    _completedNodes.Add(nodeId);
                }
            }
        }

        /// <summary>
        /// Reset for new run (presists unlocks across runs via StoryFlags).
        /// </summary>
        public void ResetForNewRun()
        {
            _completedNodes.Clear();
            _currentLevel = 0;
        }

        private void OnEnable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted += OnLevelStart;
            }
        }

        private void OnDisable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted -= OnLevelStart;
            }
        }
    }
}
