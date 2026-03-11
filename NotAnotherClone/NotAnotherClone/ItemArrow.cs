using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    /* Class for the arrow item
     * Created by Maguire with directional capabilities
     */
    public class ItemArrow : IItem
    {

        private readonly float USE_DURATION = 0.5f;
        private string ARROW_STRING = "ItemArrow";
        private const int SPEED = 200;

        // Will allow others to see what direction (North, West, East, South) that ItemArrow is facing

        // Creates a new ItemArrow game object at the specified starting location
        public ItemArrow(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);

            //Adds directional component to arrow and sets it up for movement
            CurrentState = new AliveForSetDuration(USE_DURATION, DestroySelf);
            var movement = new DirectionalMovement();
            movement.SetSpeed(SPEED);
            AddComponent(movement);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(ARROW_STRING)));
            AddComponent(new PlayerProjectileCollisionDetection(SpriteFactory.Instance.GetSpriteSize(ARROW_STRING)));
            AddComponent(new ProjectileCollisionHandler());
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.ArrowSound);
        }



    }
}

