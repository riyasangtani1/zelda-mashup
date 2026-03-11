using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class EnemyCloudMonster : IEnemy
    {
        private const int TICKS_PER_FRAME = 20;
        private const int TOTAL_FRAMES = 2;
        private const double SWAP_TIME = 1;
        private readonly Game1 game;
        private string CLOUD_MONSTER_STRING = "cloudMonster";


        public EnemyCloudMonster(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, CLOUD_MONSTER_STRING);

            CurrentState = new IdleState(this);


            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(CLOUD_MONSTER_STRING))
            {
                IsPlaying = true
            };

            this.game = game;
            AddComponent(animator);
        }


        protected override void HandleAI(GameTime gameTime)
        {
            if (IsHidden) return;

        }

        private void SwapDirection()
        {
            ChangeDirection(-DirectionFacing);
        }



    }

}
