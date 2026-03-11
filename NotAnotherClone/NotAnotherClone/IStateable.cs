using System;

namespace NotAnotherClone
{
    public interface IStateable
    {
        public event Action<IState> OnStateUpdate;
        public IState CurrentState { get; set; }
    }
}