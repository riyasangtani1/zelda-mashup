using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{


    /*
     * Interface for items
     */
    public abstract class IItem : GameObject, IDirectionable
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

        protected virtual void InitializeItem(Vector2 itemLocation)
        {
            SetStartingPosition(itemLocation);
            directionFacing = Directions.DOWN;
            CurrentState = new IdleState(this);
        }
    }
}
