namespace NotAnotherClone
{
    public class DamageLinkCommand : ICommand
    {
        private readonly Game1 game;

        public DamageLinkCommand(Game1 game)
        {
            this.game = game;
        }

        public void UseCommand()
        {
            game.Player.TakeDamage();
        }
    }
}