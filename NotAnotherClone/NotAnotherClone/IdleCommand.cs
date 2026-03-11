namespace NotAnotherClone
{
    public class IdleCommand : TransitionCommand
    {
        private readonly ILink player;

        protected override IStateable GameObject => player;

        protected override IState.States StateToTransitionTo => IState.States.Idle;

        public IdleCommand(ILink player)
        {
            this.player = player;
        }
    }
}