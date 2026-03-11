namespace NotAnotherClone
{

    /* 
     * Attack animators are directional animators that will only
     * play their animation when the game object is in the attack state.
     */
    public class AttackAnimator : DirectionalAnimator
    {
        public AttackAnimator(int frameRate, int frameCount, ISprite[] spriteData) : base(frameRate, frameCount, spriteData)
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
            IsPlaying = newState.StateType.Equals(IState.States.Attack);
        }
    }
}