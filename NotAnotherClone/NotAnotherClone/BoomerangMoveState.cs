using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class BoomerangMoveState : ItemState
    {
        public override IState.States StateType => IState.States.Boomerang;

        protected override Dictionary<IState.States, ItemState> StateTransitions => new Dictionary<IState.States, ItemState>();

        private const int NOT_YET_SET = -1;
        private readonly double durationTillDeath;
        private double timeSinceCreation = -1;
        private const int DIVISOR = 2;
        private readonly Action onDeath;
        private readonly IItem gameObject;
        private bool hasBeenFlipped;

        public BoomerangMoveState(double durationTillDeath, IItem item, Action onDeath)
        {
            this.durationTillDeath = durationTillDeath;
            this.onDeath = onDeath;
            this.gameObject = item;
        }

        public override void Update(GameTime gameTime)
        {
            if (timeSinceCreation == NOT_YET_SET)
            {
                timeSinceCreation = gameTime.TotalGameTime.TotalSeconds;
                return;
            }

            double timeElapsed = gameTime.TotalGameTime.TotalSeconds - timeSinceCreation;

            if (timeElapsed > durationTillDeath)
            {
                onDeath?.Invoke();
            }
            else if (timeElapsed > durationTillDeath / DIVISOR && !hasBeenFlipped)
            {
                hasBeenFlipped = true;
                gameObject.ChangeDirection(-gameObject.DirectionFacing);
            }
        }
    }
}