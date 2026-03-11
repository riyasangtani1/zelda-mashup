using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public abstract class ICollisionDetection : IComponent
    {
        public abstract Rectangle Collider { get; }
        public abstract Action<CollisionData> OnCollision { get; set; }

        public abstract void Initalize(GameObject gameObject);
        public virtual void OnDestroy() { }
        public virtual void OnDraw() { }
        public virtual void OnUpdate(GameTime gameTime) { }
        public abstract CollisionData CheckForCollisions();

        public virtual CollisionData CheckForCollisionsAt(Vector2 location) { return null; }
    }

    public class CollisionData
    {
        public GameObject Self { get; }
        public GameObject Other { get; }
        public Vector2 Direction { get; }

        public CollisionData(GameObject self, GameObject other, Rectangle overlap)
        {
            Self = self;
            Other = other;
            Direction = DetermineDirection(self, other, overlap);
        }

        private static Vector2 DetermineDirection(GameObject self, GameObject other, Rectangle overlap)
        {
            bool sideToSideCollision = overlap.Height > overlap.Width;
            Vector2 collisionDirection = sideToSideCollision ? Vector2.UnitX : Vector2.UnitY;

            if (sideToSideCollision && self.Position.X > other.Position.X)
            {
                collisionDirection = -collisionDirection;
            }
            else if (!sideToSideCollision && self.Position.Y > other.Position.Y)
            {
                collisionDirection = -collisionDirection;
            }

            return collisionDirection;
        }
    }
}