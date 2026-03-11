using Microsoft.Xna.Framework;

namespace NotAnotherClone
{

    public class ItemMagicWand : IItem
    {
        private readonly float TIME_TILL_DEATH = 1.8f;
        private ICollisionDetection collider;

        public ItemMagicWand(Game1 game, Vector2 startingPosition)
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
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("itemFirework")));
            var animator = new NonDirectionalAnimator(15, 5, SpriteFactory.Instance.GetSingleSprite("itemFirework"))
            {
                IsPlaying = true
            };
            AddComponent(animator);

            collider = new PlayerProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize("itemFirework"));
            AddComponent(collider);
            AddComponent(new ProjectileCollisionHandler(shouldDestroySelf: false));
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.WandSound);
        }

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            collider.CheckForCollisions();


        }
    }
}