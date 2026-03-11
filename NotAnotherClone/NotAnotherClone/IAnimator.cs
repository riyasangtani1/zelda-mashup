namespace NotAnotherClone
{
    public interface IAnimator : IComponent
    {
        public bool IsPlaying { get; set; }

        public void SwapAnimation(ISprite[] sprites, int frameRate = -1, int totalFrames = -1);
    }
}