using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class LockedDoor : IDoor
    {
        private string SPRITE_NAME = "lockedBlock";

        public LockedDoor(Game1 game, Vector2 position, bool vertical)
        {

            SPRITE_NAME = vertical ? "lockedDoorV" : "lockedDoorH";
            InitializeDoor(game, position, SPRITE_NAME);
            IsLocked = true;
        }


    }


}
