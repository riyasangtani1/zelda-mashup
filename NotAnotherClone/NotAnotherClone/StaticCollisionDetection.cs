using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class StaticCollisionDetection : ICollisionDetection
    {
        private GameObject block;
        private Rectangle boundingBox;
        private Action<CollisionData> onCollision;
        public override Action<CollisionData> OnCollision { get => onCollision; set => onCollision = value; }

        public override Rectangle Collider
        {
            get
            {
                var collider = boundingBox;
                collider.Offset(block.Position);
                return collider;
            }
        }

        public StaticCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }

        public override void Initalize(GameObject gameObject)
        {
            block = gameObject;
        }

        public override CollisionData CheckForCollisions()
        {
            return null;
        }

    }
}