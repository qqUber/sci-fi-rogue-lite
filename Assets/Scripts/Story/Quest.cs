using UnityEngine;
using System.Collections.Generic;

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
}
