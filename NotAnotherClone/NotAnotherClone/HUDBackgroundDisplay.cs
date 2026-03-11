using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class HUDBackgroundDisplay : UIImageDisplayManager
    {
        private const string BACKGROUND_IMAGE_NAME = "hudBackground";

        public HUDBackgroundDisplay(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            var backgroundImage = SpriteFactory.Instance.GetSingleSprite(BACKGROUND_IMAGE_NAME);
            _ = new UIImageDisplay(game, displayOffset, backgroundImage, layer);
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
        }
    }
}
