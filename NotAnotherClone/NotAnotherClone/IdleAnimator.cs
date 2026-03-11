namespace NotAnotherClone
{

    /* 
     * Idle animators are directional animators that will only
     * that will only play their animation when the game object is
     * in the idle state.
     */
    public class IdleAnimator : DirectionalAnimator
    {
        public IdleAnimator(int frameRate, int frameCount, ISprite[] spriteData) : base(frameRate, frameCount, spriteData)
        {
            IsPlaying = true;
        }

        public override void Initalize(GameObject gameObject)
        {
            gameObject.OnStateUpdate += OnStateUpdate;
            base.Initalize(gameObject);
        }

        private void OnStateUpdate(IState newState)
        {
            IsPlaying = newState.StateType.Equals(IState.States.Idle);
        }
    }

    public class DamagedAnimator : DirectionalAnimator
    {
        public DamagedAnimator(int frameRate, int frameCount, ISprite[] spriteData) : base(frameRate, frameCount, spriteData)
        {
            IsPlaying = true;
        }

        public override void Initalize(GameObject gameObject)
        {
            gameObject.OnStateUpdate += OnStateUpdate;
            base.Initalize(gameObject);
        }

        private void OnStateUpdate(IState newState)
        {
            IsPlaying = newState.StateType.Equals(IState.States.Damaged);
        }
    }
}