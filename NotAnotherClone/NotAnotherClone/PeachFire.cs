using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class PeachFire : IEnemyProjectile
    {
        private readonly float TIME_TILL_DEATH = 2f;
        private readonly int MOVE_SPEED = 100;
        private readonly Vector2 IMAGE_OFFSET = new Vector2(0, 18);
        private string PEACH_FIRE_STRING = "peachFire2";
        private const int FRAMERATE = 15;
        private const int TOTALFRAMES = 2;

        public PeachFire(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeProjectile(startingPosition + IMAGE_OFFSET);

            var movement = new DirectionalMovement();
            movement.SetSpeed(MOVE_SPEED);
            AddComponent(movement);

            CurrentState = new AliveForSetDuration(TIME_TILL_DEATH, DestroySelf);
            LoadContent();
        }

        protected void LoadContent()
        {
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(PEACH_FIRE_STRING)));

            var animator = new NonDirectionalAnimator(FRAMERATE, TOTALFRAMES, SpriteFactory.Instance.GetSingleSprite(PEACH_FIRE_STRING))
            {
                IsPlaying = true
            };

            AddComponent(animator);

            AddComponent(new EnemyProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(PEACH_FIRE_STRING)));
            AddComponent(new ProjectileCollisionHandler());
        }
    }
}

