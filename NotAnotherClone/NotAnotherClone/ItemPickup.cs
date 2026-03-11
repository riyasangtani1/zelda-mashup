using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class ItemPickup : ICollectableItem
    {
        string inventoryFileName;

        public ItemPickup(Game1 game, Vector2 startingPosition, string overworldFileName, string inventoryFileName)
        {
            SubscribeToGameEvents(game);
            InitalizeCollectable(startingPosition, overworldFileName);
            this.inventoryFileName = inventoryFileName;
        }

        protected override void OnPickup()
        {
            base.OnPickup();
            InventoryTracker.GainInventoryItem(inventoryFileName);
        }
    }
}