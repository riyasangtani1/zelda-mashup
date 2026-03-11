using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public abstract class UIImageDisplayManager : GameObject
    {
        private Vector2 offset;
        protected Vector2 DisplayOffset => offset;

        protected void InitalizeDisplay(Game1 game, Vector2 offset)
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(MainCamera.Self.Position + offset);

            this.offset = offset;

        }

        public override void DestroySelf()
        {
            base.DestroySelf();

        }
    }
}
