using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    /* Class for the fire item
     * Created by Maguire with animation and directional capabilities
     */
    public class ItemFire : IItem
    {
        private readonly float TIME_TILL_DEATH = 2f;
        private ICollisionDetection collider;
        private string FIRE_STRING = "itemFire";
        private const int FRAMERATE = 15;
        private const int TOTALFRAMES = 2;

        // Creates a new ItemFire game object at the specified starting location
        public ItemFire(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);

            //uses AliveForSetDuration so that fire eventually goes out
            CurrentState = new AliveForSetDuration(TIME_TILL_DEATH, DestroySelf);

            var movement = new DirectionalMovement();
            movement.SetSpeed(200);
            AddComponent(movement);

            LoadContent();
        }

        // Will go in and add the image related components
        protected void LoadContent()
        {
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(FIRE_STRING)));
            var animator = new NonDirectionalAnimator(FRAMERATE, TOTALFRAMES, SpriteFactory.Instance.GetSingleSprite(FIRE_STRING))
            {
                IsPlaying = true
            };
            AddComponent(animator);

            collider = new PlayerProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(FIRE_STRING));
            AddComponent(collider);
            AddComponent(new ProjectileCollisionHandler(shouldDestroySelf: false));
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.FireSound);
        }

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            collider.CheckForCollisions();
        }
    }
}

