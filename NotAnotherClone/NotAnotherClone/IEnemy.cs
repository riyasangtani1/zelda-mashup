using Microsoft.Xna.Framework;
using System;
namespace NotAnotherClone
{
    public abstract class IEnemy : GameObject, IDirectionable, IDamageable
    {
        private Vector2 directionFacing;

        public Vector2 DirectionFacing => directionFacing;

        public bool IsInvulnerable => false;

        public event Action<Vector2> OnDirectionChange;
        public event Action OnVulnerabilityChanged;

        protected void InitializeEnemy(Vector2 startingPosition, string spriteName)
        {
            SetStartingPosition(startingPosition);
            ChangeDirection(Directions.DOWN);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(spriteName)));
            AddComponent(new EnemyCollisionDetection(SpriteFactory.Instance.GetSpriteSize(spriteName)));
        }

        public void ChangeDirection(Vector2 direction)
        {
            directionFacing = direction;
            OnDirectionChange?.Invoke(direction);
        }

        public virtual void TakeDamage()
        {
            OnVulnerabilityChanged?.Invoke();
            DestroySelf();
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.PeachSound);
        }

        // Will tell the current state that a new update call was made so that it could act accordingly
        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);

            CurrentState.Update(gameTime);

            HandleAI(gameTime);
        }

        protected virtual void HandleAI(GameTime gameTime)
        {

        }
    }
}
