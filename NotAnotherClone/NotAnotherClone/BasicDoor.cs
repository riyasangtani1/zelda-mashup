using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class BasicDoor : IDoor
    {
        private string SPRITE_NAME;
        private const string TRANSPARENT_SPRITE_NAME = "transBlockVertical";
        private const string NONTRANSPARENT_SPRITE_NAME = "transBlockHorizontal";


        public BasicDoor(Game1 game, Vector2 position, bool vertical)
        {
            SPRITE_NAME = vertical ? TRANSPARENT_SPRITE_NAME : NONTRANSPARENT_SPRITE_NAME;
            InitializeDoor(game, position, SPRITE_NAME);
            IsLocked = false;

        }
    }


}
