using System;

namespace NotAnotherClone
{
    public interface IDamageable
    {
        // This is an in progress name...not the biggest fan yet but it gets the job done
        public event Action OnVulnerabilityChanged;
        public bool IsInvulnerable { get; }

        public void TakeDamage();
    }
}
