using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class ProjectileCollisionHandler : IComponent
    {
        private GameObject self;
        private ICollisionDetection collisionDetection;
        private bool shouldDestroySelf;

        public ProjectileCollisionHandler(bool shouldDestroySelf = true)
        {
            this.shouldDestroySelf = shouldDestroySelf;
        }

        public void Initalize(GameObject gameObject)
        {
            self = gameObject;
            if (self.TryGetComponent(out ICollisionDetection collider))
            {
                collisionDetection = collider;
                collider.OnCollision += HandleCollision;
            }
        }

        private void HandleCollision(CollisionData data)
        {
            if (data.Other is IDamageable target)
            {
                target.TakeDamage();
            }

            if (shouldDestroySelf)
            {
                self.DestroySelf();
            }
        }

        public void OnDestroy()
        {
            if (collisionDetection != null)
            {
                collisionDetection.OnCollision -= HandleCollision;
            }
        }

        public void OnDraw()
        {
           
        }

        public void OnUpdate(GameTime gameTime)
        {
        }
    }
}