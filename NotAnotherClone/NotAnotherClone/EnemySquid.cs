using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class EnemySquid : IEnemy
    {
        private const int TICKS_PER_FRAME = 20;
        private const int TOTAL_FRAMES = 2;
        private const double MIN_ATTACK_TIME = 2.0;
        private const double MAX_ATTACK_TIME = 9.0;
        private const int SECONDS_TO_MILISECONDS = 1000;
        private const int OFFSET_X = -75;
        private const int OFFSET_Y =25;
        private string SQUID_STRING = "squidEnemy";
        private readonly Game1 game;

        private double timeTillNextAttack;
        private Vector2 inkPosition;

        public EnemySquid(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, SQUID_STRING);

            CurrentState = new IdleState(this);

            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(SQUID_STRING))
            {
                IsPlaying = true
            };
            inkPosition= new Vector2(startingPosition.X + OFFSET_X, startingPosition.Y + OFFSET_Y);
            this.game = game;
            AddComponent(animator);
            GenerateNewAttackTimer();
        }

        private void GenerateNewAttackTimer()
        {
            var temp = new Random();
            timeTillNextAttack = Math.Max(temp.NextDouble() * MAX_ATTACK_TIME, MIN_ATTACK_TIME) ;
            timeTillNextAttack *= SECONDS_TO_MILISECONDS;
        }

        protected override void HandleAI(GameTime gameTime)
        {
            if (IsHidden) return;

            timeTillNextAttack -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if (timeTillNextAttack < 0)
            {
                var ink = new Ink(game, inkPosition);
                GenerateNewAttackTimer();
            }
        }


    }

}

