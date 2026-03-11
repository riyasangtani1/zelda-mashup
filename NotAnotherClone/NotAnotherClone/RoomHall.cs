using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class RoomHall : IRoom
    {
        private string ROOM_HALL_STRING = "roomPretty2";
        public RoomHall(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(startingPosition);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(ROOM_HALL_STRING)));
        }



        // Will tell the current state that a new update call was made so that it could act accordingly
        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
        }

    }

}
