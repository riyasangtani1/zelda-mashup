using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class IdleState : CharacterStates
    {
        private readonly GameObject player;

        public IdleState(GameObject player)
        {
            this.player = player;
        }

        public override IState.States StateType => IState.States.Idle;

        protected override Dictionary<IState.States, CharacterStates> StateTransitions => new Dictionary<IState.States, CharacterStates>()
        {
            {IState.States.Walk, new WalkState(player)},
            {IState.States.Attack, new AttackState(player)},
            {IState.States.Damaged, new DamagedState(player)}
        };

        public override void Update(GameTime gameTime)
        {
            if (player.TryGetComponent(out MovementBase movement))
            {
                movement.SetSpeed(0);
            }
        }
    }
}