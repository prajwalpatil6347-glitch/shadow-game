using UnityEngine;
using ShadowEscape.Core;
using ShadowEscape.Inventory;
using System.Collections.Generic;

namespace ShadowEscape.Crafting
{
    public class CraftingManager : Singleton<CraftingManager>
    {
        public bool CanCraft(CraftingRecipe recipe)
        {
            foreach (var req in recipe.requirements)
            {
                if (!HasItemAmount(req.item, req.amount))
                {
                    return false;
                }
            }
            return true;
        }

        public void Craft(CraftingRecipe recipe)
        {
            if (CanCraft(recipe))
            {
                foreach (var req in recipe.requirements)
                {
                    InventoryManager.Instance.RemoveItem(req.item, req.amount);
                }

                InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount);
                Debug.Log($"Crafted {recipe.resultAmount} of {recipe.resultItem.itemName}");
            }
            else
            {
                Debug.LogWarning("Cannot craft item, missing requirements.");
            }
        }

        private bool HasItemAmount(ItemData item, int amount)
        {
            int total = 0;
            foreach (var slot in InventoryManager.Instance.Slots)
            {
                if (!slot.IsEmpty && slot.Item.itemID == item.itemID)
                {
                    total += slot.Quantity;
                }
            }
            return total >= amount;
        }
    }
}
