using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class BowserFire : IEnemyProjectile
    {
        private readonly float TIME_TILL_DEATH = 2f;
        private readonly int MOVE_SPEED = 100;
        private readonly Vector2 IMAGE_OFFSET = new Vector2(0, 18);
        private readonly string BOWSER_IMAGE = "BowserFire";

        public BowserFire(Game1 game, Vector2 startingPosition)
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
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(BOWSER_IMAGE)));

            var animator = new NonDirectionalAnimator(15, 2, SpriteFactory.Instance.GetSingleSprite(BOWSER_IMAGE))
            {
                IsPlaying = true
            };

            AddComponent(animator);

            AddComponent(new EnemyProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(BOWSER_IMAGE)));
            AddComponent(new ProjectileCollisionHandler());
        }
    }
}

