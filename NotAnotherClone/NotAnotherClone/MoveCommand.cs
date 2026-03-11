using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class MoveCommand : TransitionCommand, IReleaseable
    {
        private readonly ILink player;
        private readonly Vector2 direction;
        private readonly IdleCommand idleCommand;
        private static readonly List<MoveCommand> moveCommandQueue = new List<MoveCommand>();

        protected override IStateable GameObject => player;
        protected override IState.States StateToTransitionTo => IState.States.Walk;

        public MoveCommand(ILink player, Vector2 direction)
        {
            this.player = player;
            this.direction = direction;
            idleCommand = new IdleCommand(player);
            moveCommandQueue.Clear();
        }

        public override void UseCommand()
        {
            base.UseCommand();
            moveCommandQueue.Add(this);
            moveCommandQueue[^1].RestartCommand();
        }

        private void RestartCommand()
        {
            if (player.CurrentState.StateType == IState.States.Walk)
            {
                player.ChangeDirection(direction);
            }
        }

        public void OnRelease()
        {
            moveCommandQueue.Remove(this);
            if (moveCommandQueue.Count > 0)
            {
                moveCommandQueue[^1].RestartCommand();
            }
            else
            {
                idleCommand.UseCommand();
            }
        }
    }
}