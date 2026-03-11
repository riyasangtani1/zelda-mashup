namespace NotAnotherClone
{
    public class StartGame : ICommand
    {
        private Game1 game;

        public StartGame(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.RestartGame();
        }
    }
}

