using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;

namespace NotAnotherClone
{
    public class WalkState : CharacterStates
    {
        private const int MOVE_SPEED = 200;
        private readonly GameObject player;
        public override IState.States StateType => IState.States.Walk;

        public WalkState(GameObject player)
        {
            this.player = player;
        }

        protected override Dictionary<IState.States, CharacterStates> StateTransitions => new Dictionary<IState.States, CharacterStates>()
        {
            {IState.States.Idle, new IdleState(player)},
            {IState.States.Damaged, new DamagedState(player)}
        };

        public override void Update(GameTime gameTime)
        {
            if (player.TryGetComponent(out MovementBase movement))
            {
                movement.SetSpeed(player.IsHidden ? 0 : MOVE_SPEED);
            }
        }
    }
}