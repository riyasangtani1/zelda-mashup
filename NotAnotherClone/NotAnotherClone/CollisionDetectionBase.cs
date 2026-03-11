using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public abstract class CollisionDetectionBase : ICollisionDetection
    {
        private GameObject self;
        private Action<CollisionData> onCollision;

        protected GameObject Self { get => self; set => self = value; }
        protected abstract Rectangle BoundingBox { get; }
        protected abstract List<GameObject> CollisionsToDetect { get; }
        public override Action<CollisionData> OnCollision { get => onCollision; set => onCollision = value; }

        public override Rectangle Collider
        {
            get
            {
                return DetermineColliderLocation(Self.Position);
            }
        }

        protected Rectangle DetermineColliderLocation(Vector2 position)
        {
            var collider = BoundingBox;
            collider.Offset(position);
            return collider;
        }

        public override void Initalize(GameObject gameObject)
        {
            Self = gameObject;
        }

        public override CollisionData CheckForCollisions()
        {
            return CheckForCollisionsAt(Self.Position);
        }

        public override CollisionData CheckForCollisionsAt(Vector2 location)
        {
            bool foundCollision = false;
            CollisionData collisionData = null;

            foreach (var otherGameObject in CollisionsToDetect)
            {
                if (!foundCollision && otherGameObject.TryGetComponent(out ICollisionDetection other))
                {
                    foundCollision = DetermineColliderLocation(location).Intersects(other.Collider);
                    if (foundCollision)
                    {
                        collisionData = new CollisionData(Self, otherGameObject, Rectangle.Intersect(DetermineColliderLocation(location), other.Collider));
                    }
                }
            }

            if (foundCollision)
            {
                OnCollision?.Invoke(collisionData);
            }

            return collisionData;
        }
    }
}