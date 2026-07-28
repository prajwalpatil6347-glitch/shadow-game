using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Hacking
{
    public class HackingTerminal : MonoBehaviour, IInteractable
    {
        public int securityLevel = 1;
        public bool isHacked = false;

        public string InteractionPrompt => isHacked ? "Hacked" : $"Hack Terminal (Lvl {securityLevel})";

        public bool Interact(GameObject interactor)
        {
            if (isHacked) return false;

            // In a real implementation, you would check if the player's hacking skill >= securityLevel
            // and then open the Hacking Minigame UI.
            Debug.Log($"Initiating Hack on Terminal Level {securityLevel}...");
            EventBus.Publish(new HackingStartedEvent { Terminal = this });
            return true;
        }

        public void CompleteHack()
        {
            isHacked = true;
            Debug.Log("Terminal Hacked Successfully!");
            // e.g. Open doors, disable cameras
        }
    }

    public struct HackingStartedEvent
    {
        public HackingTerminal Terminal;
    }
}
