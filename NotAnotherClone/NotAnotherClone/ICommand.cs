namespace NotAnotherClone
{
    public interface ICommand
    {
        public void UseCommand();
    }

    public interface IReleaseable
    {
        public void OnRelease();
    }
}