using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class EnemyPeach : IEnemy
    {
        private const int TICKS_PER_FRAME = 20;
        private const int TOTAL_FRAMES = 2;
        private const double MIN_ATTACK_TIME = 1.0;
        private const double MAX_ATTACK_TIME = 1.5;
        private const int FIREBALL_POSITION_OFFSET = 50;
        private const int SECONDS_TO_MILISECONDS = 1000;
        private string EVIL_PEACH_STRING = "evilPeach";
        private readonly Game1 game;

        private double timeTillNextAttack;

        public EnemyPeach(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeEnemy(startingPosition, EVIL_PEACH_STRING);

            CurrentState = new IdleState(this);

            var animator = new NonDirectionalAnimator(TICKS_PER_FRAME, TOTAL_FRAMES, SpriteFactory.Instance.GetSingleSprite(EVIL_PEACH_STRING))
            {
                IsPlaying = true
            };

            this.game = game;
            AddComponent(animator);
            GenerateNewAttackTimer();
        }

        private void GenerateNewAttackTimer()
        {
            var temp = new Random();
            timeTillNextAttack = temp.NextDouble() * MAX_ATTACK_TIME + MIN_ATTACK_TIME;
            timeTillNextAttack *= SECONDS_TO_MILISECONDS;
        }

        protected override void HandleAI(GameTime gameTime)
        {
            if (IsHidden) return;

            timeTillNextAttack -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if (timeTillNextAttack < 0)
            {
                var fire = new PeachFire(game, Position + FIREBALL_POSITION_OFFSET * DirectionFacing);
                fire.ChangeDirection(DirectionFacing);
                GenerateNewAttackTimer();
            }
        }




    }

}