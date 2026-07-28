using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Economy
{
    public class EconomyManager : Singleton<EconomyManager>
    {
        public int currentCredits { get; private set; }

        public void AddCredits(int amount)
        {
            currentCredits += amount;
            EventBus.Publish(new CreditsChangedEvent { Credits = currentCredits });
            Debug.Log($"Added {amount} credits. Total: {currentCredits}");
        }

        public bool SpendCredits(int amount)
        {
            if (currentCredits >= amount)
            {
                currentCredits -= amount;
                EventBus.Publish(new CreditsChangedEvent { Credits = currentCredits });
                return true;
            }
            return false;
        }
    }

    public struct CreditsChangedEvent { public int Credits; }
}
