using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class Block : GameObject
    {
        public enum BlockOptions
        {
            Blank,
            Brick,
            Cloud,
            Mystery,
            Stone,
            Transparent
        }

        private static readonly Dictionary<BlockOptions, string> conversionTable = new()
        {
            {BlockOptions.Blank, "blankBlock2"},
            {BlockOptions.Brick, "brickBlock"},
            {BlockOptions.Cloud, "cloudBlock3"},
            {BlockOptions.Mystery, "mysteryBlock2"},
            {BlockOptions.Stone, "stoneBlock"},
            {BlockOptions.Transparent, "transBlock"},
        };

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
        }

        public Block(Game1 game, Vector2 startingPosition, BlockOptions blockOption)
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(startingPosition);
            string spriteName = conversionTable[blockOption];

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(spriteName)));
            AddComponent(new StaticCollisionDetection(SpriteFactory.Instance.GetSpriteSize(spriteName)));
        }
    }
}
