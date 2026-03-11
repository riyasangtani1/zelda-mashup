using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class UIMapping : IKeyboardMapping
    {
        private readonly Dictionary<Keys, ICommand> keyCommands = new Dictionary<Keys, ICommand>();
        public UIMapping(Game1 game)
        {
            keyCommands.Add(Keys.Q, new QuitCommand(game));
            keyCommands.Add(Keys.Escape, new ResumeCommand(game));
            keyCommands.Add(Keys.D, new SwitchSelectedSlotCommand(1));
            keyCommands.Add(Keys.A, new SwitchSelectedSlotCommand(-1));
            keyCommands.Add(Keys.Right, new SwitchSelectedSlotCommand(1));
            keyCommands.Add(Keys.Left, new SwitchSelectedSlotCommand(-1));
            keyCommands.Add(Keys.B, new SetSelectedSlotCommand());
            keyCommands.Add(Keys.Enter, new SetSelectedSlotCommand());

        }

        public Dictionary<Keys, ICommand> GetKeyCommands()
        {
            return keyCommands;
        }
    }
}

