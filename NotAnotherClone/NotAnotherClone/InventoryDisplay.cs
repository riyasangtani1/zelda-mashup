using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection.Emit;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NotAnotherClone
{
	public class InventoryDisplay : UIImageDisplayManager
    {
        private readonly UIImageDisplay[] ItemImages;
        private readonly UIImageDisplay MainItem;
        private readonly UIImageDisplay SlotSelection;
        private const string SLOT_SELECTION_IMAGE_FILE_NAME = "SlotHighlight";
        private const string INVENTORY_IMAGE_FILE_NAME = "inventoryDisplay";
        private const int SLOT_OFFSET_X = 30;
        private const int SLOT_START_Y = 55;
        private const int SLOT_START_X = 162;
        private const int TOTAL_SLOTS = 4;
        private const int MAIN_OFFSET_Y = 56;
        private const int MAIN_OFFSET_X = 80;
        private readonly Game1 Game;
        private readonly Layer layer;

        public static string ItemInSlot(int i) { return InventoryTracker.GetSlot(i); }

        public InventoryDisplay(Game1 game, Vector2 displayOffset, Layer layer)
		{
            SubscribeToGameEvents(game);
            SetStartingPosition(MainCamera.Self.Position + displayOffset);

            ItemImages = new UIImageDisplay[TOTAL_SLOTS];
            Game = game;
            this.layer = layer;
            InitalizeDisplay(game, displayOffset);

            var itemLayoutSprite = SpriteFactory.Instance.GetSingleSprite(INVENTORY_IMAGE_FILE_NAME);
            _ = new UIImageDisplay(game, displayOffset, itemLayoutSprite, layer);

            var mainItemSprite = SpriteFactory.Instance.GetSingleSprite(InventoryTracker.MainSlot);
            MainItem = new UIImageDisplay(Game, DisplayOffset + new Vector2(MAIN_OFFSET_X, MAIN_OFFSET_Y), mainItemSprite, layer);

            var slotSprite = SpriteFactory.Instance.GetSingleSprite(SLOT_SELECTION_IMAGE_FILE_NAME);
            SlotSelection = new UIImageDisplay(Game, DisplayOffset + new Vector2(SLOT_START_X, SLOT_START_Y), slotSprite, layer);

            CreateSlots();
            InventoryTracker.OnMainSlotUpdated += UpdateMain;
            InventoryTracker.OnSelectionChanged += SwapSlotSelection;
        }

        private void UpdateMain()
        {
            UpdateSlots();
            MainItem.UpdateSprite(InventoryTracker.MainSlot);

        }

        public void CreateSlots()
        {
            for(int i = 0; i < TOTAL_SLOTS; i++)
            {
                var itemSprite = SpriteFactory.Instance.GetSingleSprite(ItemInSlot(i));
                if (ItemImages[i] == null)
                {
                    var spawnOffset = new Vector2(SLOT_START_X + i * SLOT_OFFSET_X, SLOT_START_Y);
                    ItemImages[i] = new UIImageDisplay(Game, DisplayOffset + spawnOffset, itemSprite, layer);
                }
            }
        }

        public void UpdateSlots()
        {
            for (int i = 0; i < TOTAL_SLOTS; i++)
            {
                ItemImages[i].UpdateSprite(ItemInSlot(i));
            }
        }

        public void SwapSlotSelection()
        {
            Vector2 offset = new Vector2(SLOT_START_X + SLOT_OFFSET_X * InventoryTracker.MainSlotIndex, SLOT_START_Y);
            SlotSelection.MoveTo(offset + DisplayOffset);
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            InventoryTracker.OnMainSlotUpdated -= UpdateMain;
            InventoryTracker.OnSelectionChanged -= SwapSlotSelection;
        }
    }
}

