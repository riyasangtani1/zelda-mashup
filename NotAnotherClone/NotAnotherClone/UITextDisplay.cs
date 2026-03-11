using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class UITextDisplay : GameObject
    {
        private readonly TextHandler textHandler;
        private string text;

        public UITextDisplay(Game1 game, Vector2 position, string text, Color color, Layer layer)
        {
            Layer = layer;
            SubscribeToGameEvents(game);
            SetStartingPosition(position);

            textHandler = SpriteFactory.Instance.GetTextHandler();
            textHandler.ChangeColor(color);
            this.text = text;
        }

        protected override void OnDraw()
        {
            base.OnDraw();
            textHandler.DisplayText(text, Position);
        }

        public void UpdateText(string newText)
        {
            text = newText;
        }
    }
}
