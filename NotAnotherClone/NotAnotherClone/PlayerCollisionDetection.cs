using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class PlayerCollisionDetection : CollisionDetectionBase
    {
        private ILink Link => (ILink)Self;
        private readonly Rectangle boundingBox;
        protected override Rectangle BoundingBox => boundingBox;

        protected override List<GameObject> CollisionsToDetect
        {
            get
            {
                var collisions = new List<GameObject>();
                collisions.AddRange(GameObject.GetGameObjects<Block>());
                collisions.AddRange(GameObject.GetGameObjects<IDoor>());

                if (!Link.IsInvulnerable)
                {
                    collisions.AddRange(GameObject.GetGameObjects<IEnemy>());
                }

                return collisions;
            }
        }

        public PlayerCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }
    }
}