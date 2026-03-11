using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class Ink : IEnemyProjectile
    {
        private readonly float TIME_TILL_DEATH = 1.5f;
        private readonly Vector2 IMAGE_OFFSET = new Vector2(0, 18);
        private string INK_STRING = "ink";

        public Ink(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitalizeProjectile(startingPosition);


            CurrentState = new AliveForSetDuration(TIME_TILL_DEATH, DestroySelf);
            LoadContent();
        }

        protected void LoadContent()
        {
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(INK_STRING)));
            var animator = new NonDirectionalAnimator(25, 5, SpriteFactory.Instance.GetSingleSprite(INK_STRING))
            {
                IsPlaying = true
            };

            AddComponent(animator);
            AddComponent(new EnemyProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(INK_STRING)));
            AddComponent(new ProjectileCollisionHandler());
        }
    }
}



