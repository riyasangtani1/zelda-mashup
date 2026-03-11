using Microsoft.Xna.Framework;
using System.Net;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace NotAnotherClone
{
    public abstract class IDoor : GameObject
    {
        private bool doorLock;
        private const string TRANSPARENT_DOOR_SPRITE = "transBlockVertical";

        public bool IsLocked
        {
            get { return doorLock; }
            set { doorLock = value;
                if (!value) {
                    Unlock();
                }
            }

        }

        private void Unlock()
        {
            if (TryGetComponent(out SpriteRenderer renderer))
            {
                renderer.SetSprite(SpriteFactory.Instance.GetSingleSprite(TRANSPARENT_DOOR_SPRITE));
            }
        }

        protected void InitializeDoor(Game1 game, Vector2 startingPosition, string spriteName) 
        {
            SubscribeToGameEvents(game);
            SetStartingPosition(startingPosition);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(spriteName)));
            AddComponent(new StaticCollisionDetection(SpriteFactory.Instance.GetSpriteSize(spriteName)));
        }
    }
}
