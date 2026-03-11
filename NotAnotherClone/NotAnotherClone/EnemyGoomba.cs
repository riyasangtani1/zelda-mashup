using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class EnemyGoomba : IEnemy
    {
        private double timeTillNextSwap;
        private const double SWAP_TIME = 1;
        private int directionIndex;
        private string GOOMBA_STRING = "goomba2";
        private readonly Vector2[] directionsOrder = new Vector2[] { Vector2.UnitX, -Vector2.UnitX };

        public EnemyGoomba(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, GOOMBA_STRING);

            ChangeDirection(directionsOrder[directionIndex]);

            AddComponent(new DirectionalMovement());
            CurrentState = new WalkState(this);
            timeTillNextSwap = SWAP_TIME;
        }

        protected override void HandleAI(GameTime gameTime)
        {
            if (IsHidden) return;

            if (timeTillNextSwap < 0)
            {
                timeTillNextSwap = SWAP_TIME;
                SwapDirection();
            }
            else
            {
                timeTillNextSwap -= gameTime.ElapsedGameTime.TotalSeconds;
            }
        }

        private void SwapDirection()
        {
            directionIndex++;
            directionIndex = directionIndex >= directionsOrder.Length ? 0 : directionIndex;
            ChangeDirection(directionsOrder[directionIndex]);
        }
    }

}