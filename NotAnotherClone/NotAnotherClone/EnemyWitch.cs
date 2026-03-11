using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class EnemyWitch : IEnemy
    {
        private const int TICKS_PER_FRAME = 8;
        private const int TOTAL_FRAMES = 3;
        private double timeTillNextSwap;
        private const double SWAP_TIME = 1;
        private int directionIndex;
        private string WITCH_STRING = "peachWitch";
        private readonly Vector2[] directionsOrder = new Vector2[] { Vector2.UnitX, -Vector2.UnitX };

        public EnemyWitch(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, WITCH_STRING);

            AddComponent(new DirectionalMovement());

            CurrentState = new WalkState(this);

            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(WITCH_STRING))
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
            directionIndex++;
            directionIndex = directionIndex >= directionsOrder.Length ? 0 : directionIndex;
            ChangeDirection(directionsOrder[directionIndex]);
        }

    }

}