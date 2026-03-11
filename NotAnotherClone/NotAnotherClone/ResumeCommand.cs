namespace NotAnotherClone
{
    public class ResumeCommand : ICommand
    {
        readonly Game1 game;

        public ResumeCommand(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.SwitchToGameplay();
            //BackgroundMusic.Instance.ResumeMusic();
        }
    }
}