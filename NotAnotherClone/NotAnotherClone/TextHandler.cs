using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace NotAnotherClone
{
    public class TextHandler
    {
        private readonly SpriteFont font;
        private readonly SpriteBatch spriteBatch;
        private Color color = Color.White;
        private string ARIEL_FONT = "Ariel";

        public TextHandler(ContentManager content, SpriteBatch spriteBatch)
        {
            font = content.Load<SpriteFont>(ARIEL_FONT);
            this.spriteBatch = spriteBatch;
        }

        public void DisplayText(string text, Vector2 position)
        {
            spriteBatch.DrawString(font, text, position, color);
        }

        public void ChangeColor(Color color)
        {
            this.color = color;
        }
    }
}