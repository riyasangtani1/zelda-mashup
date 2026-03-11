namespace NotAnotherClone
{
    public class LinkAttackCommand : TransitionCommand
    {
        private readonly ILink player;
        protected override IStateable GameObject => player;
        protected override IState.States StateToTransitionTo => IState.States.Attack;

        public LinkAttackCommand(ILink player)
        {
            this.player = player;
        }

        public override void UseCommand()
        {
            base.UseCommand();
            player.Attack();
        }
    }
}