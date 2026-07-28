using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Puzzles
{
    public class KeypadPuzzle : BasePuzzle
    {
        public string passcode = "1234";
        public UnityEngine.Events.UnityEvent OnPuzzleSolved;

        protected override void StartPuzzle(GameObject interactor)
        {
            Debug.Log($"Opening Keypad UI for {puzzleName}. Waiting for input...");
            // In a real implementation, this would open a UI Canvas for keypad entry
            EventBus.Publish(new KeypadOpenedEvent { Keypad = this });
        }

        public void AttemptCode(string input)
        {
            if (input == passcode)
            {
                CompletePuzzle();
            }
            else
            {
                Debug.LogWarning("Incorrect Passcode!");
            }
        }

        protected override void CompletePuzzle()
        {
            isSolved = true;
            Debug.Log($"{puzzleName} Solved!");
            OnPuzzleSolved?.Invoke();
        }
    }

    public struct KeypadOpenedEvent
    {
        public KeypadPuzzle Keypad;
    }
}
