using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public abstract class IEnemyProjectile : GameObject, IDirectionable
    {
        private Vector2 directionFacing;
        public Vector2 DirectionFacing => directionFacing;

        public event Action<Vector2> OnDirectionChange;

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            CurrentState.Update(gameTime);
        }

        public void ChangeDirection(Vector2 newDirection)
        {
            directionFacing = newDirection;
            OnDirectionChange?.Invoke(newDirection);
        }

        protected void InitalizeProjectile(Vector2 startingPosition)
        {
            SetStartingPosition(startingPosition);
            directionFacing = Directions.DOWN;

        }
    }
}

