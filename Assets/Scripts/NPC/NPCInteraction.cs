using UnityEngine;
using ShadowEscape.Core;
using ShadowEscape.Quests;

namespace ShadowEscape.NPC
{
    public class NPCInteraction : MonoBehaviour, IInteractable
    {
        public string npcName = "Survivor";
        public DialogueData dialogueSequence;

        public string InteractionPrompt => $"Talk to {npcName}";

        public bool Interact(GameObject interactor)
        {
            Debug.Log($"Initiating dialogue with {npcName}...");
            
            // Publish event to UI to display the dialogue
            EventBus.Publish(new DialogueStartedEvent { Dialogue = dialogueSequence, NPC = this });

            // Automatically give quest for this example
            if (dialogueSequence != null && dialogueSequence.questToGive != null)
            {
                QuestManager.Instance.AcceptQuest(dialogueSequence.questToGive);
            }

            return true;
        }
    }

    public struct DialogueStartedEvent
    {
        public DialogueData Dialogue;
        public NPCInteraction NPC;
    }
}
