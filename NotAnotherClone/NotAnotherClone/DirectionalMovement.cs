using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class DirectionalMovement : MovementBase
    {
        private Vector2 moveDirection = new Vector2(1, 0);
        private GameObject gameObject;

        public override void Initalize(GameObject gameObject)
        {
            this.gameObject = gameObject;

            if (gameObject is IDirectionable directionable)
            {
                directionable.OnDirectionChange += OnDirectionChange;
                moveDirection = directionable.DirectionFacing;
            }
        }

        private void OnDirectionChange(Vector2 newDirection)
        {
            moveDirection = newDirection;
        }

        public override void OnUpdate(GameTime gameTime)
        {

            Vector2 position = gameObject.Position;

            Vector2 newPosition = position + moveDirection * gameTime.ElapsedGameTime.Ticks / (float)TimeSpan.TicksPerSecond * MoveSpeed;

            bool collisionFound = false;

            if (gameObject.TryGetComponent(out ICollisionDetection collider))
            {
                collisionFound = collider.CheckForCollisionsAt(newPosition) != null;
            }

            if (!collisionFound)
            {
                gameObject.MoveTo(new Vector2(newPosition.X, newPosition.Y));
            }
        }

        public override void OnDestroy()
        {
            if (gameObject is IDirectionable directionable)
            {
                directionable.OnDirectionChange -= OnDirectionChange;
            }
        }
    }
}