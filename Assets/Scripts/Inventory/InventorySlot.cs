using System;
using UnityEngine;

namespace ShadowEscape.Inventory
{
    [Serializable]
    public class InventorySlot
    {
        public ItemData Item;
        public int Quantity;

        public InventorySlot(ItemData item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }

        public void AddQuantity(int amount)
        {
            Quantity += amount;
        }

        public void RemoveQuantity(int amount)
        {
            Quantity -= amount;
            if (Quantity <= 0)
            {
                ClearSlot();
            }
        }

        public void ClearSlot()
        {
            Item = null;
            Quantity = 0;
        }
        
        public bool IsEmpty => Item == null || Quantity <= 0;
    }
}
