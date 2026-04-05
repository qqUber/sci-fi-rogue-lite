using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.AI
{
    /// <summary>
    /// Manages NPC spawning, behavior assignment, and difficulty scaling.
    /// </summary>
    public class NPCManager : MonoBehaviour
    {
        [Header("NPC Settings")]
        public GameObject npcPrefab;
        public Transform[] spawnPoints;
        public float spawnInterval = 5f;
        public int maxNPCs = 10;
        
        [Header("Difficulty Scaling")]
        public AdaptiveNNComponent adaptiveNNComponent;
        public float baseDifficulty = 1f;
        public float difficultyMultiplier = 1f;
        
        private List<GameObject> activeNPCs = new List<GameObject>();
        private float lastSpawnTime;
        
        private void Awake()
        {
            if (adaptiveNNComponent == null)
            {
                adaptiveNNComponent = GetComponent<AdaptiveNNComponent>();
            }
        }
        
        private void Update()
        {
            HandleSpawning();
            UpdateDifficulty();
        }
        
        private void HandleSpawning()
        {
            if (Time.time - lastSpawnTime < spawnInterval || activeNPCs.Count >= maxNPCs)
            {
                return;
            }
            
            SpawnNPC();
            lastSpawnTime = Time.time;
        }
        
        public void SpawnNPC()
        {
            if (npcPrefab == null || spawnPoints.Length == 0)
            {
                Debug.LogWarning("NPC prefab or spawn points not set");
                return;
            }
            
            // Choose random spawn point
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject npcInstance = Instantiate(npcPrefab, spawnPoint.position, spawnPoint.rotation);
            
            // Assign behavior tree and adaptive NN component
            NPCBehaviorTree behaviorTree = npcInstance.GetComponent<NPCBehaviorTree>();
            if (behaviorTree == null)
            {
                behaviorTree = npcInstance.AddComponent<NPCBehaviorTree>();
            }
            
            if (adaptiveNNComponent != null)
            {
                behaviorTree.adaptiveNNComponent = adaptiveNNComponent;
            }
            
            activeNPCs.Add(npcInstance);
            
            // Subscribe to death event
            var hitDetection = npcInstance.GetComponent<HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.OnDeath += HandleNPCDied;
            }
        }
        
        private void HandleNPCDied()
        {
            // Remove from active list when NPC dies
            // Note: In a full implementation, we'd need to track which NPC died
            // For simplicity, we'll just reduce the count
            if (activeNPCs.Count > 0)
            {
                activeNPCs.RemoveAt(activeNPCs.Count - 1);
            }
        }
        
        private void UpdateDifficulty()
        {
            if (adaptiveNNComponent != null)
            {
                // Get adaptation signal from neural network
                float adaptationSignal = adaptiveNNComponent.GetAdaptationSignal();
                
                // Modify difficulty based on signal (0-1 range)
                // Higher aggression signal increases difficulty
                difficultyMultiplier = baseDifficulty + (adaptationSignal * 0.5f); // Up to 1.5x base difficulty
                
                // Apply to global difficulty scaler if available
                var runScaler = FindObjectOfType<RunScaler>();
                if (runScaler != null)
                {
                    // In a full implementation, we'd modify the run scaler's behavior
                    // For now, we'll just log the difficulty change
                    Debug.Log($"NPC difficulty multiplier: {difficultyMultiplier}");
                }
            }
        }
        
        /// <summary>
        /// Get current NPC count.
        /// </summary>
        public int GetActiveNPCCount()
        {
            return activeNPCs.Count;
        }
        
        /// <summary>
        /// Clear all active NPCs.
        /// </summary>
        public void ClearNPCs()
        {
            foreach (var npc in activeNPCs)
            {
                if (npc != null)
                {
                    Destroy(npc);
                }
            }
            activeNPCs.Clear();
        }
    }
}