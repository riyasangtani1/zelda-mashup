namespace NotAnotherClone
{
    public abstract class TransitionCommand : ICommand
    {
        protected abstract IStateable GameObject { get; }
        protected abstract IState.States StateToTransitionTo { get; }

        public virtual void UseCommand()
        {
            GameObject.CurrentState = GameObject.CurrentState.GetNextState(StateToTransitionTo);
        }
    }
}