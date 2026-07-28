using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Puzzles
{
    public abstract class BasePuzzle : MonoBehaviour, IInteractable
    {
        public bool isSolved;
        public string puzzleName = "Unknown Puzzle";

        public virtual string InteractionPrompt => isSolved ? "Solved" : $"Solve {puzzleName}";

        public bool Interact(GameObject interactor)
        {
            if (isSolved) return false;

            StartPuzzle(interactor);
            return true;
        }

        protected abstract void StartPuzzle(GameObject interactor);
        protected abstract void CompletePuzzle();
    }
}
