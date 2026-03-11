


using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class EnemyGoombaGray : IEnemy
    {
        private const int TICKS_PER_FRAME = 20;
        private const int TOTAL_FRAMES = 2;
        private const double SWAP_TIME = 1;
        private string GRAY_GOOMBA_STRING = "grayGoomba";
        private readonly Game1 game;

        public EnemyGoombaGray(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, GRAY_GOOMBA_STRING);

            CurrentState = new IdleState(this);


            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(GRAY_GOOMBA_STRING))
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




    }

}