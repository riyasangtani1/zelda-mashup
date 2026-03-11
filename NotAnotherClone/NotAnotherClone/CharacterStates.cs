using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public abstract class CharacterStates : IState
    {
        protected abstract Dictionary<IState.States, CharacterStates> StateTransitions { get; }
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