using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class TitleScreenDisplay : UIImageDisplayManager
    {
        private const string TITLE_SCREEN_IMAGE_NAME = "TitleScreen";

        public TitleScreenDisplay(Game1 game, Layer layer)
        {
            InitalizeDisplay(game, Vector2.Zero);
            ISprite titleScreenSprite = SpriteFactory.Instance.GetSingleSprite(TITLE_SCREEN_IMAGE_NAME);
            _ = new UIImageDisplay(game, Vector2.Zero, titleScreenSprite, layer);
        }
    }
}
