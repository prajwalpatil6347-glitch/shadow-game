using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShadowEscape.Crafting
{
    [Serializable]
    public struct CraftingRequirement
    {
        public Inventory.ItemData item;
        public int amount;
    }

    [CreateAssetMenu(fileName = "New Recipe", menuName = "ShadowEscape/Crafting/Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public Inventory.ItemData resultItem;
        public int resultAmount = 1;
        public List<CraftingRequirement> requirements;
        public float craftTime = 2f;
    }
}
