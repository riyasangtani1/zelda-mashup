using Microsoft.Xna.Framework;

namespace NotAnotherClone
{

    public class ItemStar : IItem
    {
        private readonly float TIME_TILL_DEATH = 1.8f;
        private ICollisionDetection collider;
        private readonly int FRAME_COUNT = 12;
        private readonly int FRAME_RATE = 14;

        private string STAR_STRING = "itemStarRainbow";
        public ItemStar(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);

     
            CurrentState = new AliveForSetDuration(TIME_TILL_DEATH, DestroySelf);

            var movement = new DirectionalMovement();
            movement.SetSpeed(200);
            AddComponent(movement);

            LoadContent();
        }

        protected void LoadContent()
        {
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(STAR_STRING)));
            var animator = new NonDirectionalAnimator(FRAME_COUNT, FRAME_RATE, SpriteFactory.Instance.GetSingleSprite(STAR_STRING))
            {
                IsPlaying = true
            };
            AddComponent(animator);

            collider = new PlayerProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(STAR_STRING));
            AddComponent(collider);
            AddComponent(new ProjectileCollisionHandler(shouldDestroySelf: false));
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.StarSound);
        }

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            collider.CheckForCollisions();
            
            
        }
    }
}