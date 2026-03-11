using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class EnemyPlant : IEnemy
    {
        private const int TICKS_PER_FRAME = 15;
        private const int TOTAL_FRAMES = 2;
        private double timeTillNextSwap;
        private const double SWAP_TIME = 1;
        private string PLANT_STRING = "plant";

        public EnemyPlant(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, PLANT_STRING);

            AddComponent(new DirectionalMovement());

            CurrentState = new WalkState(this);

            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(PLANT_STRING))
            {
                IsPlaying = true
            };
            AddComponent(animator);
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