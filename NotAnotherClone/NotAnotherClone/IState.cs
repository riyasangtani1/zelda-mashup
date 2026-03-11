using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public interface IState
    {
        public enum States
        {
            Idle,
            Walk,
            Attack,
            AliveTillDeath,
            Boomerang,
            Damaged
        }

        public States StateType { get; }
        public void OnStart();
        public void Update(GameTime gameTime);
        public void OnEnd();
        public IState GetNextState(States state);
    }
}