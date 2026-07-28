using UnityEngine;

namespace ShadowEscape.Inventory
{
    public enum ConsumableType
    {
        Health,
        Stamina,
        Energy,
        Buff
    }

    [CreateAssetMenu(fileName = "New Consumable", menuName = "ShadowEscape/Inventory/Consumable")]
    public class ConsumableData : ItemData
    {
        public ConsumableType consumableType;
        public float amountRestored;
        public float duration; // For temporary buffs
    }
}
