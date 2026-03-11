using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class ItemTriforce : ICollectableItem
    {
        private const string itemName = "triforce";
        Game1 game;

        public ItemTriforce(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeCollectable(startingPosition, itemName);
            this.game = game;
        }

        protected override void OnPickup()
        {
            base.OnPickup();
            game.SwitchToWinScreen();
        }
    }
}