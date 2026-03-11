using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NotAnotherClone
{
    public class MainRoom : IRooms
    {
        public MainRoom(Game1 game)
        {
            Layer = Layer.Background;
            Initialize();
            SubscribeToGameEvents(game);
        }

        public new void Initialize()
        {
            base.Initialize();
            // Additional initialization code specific to the MainRoom can go here
        }
    }
}
