using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class ItemHeart : ICollectableItem
    {
        private Game1 game;
        private string HEART_STRING = "Heart";

        public ItemHeart(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeCollectable(startingPosition, HEART_STRING);
            this.game = game;
        }

        protected override void OnPickup()
        {
            base.OnPickup();
            game.Player.ChangeHealth(1);
        }
    }
    
    public class ItemKey : ICollectableItem
    {
        private const string itemName = "key";

        public ItemKey(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeCollectable(startingPosition, itemName);
        }

        protected override void OnPickup()
        {
            base.OnPickup();
            InventoryTracker.GainItem(itemName, 1);
        }
    }
}