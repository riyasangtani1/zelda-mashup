using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;

namespace NotAnotherClone
{
    public class DamagedState : CharacterStates
    {
        private const int KNOCKBACK_SPEED = -150;
        private const int NOT_YET_SET = -1;
        private double startTime = NOT_YET_SET;
        private readonly double DURATION = 0.25;
        private readonly GameObject entity;
        private string EXIT = "exit";
        private const int ZERO = 0;

        public override IState.States StateType => IState.States.Damaged;

        protected override Dictionary<IState.States, CharacterStates> StateTransitions => new Dictionary<IState.States, CharacterStates>();

        public DamagedState(GameObject entity)
        {
            this.entity = entity;
        }

        public override void OnStart()
        {
            base.OnStart();

            if (entity.TryGetComponent(out MovementBase movement))
            {
                movement.SetSpeed(KNOCKBACK_SPEED);
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (startTime == NOT_YET_SET)
            {
                startTime = gameTime.TotalGameTime.TotalSeconds;
            }
            if (gameTime.TotalGameTime.TotalSeconds - startTime > DURATION)
            {
                entity.CurrentState = new IdleState(entity);
            }
        }

        public override void OnEnd()
        {
            base.OnEnd();

            Debug.WriteLine(EXIT);

            if (entity.TryGetComponent(out MovementBase movement))
            {
                movement.SetSpeed(ZERO);
            }
        }
    }
}