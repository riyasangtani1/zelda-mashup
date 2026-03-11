using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class ItemCollisionDetection : CollisionDetectionBase
    {
        private readonly Rectangle boundingBox;
        protected override Rectangle BoundingBox => boundingBox;

        protected override List<GameObject> CollisionsToDetect
        {
            get
            {
                var collisions = new List<GameObject>();
                collisions.AddRange(GameObject.GetGameObjects<ILink>());

                return collisions;
            }
        }

        public ItemCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }
    }
}