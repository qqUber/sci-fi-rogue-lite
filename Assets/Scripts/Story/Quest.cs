using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Player;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Story.NPC;

namespace SciFiRogueLite.Story
{
    public enum QuestObjectiveType
    {
        Kill,
        Collect,
        VisitLocation,
        TalkToNPC,
        Survive
    }

    public enum QuestState
    {
        NotStarted,
        InProgress,
        Completed,
        Failed
    }

    [System.Serializable]
    public class QuestObjective
    {
        public QuestObjectiveType Type;
        public string TargetId;
        public int RequiredAmount = 1;
        public int CurrentAmount = 0;
        public string Description;
        
        public bool IsComplete => CurrentAmount >= RequiredAmount;
    }

    [CreateAssetMenu(fileName = "NewQuest", menuName = "Story/Quest")]
    public class Quest : ScriptableObject
    {
        public string QuestId;
        public string Title;
        public string Description;
        public List<QuestObjective> Objectives = new List<QuestObjective>();
        public List<QuestReward> Rewards = new List<QuestReward>();
        
        [HideInInspector] public QuestState State = QuestState.NotStarted;

        public event System.Action<Quest> OnQuestCompleted;
        public event System.Action<QuestObjective> OnObjectiveUpdated;

        public void StartQuest()
        {
            State = QuestState.InProgress;
            EventManager.Instance.RegisterQuest(this);
        }

        public void UpdateObjective(string targetId, int amount)
        {
            foreach (var objective in Objectives)
            {
                if (objective.TargetId == targetId)
                {
                    objective.CurrentAmount += amount;
                    OnObjectiveUpdated?.Invoke(objective);
                    
                    CheckCompletion();
                }
            }
        }

        private void CheckCompletion()
        {
            bool allComplete = true;
            foreach (var objective in Objectives)
            {
                if (!objective.IsComplete)
                {
                    allComplete = false;
                    break;
                }
            }

            if (allComplete && State == QuestState.InProgress)
            {
                CompleteQuest();
            }
        }

        private void CompleteQuest()
        {
            State = QuestState.Completed;
            
            foreach (var reward in Rewards)
            {
                reward.GrantReward();
            }
            
            OnQuestCompleted?.Invoke(this);
            EventManager.Instance.UnregisterQuest(this);
        }
    }

    [System.Serializable]
    public abstract class QuestReward
    {
        public abstract void GrantReward();
    }

    [System.Serializable]
    public class CurrencyReward : QuestReward
    {
        public int Amount;
        
        public override void GrantReward()
        {
            Inventory.InventoryManager.Instance.AddCurrency(Amount);
        }
    }

    [System.Serializable]
    public class ItemReward : QuestReward
    {
        public Inventory.InventoryItem Item;
        public int Quantity = 1;

        public override void GrantReward()
        {
            Inventory.InventoryManager.Instance.AddItem(Item, Quantity);
        }
    }

    /// <summary>
    /// Quest reward that spawns an allied NPC to assist in combat.
    /// Implements NPC-04: Temporary combat allies as quest rewards.
    /// </summary>
    [System.Serializable]
    public class AllySpawnReward : QuestReward
    {
        [Tooltip("Type of ally to spawn")]
        public AllyArchetype AllyType;

        [Tooltip("Duration in seconds the ally will assist (0 = no limit)")]
        public float DurationSeconds = 60f;

        [Tooltip("Prefab for the ally NPC (must have AllyNPC component)")]
        public GameObject AllyPrefab;

        [Tooltip("Offset from player position to spawn")]
        public Vector3 SpawnOffset = new Vector3(2f, 0f, 0f);

        public override void GrantReward()
        {
            // Validate prefab
            if (AllyPrefab == null)
            {
                Debug.LogError("[AllySpawnReward] AllyPrefab is not assigned!");
                return;
            }

            // Get player reference
            var player = Player.PlayerCharacter.Instance;
            if (player == null)
            {
                Debug.LogWarning("[AllySpawnReward] No player found, cannot spawn ally");
                return;
            }

            // Spawn ally at player position with offset
            Vector3 spawnPosition = player.Position + SpawnOffset;
            GameObject allyInstance = Object.Instantiate(AllyPrefab, spawnPosition, Quaternion.identity);

            // Initialize ally NPC
            var allyNPC = allyInstance.GetComponent<AllyNPC>();
            if (allyNPC == null)
            {
                Debug.LogError($"[AllySpawnReward] AllyPrefab does not have AllyNPC component!");
                Object.Destroy(allyInstance);
                return;
            }

        // Get current level from LevelManager
        int currentLevel = 0;
        if (LevelManager.Instance != null)
        {
            currentLevel = LevelManager.Instance.currentLevel;
        }

            // Initialize with archetype and duration
            allyNPC.Initialize(AllyType, DurationSeconds, currentLevel);

            // Set ally name for debugging
            allyInstance.name = $"Ally_{AllyType}_{System.DateTime.Now.Ticks}";

            Debug.Log($"[AllySpawnReward] Spawned {AllyType} ally for {DurationSeconds}s at level {currentLevel}");
        }

        /// <summary>
        /// Get description of this reward for dialogue display.
        /// </summary>
        public string GetRewardDescription()
        {
            string durationText = DurationSeconds > 0 ? $"{DurationSeconds}s" : "unlimited";
            return $"{AllyType} ally ({durationText})";
        }
    }
}
