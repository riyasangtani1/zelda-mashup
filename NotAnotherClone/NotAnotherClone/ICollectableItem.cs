using Microsoft.Xna.Framework;
using System.Diagnostics;

namespace NotAnotherClone
{
    public abstract class ICollectableItem : IItem
    {
        private ICollisionDetection collider;
        private string itemName;
        private const int SOUND = 2;

        protected void InitalizeCollectable(Vector2 itemLocation, string spriteName)
        {
            InitializeItem(itemLocation);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite(spriteName)));
            collider = new ItemCollisionDetection(SpriteFactory.Instance.GetSpriteSize(spriteName));
            itemName = spriteName;
            
            AddComponent(collider);
        }

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);
            if (collider.CheckForCollisions() != null)
            {
                
                OnPickup();
                Debug.WriteLine("Collected item " + itemName); // This is where the collection logic will occur
                SoundEffects.Instance.PlaySound(SoundEffects.Sounds.CollectItemSound);
                DestroySelf();
            }
        }

        protected virtual void OnPickup() { }
    }
}
