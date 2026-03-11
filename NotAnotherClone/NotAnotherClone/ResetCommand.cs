namespace NotAnotherClone
{
    public class ResetCommand : ICommand
    {
        private readonly Game1 game;

        public ResetCommand(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.RestartGame();
        }
    }
}