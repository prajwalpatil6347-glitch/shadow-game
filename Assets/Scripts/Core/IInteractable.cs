namespace ShadowEscape.Core
{
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        bool Interact(UnityEngine.GameObject interactor);
    }
}
