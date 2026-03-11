using Microsoft.Xna.Framework;
using System;
using System.Reflection.Emit;

namespace NotAnotherClone
{
    public class UIImageDisplay : GameObject
    {
        private readonly SpriteRenderer spriteRenderer;

        public UIImageDisplay(Game1 game, Vector2 position, ISprite sprite, Layer layer)
        {
            Layer = layer;
            SubscribeToGameEvents(game);
            SetStartingPosition(position);

            spriteRenderer = new StaticSpriteRender(sprite);
            AddComponent(spriteRenderer);
        }

        public void UpdateSprite(string spriteName)
        {
            var sprite = SpriteFactory.Instance.GetSingleSprite(spriteName);
            spriteRenderer.SetSprite(sprite);
        }
    }
}
