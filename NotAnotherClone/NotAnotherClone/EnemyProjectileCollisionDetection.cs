using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class EnemyProjectileCollisionDetection : CollisionDetectionBase
    {
        private Rectangle boundingBox;
        protected override Rectangle BoundingBox => boundingBox;

        protected override List<GameObject> CollisionsToDetect
        {
            get
            {
                var collisions = new List<GameObject>();
                collisions.AddRange(GameObject.GetGameObjects<Block>());
                collisions.AddRange(GameObject.GetGameObjects<ILink>());

                return collisions;
            }
        }

        public EnemyProjectileCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }
    }

    public class PlayerProjectileCollisionDetection : CollisionDetectionBase
    {
        private Rectangle boundingBox;
        protected override Rectangle BoundingBox => boundingBox;

        protected override List<GameObject> CollisionsToDetect
        {
            get
            {
                var collisions = new List<GameObject>();
                collisions.AddRange(GameObject.GetGameObjects<Block>());
                collisions.AddRange(GameObject.GetGameObjects<IEnemy>());

                return collisions;
            }
        }

        public PlayerProjectileCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }
    }
}