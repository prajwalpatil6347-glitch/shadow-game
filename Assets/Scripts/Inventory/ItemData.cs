using UnityEngine;

namespace ShadowEscape.Inventory
{
    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    /// <summary>
    /// Base ScriptableObject for all items in the game.
    /// </summary>
    [CreateAssetMenu(fileName = "New Item", menuName = "ShadowEscape/Inventory/Item")]
    public class ItemData : ScriptableObject
    {
        public string itemID;
        public string itemName;
        [TextArea]
        public string description;
        public Sprite icon;
        public ItemRarity rarity;
        public int maxStack = 1;
        public int baseValue = 10;
        public bool isCraftable;
    }
}
