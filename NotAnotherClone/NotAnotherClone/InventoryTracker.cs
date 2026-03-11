using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace NotAnotherClone
{
    public static class InventoryTracker
    {
        private static Dictionary<string, int> inventory = new Dictionary<string, int>();
        public static Dictionary<string, int> Inventory => inventory;

        public static event Action<string, int> OnItemUpdated;
        public static event Action OnSlotChange;
        public static event Action OnMainSlotUpdated;
        public static event Action OnSelectionChanged;

        public static readonly string EMPTY_SLOT = "Empty";
        private static readonly string[] inventorySlots = new string[] { EMPTY_SLOT, EMPTY_SLOT, EMPTY_SLOT, EMPTY_SLOT};
        private static int nextMainSlotIndex;
        private static int currentMainSlotIndex;

        public static string MainSlot => inventorySlots[currentMainSlotIndex];
        public static int MainSlotIndex => nextMainSlotIndex;

        public static string GetSlot(int i) => inventorySlots[i];
        public static int TotalSlots => inventorySlots.Length;

        public static int GetItemCount(string itemName)
        {
            //BUG: If item has not been gained, aka the player has zero of it, this breaks
            //Debug.Assert(inventory.ContainsKey(itemName));

            if (inventory.ContainsKey(itemName))
            {
                return inventory[itemName];
            } else
            {
                return 0;
            }

           
        }



        public static void GainItem(string itemName, int amount)
        {
            var item = itemName.ToLower(System.Globalization.CultureInfo.InvariantCulture);

            if (!inventory.ContainsKey(item))
            {
                inventory.Add(item, amount);
                OnSlotChange?.Invoke();
            }
            else
            {
                inventory[item] += amount;
            }

            OnItemUpdated?.Invoke(item, inventory[item]);
        }

        public static void ConsumeItem(string itemName, int amount)
        {
            var item = itemName.ToLower(System.Globalization.CultureInfo.InvariantCulture);
            Debug.Assert(inventory.ContainsKey(item) && inventory[item] >= amount);

     
            inventory[item] -= amount;
            

            OnItemUpdated?.Invoke(item, inventory[item]);
        }

        public static void GainInventoryItem(string item)
        {
            if (inventorySlots.Contains(item)) return;

            var emptySlotIndex = inventorySlots.ToList().IndexOf(EMPTY_SLOT);
            if(emptySlotIndex == -1) return;

            inventorySlots[emptySlotIndex] = item;
            OnMainSlotUpdated?.Invoke();
            OnItemUpdated?.Invoke(item, 1);
        }

        public static void SwitchSlot(int swapAmount)
        {
            if (swapAmount < 0) swapAmount = inventorySlots.Length + swapAmount;
            nextMainSlotIndex = (nextMainSlotIndex + swapAmount) % inventorySlots.Length;
            OnSelectionChanged?.Invoke();
        }

        public static void SetSlot()
        {
            Debug.WriteLine("Switching to " + inventorySlots[nextMainSlotIndex]);
            currentMainSlotIndex = nextMainSlotIndex;
            OnMainSlotUpdated?.Invoke();
        }

        public static void Reset()
        {
            inventory = new Dictionary<string, int>();

            for (int i = 0; i < inventorySlots.Length; i++)
            {
                inventorySlots[i] = EMPTY_SLOT;
            }

            currentMainSlotIndex = 0;
            nextMainSlotIndex = 0;
            OnMainSlotUpdated?.Invoke();
            OnSlotChange?.Invoke();
        }


    }
}