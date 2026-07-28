using UnityEngine;

namespace ShadowEscape.NPC
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speakerName;
        [TextArea(3, 5)]
        public string text;
        public AudioClip voiceClip;
    }

    [CreateAssetMenu(fileName = "New Dialogue", menuName = "ShadowEscape/NPC/DialogueData")]
    public class DialogueData : ScriptableObject
    {
        public DialogueLine[] lines;
        public Quests.QuestData questToGive; // Optional quest after dialogue
    }
}
