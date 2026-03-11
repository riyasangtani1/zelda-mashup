using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;


namespace NotAnotherClone
{
    /* UseItemCommand Method: spawns current item on link
     * created by Maguire and uses the create item method to spawn the item
     * in the correct direction and location in relativity to link
     */
    public class UseItemCommand : ICommand
    {
        private readonly float SPAWN_DISTANCE_FROM_LINK = 50f;
        private const int SOUND = 1;
        private Game1 Game1 { get; }

        public UseItemCommand(Game1 game1)
        {
            this.Game1 = game1;
        }

        public void UseCommand()
        {
            Debug.WriteLine("Created item");
            if (InventoryTracker.MainSlot == InventoryTracker.EMPTY_SLOT) return;
            string itemName = InventoryTracker.MainSlot;
            itemName = char.ToUpper(itemName[0], culture: System.Globalization.CultureInfo.InvariantCulture) + itemName[1..];
            var item = GameObjectFactory.GetGameObject(itemName, Game1, Game1.Player.Position);
            if (item is IItem i)
            {
                i.ChangeDirection(Game1.Player.DirectionFacing);
            }
            //SoundEffects.Instance.PlaySound(SOUND);
        }


    }
}