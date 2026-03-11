using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class UIDeathMapping : IKeyboardMapping
    {
        private readonly Dictionary<Keys, ICommand> keyCommands = new Dictionary<Keys, ICommand>();
        public UIDeathMapping(Game1 game)
        {
  
            keyCommands.Add(Keys.Y, new ResetCommand(game));

            keyCommands.Add(Keys.N, new QuitCommand(game));
        }

        public Dictionary<Keys, ICommand> GetKeyCommands()
        {
            return keyCommands;
        }
    }
}

