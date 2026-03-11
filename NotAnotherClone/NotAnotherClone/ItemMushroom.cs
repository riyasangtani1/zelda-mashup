using System;
using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    /* Mushroom class created by Maguire */
    public class ItemMushroom : IItem
    {
        private Game1 game;
        public ItemMushroom(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("itemMushroom")));
            this.game = game;
        }
    }
}