using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Emit;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NotAnotherClone
{
    public class ItemLayout : UIImageDisplayManager
    {
        private readonly UIImageDisplay MainSlotDisplay;

        public static string GetMainSlotImage() => InventoryTracker.MainSlot;

        private const string ITEMLAYOUT_IMAGE_FILE_NAME = "ItemLayoutDisplay";

        private const int ITEM_A_OFFSET_Y = 5;
        private const int ITEM_A_IMAGE_OFFSET_X = 5;

        public ItemLayout(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            var itemLayoutSprite = SpriteFactory.Instance.GetSingleSprite(ITEMLAYOUT_IMAGE_FILE_NAME);
            _ = new UIImageDisplay(game, displayOffset, itemLayoutSprite, layer);

            var mainSlotSprite = SpriteFactory.Instance.GetSingleSprite(GetMainSlotImage());
            MainSlotDisplay = new UIImageDisplay(game, DisplayOffset + new Vector2(ITEM_A_IMAGE_OFFSET_X, ITEM_A_OFFSET_Y), mainSlotSprite, layer);

            InventoryTracker.OnMainSlotUpdated += UpdateSlots;
        }

        private void UpdateSlots()
        {
            MainSlotDisplay.UpdateSprite(GetMainSlotImage());
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            InventoryTracker.OnMainSlotUpdated -= UpdateSlots;
        }
    }
}


