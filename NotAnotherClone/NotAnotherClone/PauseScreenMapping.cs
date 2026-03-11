using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class PauseScreenMapping : IKeyboardMapping
    {
        private readonly Dictionary<Keys, ICommand> keyCommands = new Dictionary<Keys, ICommand>();
        public PauseScreenMapping(Game1 game)
        {
            keyCommands.Add(Keys.Enter, new StartGame(game));

        }

        public Dictionary<Keys, ICommand> GetKeyCommands()
        {
            return keyCommands;
        }
    }
}

