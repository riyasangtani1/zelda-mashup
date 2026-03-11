using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace NotAnotherClone
{
    public class Sprite : ISprite
    {
        private readonly SpriteData spriteData;
        private readonly Texture2D sprite;
        private readonly SpriteBatch spriteBatch;

        public Sprite(Texture2D texture, SpriteBatch spriteBatch, SpriteData data)
        {
            spriteData = data;
            sprite = texture;
            this.spriteBatch = spriteBatch;
        }

        public void Draw(Vector2 position, int index = 0)
        {
            int positionWidth = (int)MathF.Round(spriteData.width / spriteData.pixelsPerUnit);
            int positionHeight = (int)MathF.Round(spriteData.height / spriteData.pixelsPerUnit);

            Rectangle positionRectangle = new Rectangle((int)position.X, (int)position.Y, positionWidth, positionHeight);

            int spriteX = spriteData.padding / 2 + spriteData.padding * index + spriteData.width * index + spriteData.startWidth;
            int spriteY = spriteData.padding / 2 + spriteData.padding * index + spriteData.startHeight;
            Rectangle spriteRectangle = new Rectangle(spriteX, spriteY, spriteData.width, spriteData.height);

            spriteBatch.Draw(sprite, positionRectangle, spriteRectangle, Color.White);
        }
    }
}
