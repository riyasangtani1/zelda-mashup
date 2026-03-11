using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class EnemyCollisionDetection : CollisionDetectionBase
    {
        private readonly Rectangle boundingBox;
        protected override Rectangle BoundingBox => boundingBox;

        protected override List<GameObject> CollisionsToDetect => GameObject.GetGameObjects<Block>();

        public EnemyCollisionDetection(Rectangle boundingBox)
        {
            this.boundingBox = boundingBox;
        }
    }
}