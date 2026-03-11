namespace NotAnotherClone
{
    public class QuitCommand : ICommand
    {
        private readonly Game1 game;

        public QuitCommand(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.Exit();
        }
    }
}