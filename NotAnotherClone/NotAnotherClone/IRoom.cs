using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NotAnotherClone
{
    public abstract class IRooms : GameObject
    {
        private SpriteRenderer backgroundRenderer;

        public void Initialize()
        {
            backgroundRenderer = new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("backroom"));
            AddComponent(backgroundRenderer);
        }

        public void DrawBackground()
        {
            backgroundRenderer.OnDraw();
        }
    }
}
