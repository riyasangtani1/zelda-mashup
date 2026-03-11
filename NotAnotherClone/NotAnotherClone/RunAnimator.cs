namespace NotAnotherClone
{
    /* 
     * Run animators are directional animators that will only
     * that will only play their animation when the game object is
     * in the run state.
     */
    public class RunAnimator : DirectionalAnimator
    {
        public RunAnimator(int frameRate, int frameCount, ISprite[] spriteData) : base(frameRate, frameCount, spriteData)
        {
            IsPlaying = false;
        }

        public override void Initalize(GameObject gameObject)
        {
            gameObject.OnStateUpdate += OnStateUpdate;
            base.Initalize(gameObject);
        }

        private void OnStateUpdate(IState newState)
        {
            IsPlaying = newState.StateType.Equals(IState.States.Walk);
        }
    }
}