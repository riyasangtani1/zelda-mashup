using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;

namespace NotAnotherClone
{
    public class CollectablesDisplay : UIImageDisplayManager
    {
        private readonly Dictionary<string, CollectablePair> display = new Dictionary<string, CollectablePair>();

        private readonly string[] DISPLAY_VALUES = new string[]
        {
            "rupee",
            "key"
        };

        private const int TEXT_OFFSET = 30;
        private const int ROW_OFFSET = 40;
        private string TEXT_STRING = "x 0";
        private string X_STRING = "x ";

        private class CollectablePair
        {
            public UIImageDisplay display;
            public UITextDisplay text;
        }

        public CollectablesDisplay(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            for(int i = 0; i < DISPLAY_VALUES.Length; i++) 
            {
                var displayValue = DISPLAY_VALUES[i];

                ISprite itemImage = SpriteFactory.Instance.GetSingleSprite(displayValue);
                CollectablePair pair = new CollectablePair()
                {
                    display = new UIImageDisplay(game, DisplayOffset + new Vector2(0, i * ROW_OFFSET), itemImage, layer),
                    text = new UITextDisplay(game, displayOffset + new Vector2(TEXT_OFFSET, i * ROW_OFFSET), TEXT_STRING, Color.WhiteSmoke, layer)
                };

                display.Add(displayValue, pair);
            }

            InventoryTracker.OnItemUpdated += UpdateDisplay;
        }

        private void UpdateDisplay(string item, int count)
        {
            if(display.TryGetValue(item, out var pair))
            {
                pair.text.UpdateText(X_STRING + count);
            }
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            InventoryTracker.OnItemUpdated -= UpdateDisplay;
        }
    }
}
