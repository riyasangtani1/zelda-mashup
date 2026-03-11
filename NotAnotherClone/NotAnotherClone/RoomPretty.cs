using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class RoomPretty : IRoom
    {
        public RoomPretty(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(startingPosition);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("roomPretty2")));
        }



        // Will tell the current state that a new update call was made so that it could act accordingly
        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
        }

    }

}
