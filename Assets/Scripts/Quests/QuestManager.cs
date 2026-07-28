using System.Collections.Generic;
using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Quests
{
    public class QuestManager : Singleton<QuestManager>
    {
        private Dictionary<string, QuestStatus> questStatuses = new Dictionary<string, QuestStatus>();
        
        public void AcceptQuest(QuestData quest)
        {
            if (!questStatuses.ContainsKey(quest.questID) || questStatuses[quest.questID] == QuestStatus.NotStarted)
            {
                questStatuses[quest.questID] = QuestStatus.Active;
                Debug.Log($"Quest Accepted: {quest.questName}");
                EventBus.Publish(new QuestUpdatedEvent { Quest = quest, Status = QuestStatus.Active });
            }
        }

        public void CompleteQuest(QuestData quest)
        {
            if (questStatuses.ContainsKey(quest.questID) && questStatuses[quest.questID] == QuestStatus.Active)
            {
                questStatuses[quest.questID] = QuestStatus.Completed;
                Debug.Log($"Quest Completed: {quest.questName}");
                
                // Give Rewards
                Economy.EconomyManager.Instance.AddCredits(quest.rewardCredits);
                if (quest.rewardItem != null)
                {
                    Inventory.InventoryManager.Instance.AddItem(quest.rewardItem, 1);
                }
                
                EventBus.Publish(new QuestUpdatedEvent { Quest = quest, Status = QuestStatus.Completed });
            }
        }

        public QuestStatus GetQuestStatus(string questID)
        {
            if (questStatuses.TryGetValue(questID, out QuestStatus status))
            {
                return status;
            }
            return QuestStatus.NotStarted;
        }
    }

    public struct QuestUpdatedEvent
    {
        public QuestData Quest;
        public QuestStatus Status;
    }
}
