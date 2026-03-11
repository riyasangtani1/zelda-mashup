using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace NotAnotherClone
{
    /* 
     * General Mapping class creates dictionary for keyboard controller
     * Created by Maguire
    */

    public class GameplayMapping : IKeyboardMapping
    {
        private readonly Dictionary<Keys, ICommand> keyCommands = new Dictionary<Keys, ICommand>();
        public GameplayMapping(Game1 game)
        {
            keyCommands.Add(Keys.Q, new QuitCommand(game));
            keyCommands.Add(Keys.Escape, new PauseCommand(game));
            keyCommands.Add(Keys.R, new ResetCommand(game));

            keyCommands.Add(Keys.Up, new MoveCommand(game.Player, new Vector2(0, -1)));
            keyCommands.Add(Keys.Down, new MoveCommand(game.Player, new Vector2(0, 1)));
            keyCommands.Add(Keys.Left, new MoveCommand(game.Player, new Vector2(-1, 0)));
            keyCommands.Add(Keys.Right, new MoveCommand(game.Player, new Vector2(1, 0)));
            keyCommands.Add(Keys.W, new MoveCommand(game.Player, new Vector2(0, -1)));
            keyCommands.Add(Keys.S, new MoveCommand(game.Player, new Vector2(0, 1)));
            keyCommands.Add(Keys.A, new MoveCommand(game.Player, new Vector2(-1, 0)));
            keyCommands.Add(Keys.D, new MoveCommand(game.Player, new Vector2(1, 0)));
            keyCommands.Add(Keys.M, new SwitchMusic());
            keyCommands.Add(Keys.C, new ChangeMusic());
            keyCommands.Add(Keys.Z, new LinkAttackCommand(game.Player));
            keyCommands.Add(Keys.N, new LinkAttackCommand(game.Player));
            keyCommands.Add(Keys.D1, new UseItemCommand(game));

        }

        public Dictionary<Keys, ICommand> GetKeyCommands()
        {
            return keyCommands;
        }
    }
}

