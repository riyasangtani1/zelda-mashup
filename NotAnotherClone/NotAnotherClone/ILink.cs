using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public abstract class ILink : GameObject, IDirectionable, IDamageable, IHealth
    {
        public abstract Vector2 DirectionFacing { get; }
        public abstract bool IsInvulnerable { get; }
        public abstract int HealthRemaining { get; }
        public abstract int MaxHealth { get; }

        public abstract event Action<Vector2> OnDirectionChange;
        public abstract event Action OnVulnerabilityChanged;
        public abstract event Action OnHealthChanged;

        public abstract void Attack();
        public abstract void TakeDamage();
        public abstract void ChangeDirection(Vector2 newDirection);
        public abstract void ChangeHealth(int deltaHealthChange);
    }
}
