using System.Diagnostics;

namespace NotAnotherClone
{
    public class PauseCommand : ICommand
    {
        readonly Game1 game;

        public PauseCommand(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.SwitchToPauseScreen();
        }
    }
}