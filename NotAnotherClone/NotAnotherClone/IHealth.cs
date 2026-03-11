using System;

namespace NotAnotherClone
{
    public interface IHealth
    {
        public event Action OnHealthChanged;
        public int HealthRemaining { get; }
        public int MaxHealth { get; }

        public void ChangeHealth(int deltaHealthChange);
    }
}
