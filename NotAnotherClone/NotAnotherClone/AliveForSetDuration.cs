using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace NotAnotherClone
{
    /*
     * May switch these to componenents instead of states, not sure yet...
     */
    public class AliveForSetDuration : ItemState
    {
        public override IState.States StateType => IState.States.AliveTillDeath;

        protected override Dictionary<IState.States, ItemState> StateTransitions => new Dictionary<IState.States, ItemState>();

        private const int NOT_YET_SET = -1;
        private readonly double durationTillDeath;
        private double timeSinceCreation = NOT_YET_SET;
        private readonly Action onDeath;

        public AliveForSetDuration(double durationTillDeath, Action onDeath)
        {
            this.durationTillDeath = durationTillDeath;
            this.onDeath = onDeath;
        }

        public override void Update(GameTime gameTime)
        {
            if (timeSinceCreation == NOT_YET_SET)
            {
                timeSinceCreation = gameTime.TotalGameTime.TotalSeconds;
                return;
            }

            if (gameTime.TotalGameTime.TotalSeconds - timeSinceCreation > durationTillDeath)
            {
                onDeath?.Invoke();
            }
        }
    }
}