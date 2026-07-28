using System.Collections.Generic;
using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Inventory
{
    public class InventoryManager : Singleton<InventoryManager>
    {
        public int inventorySize = 20;
        public List<InventorySlot> Slots = new List<InventorySlot>();

        protected override void Awake()
        {
            base.Awake();
            InitializeInventory();
        }

        private void InitializeInventory()
        {
            for (int i = 0; i < inventorySize; i++)
            {
                Slots.Add(new InventorySlot(null, 0));
            }
        }

        public bool AddItem(ItemData item, int amount)
        {
            // First check for existing stacks
            foreach (var slot in Slots)
            {
                if (!slot.IsEmpty && slot.Item.itemID == item.itemID && slot.Quantity < item.maxStack)
                {
                    int spaceLeft = item.maxStack - slot.Quantity;
                    if (amount <= spaceLeft)
                    {
                        slot.AddQuantity(amount);
                        EventBus.Publish(new InventoryUpdatedEvent());
                        return true;
                    }
                    else
                    {
                        slot.AddQuantity(spaceLeft);
                        amount -= spaceLeft;
                    }
                }
            }

            // Then look for empty slots
            foreach (var slot in Slots)
            {
                if (slot.IsEmpty)
                {
                    int amountToAdd = Mathf.Min(amount, item.maxStack);
                    slot.Item = item;
                    slot.Quantity = amountToAdd;
                    amount -= amountToAdd;

                    if (amount <= 0)
                    {
                        EventBus.Publish(new InventoryUpdatedEvent());
                        return true;
                    }
                }
            }

            // Inventory is full
            EventBus.Publish(new InventoryUpdatedEvent());
            return amount <= 0;
        }

        public bool RemoveItem(ItemData item, int amount)
        {
            int totalAvailable = 0;
            foreach (var slot in Slots)
            {
                if (!slot.IsEmpty && slot.Item.itemID == item.itemID)
                {
                    totalAvailable += slot.Quantity;
                }
            }

            if (totalAvailable < amount) return false;

            int amountToRemove = amount;
            for (int i = Slots.Count - 1; i >= 0; i--)
            {
                var slot = Slots[i];
                if (!slot.IsEmpty && slot.Item.itemID == item.itemID)
                {
                    if (slot.Quantity >= amountToRemove)
                    {
                        slot.RemoveQuantity(amountToRemove);
                        EventBus.Publish(new InventoryUpdatedEvent());
                        return true;
                    }
                    else
                    {
                        amountToRemove -= slot.Quantity;
                        slot.ClearSlot();
                    }
                }
            }
            return false;
        }
    }

    public struct InventoryUpdatedEvent { }
}
