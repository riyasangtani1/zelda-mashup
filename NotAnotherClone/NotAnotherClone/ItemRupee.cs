using Microsoft.Xna.Framework;
using System.Diagnostics;

namespace NotAnotherClone
{
    public class ItemRupee : ICollectableItem
    {
        private const string itemName = "rupee";
        static int rupeeCount;
        Game1 game;

        public ItemRupee(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeCollectable(startingPosition, itemName);
            rupeeCount++;
            this.game = game;
        }

        protected override void OnPickup()
        {
            base.OnPickup();
            InventoryTracker.GainItem(itemName, 1);
            Debug.WriteLine(rupeeCount);
            if (rupeeCount <= 1)
            {
                game.SwitchToWinScreen();
            }
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            rupeeCount--;
        }
    }
}