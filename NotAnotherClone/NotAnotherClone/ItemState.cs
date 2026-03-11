using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    /* ItemState Class: methods will add functionalities to the items and allows
     * them to be switched
     * created by Maguire
     * AliveForSetDurations allows the fire Item to have the capability to go out
     * BoomerangMoveState gives the boomerang its movement related functionality
     */
    public abstract class ItemState : IState
    {
        protected abstract Dictionary<IState.States, ItemState> StateTransitions { get; }
        public abstract IState.States StateType { get; }

        public abstract void Update(GameTime gameTime);
        public IState GetNextState(IState.States state)
        {
            return StateTransitions.ContainsKey(state) ? StateTransitions[state] : this;
        }

        public virtual void OnStart()
        {
        }

        public virtual void OnEnd()
        {
        }
    }
}