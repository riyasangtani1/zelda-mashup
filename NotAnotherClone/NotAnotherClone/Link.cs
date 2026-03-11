using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{

    public class Link : ILink
    {
        private double invulnerabilityTimeRemaing;
        private const double INVULNERABILITY_DURATION = 1.25;
        private const float ATTACK_RANGE = 20;
        private const int MAX_HEALTH = 3;
        private const int STARTING_HEALTH = 3;
        private int currentHealth = STARTING_HEALTH;
        private Vector2 directionFacing;
        private bool isInvulnerable;
        private ICollisionDetection collider;
        private string PLAYER_MOVE_STRING = "playerMove";
  
        public override event Action<Vector2> OnDirectionChange;
        public override event Action OnVulnerabilityChanged;
        public override event Action OnHealthChanged;
        public override Vector2 DirectionFacing => directionFacing;
        public override bool IsInvulnerable { get => isInvulnerable; }

        public override int HealthRemaining => currentHealth;

        public override int MaxHealth => MAX_HEALTH;

        private Game1 myGame;


        // Creates a new link game object at the specified starting location
        public Link(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(startingPosition);
            directionFacing = Directions.DOWN;

            AddComponent(new DirectionalMovement());
            LoadContent();
            CurrentState = new IdleState(this);
            game.Player = this;
            myGame = game;
        }

        // Will go in and add the image related components
        private void LoadContent()
        {
            AddComponent(new LinkAnimator(this));

            collider = new PlayerCollisionDetection(SpriteFactory.Instance.GetSpriteSize(PLAYER_MOVE_STRING));
            collider.OnCollision += OnCollision;
            AddComponent(collider);
        }

        private void OnCollision(CollisionData data)
        {
            bool isAttacking = CurrentState.StateType.Equals(IState.States.Attack);
            if (data.Other is IEnemy && !(isAttacking && data.Direction == directionFacing))
            {
                TakeDamage();
            }
            else if (data.Other is IDoor)
            {
               if (!((IDoor)data.Other).IsLocked)
                {
                    var switchCommand = new GoToNextRoom(data.Direction, myGame);
                    switchCommand.UseCommand();
                } else
                {
                    if (InventoryTracker.GetItemCount("key") >= 1)
                    {
                        ((IDoor)data.Other).IsLocked = false;
                        InventoryTracker.ConsumeItem("key", 1);
                    }
                  
                    
                }
                    

               
            }
        }

        // Will tell the current state that a new update call was made so that it could act accordingly
        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            CurrentState.Update(gameTime);

            if (isInvulnerable)
            {
                invulnerabilityTimeRemaing -= gameTime.ElapsedGameTime.TotalSeconds;
                if (invulnerabilityTimeRemaing <= 0)
                {
                    isInvulnerable = false;
                    OnVulnerabilityChanged?.Invoke();
                }
            }
        }

        // Will allow others to point link towards a new direction
        public override void ChangeDirection(Vector2 newDirection)
        {
            directionFacing = newDirection;
            OnDirectionChange?.Invoke(newDirection);
        }

        // Will allow link to handle taking damage
        public override void TakeDamage()
        {
            if (isInvulnerable) return;
            isInvulnerable = true;
            invulnerabilityTimeRemaing = INVULNERABILITY_DURATION;
            CurrentState = CurrentState.GetNextState(IState.States.Damaged);
            OnVulnerabilityChanged?.Invoke();

            ChangeHealth(-1);
            if  (currentHealth>0)
            {
                SoundEffects.Instance.PlaySound(SoundEffects.Sounds.HitSound);
            }
            
        }

        public void HealDamage()
        {
            ChangeHealth(1);
        }

        public override void Attack()
        {
            var data = collider.CheckForCollisionsAt(Position + directionFacing * ATTACK_RANGE);
            if (data != null && data.Other is IDamageable damageable)
            {
                damageable.TakeDamage();
                
            }
        }

        public override void ChangeHealth(int deltaHealthChange)
        {
            currentHealth += deltaHealthChange;
            currentHealth = Math.Min(currentHealth, MaxHealth);
            if (currentHealth <= 0) HandleDeath();
            OnHealthChanged?.Invoke();
        }

        private void HandleDeath()
        {
            currentHealth = 0;
            SoundEffects.Instance.PlaySound((int)SoundEffects.Sounds.DeathSound);
            myGame.SwitchToDeathScreen();

        }
    }
}
