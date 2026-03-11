using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class EnemyGoombaBlue : IEnemy
    {
        private double timeTillNextSwap;
        private const double SWAP_TIME = .3;
        private string BLUE_GOOMBA_STRING = "blueGoomba";

        public EnemyGoombaBlue(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, BLUE_GOOMBA_STRING);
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
            ChangeDirection(-DirectionFacing);
        }

    }

}