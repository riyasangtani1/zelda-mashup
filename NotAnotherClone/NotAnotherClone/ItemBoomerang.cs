using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    /* Class for the boomerang item
     * Created by Maguire with directional capabilities
     */
    public class ItemBoomerang : IItem
    {
        private const int MOVE_SPEED = 400;
        private readonly float travelTime = 0.8f;
        private static int totalBoomerangs; // This is to prevent the player from using more then one boomerang
        private string BOOMERANG_STRING = "itemBoomerang";
        private const int FRAMERATE = 5;
        private const int TOTALFRAMES = 4;

        // Will notify listners that ItemBoomerang has changed direction

        // Will allow others to see what direction (North, West, East, South) that ItemBoomerang is facing

        // Creates a new ItemBoomerang game object at the specified starting location
        public ItemBoomerang(Game1 game, Vector2 startingPosition)
        {
            totalBoomerangs++;
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);

            //Adds directional component to boomerang and sets it up for movement
            var movement = new DirectionalMovement();
            movement.SetSpeed(MOVE_SPEED);
            AddComponent(movement);
            CurrentState = new BoomerangMoveState(travelTime, this, DestroySelf);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(BOOMERANG_STRING)));
            var animator = new NonDirectionalAnimator(FRAMERATE, TOTALFRAMES, SpriteFactory.Instance.GetSingleSprite(BOOMERANG_STRING))
            {
                IsPlaying = true
            };
            AddComponent(animator);
            AddComponent(new PlayerProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(BOOMERANG_STRING)));
            AddComponent(new ProjectileCollisionHandler());

            if (totalBoomerangs > 1)
            {
                DestroySelf();
            }

            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.BoomerangSound);
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            totalBoomerangs--;
        }
    }
}

