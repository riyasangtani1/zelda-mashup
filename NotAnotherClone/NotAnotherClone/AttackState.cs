using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class AttackState : CharacterStates
    {
        private const int NOT_YET_SET = -1;
        private readonly double attackTime = 0.5;
        private double startAttackTime = NOT_YET_SET;
        private readonly GameObject player;
        public override IState.States StateType => IState.States.Attack;

        public AttackState(GameObject player)
        {
            this.player = player;
        }

        protected override Dictionary<IState.States, CharacterStates> StateTransitions => new Dictionary<IState.States, CharacterStates>()
        {
            {IState.States.Damaged, new DamagedState(player)}
        };

        public override void Update(GameTime gameTime)
        {
            if (startAttackTime == NOT_YET_SET)
            {
                startAttackTime = gameTime.TotalGameTime.TotalSeconds;
            }
            if (gameTime.TotalGameTime.TotalSeconds - startAttackTime > attackTime)
            {
                player.CurrentState = new IdleState(player);
            }
            if (player.TryGetComponent(out MovementBase movement))
            {
                movement.SetSpeed(0);
            }
        }
    }
}
