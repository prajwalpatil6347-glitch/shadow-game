using UnityEngine;

namespace ShadowEscape.Quests
{
    public enum QuestType
    {
        MainStory,
        SideQuest,
        Daily,
        Weekly
    }

    public enum QuestStatus
    {
        NotStarted,
        Active,
        Completed,
        Failed
    }

    [CreateAssetMenu(fileName = "New Quest", menuName = "ShadowEscape/Quests/QuestData")]
    public class QuestData : ScriptableObject
    {
        public string questID;
        public string questName;
        [TextArea]
        public string description;
        public QuestType questType;
        
        [Header("Rewards")]
        public int rewardCredits;
        public int rewardExperience;
        public Inventory.ItemData rewardItem;
    }
}
