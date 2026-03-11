using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public class LinkAnimator : IComponent
    {
        readonly IAnimator attackAnimator;
        readonly IAnimator runAnimator;
        readonly IAnimator idleAnimator;
        readonly IAnimator damagedAnimator;
        readonly IComponent spriteRenderer;
        readonly ILink link;
        private string PLAYER_MOVE_STRING = "playerMove";
        private string PLAYER_DAMAGED_STRING = "playerDamaged";
        private string PLAYER_ATTACK_STRING = "playerAttack";

        readonly ISprite[] genericLink;
        readonly ISprite[] invunerableLink;

        public LinkAnimator(ILink link)
        {
            this.link = link;
            SpriteFactory spriteFactory = SpriteFactory.Instance;
            genericLink = spriteFactory.GetSpriteGroup(PLAYER_MOVE_STRING);
            invunerableLink = spriteFactory.GetSpriteGroup(PLAYER_DAMAGED_STRING);

            attackAnimator = new AttackAnimator(15, 3, spriteFactory.GetSpriteGroup(PLAYER_ATTACK_STRING));
            idleAnimator = new IdleAnimator(5, 1, genericLink);
            runAnimator = new RunAnimator(10, 3, genericLink);
            damagedAnimator = new DamagedAnimator(5, 1, invunerableLink);
            spriteRenderer = new SpriteRenderer(genericLink[0]);

        }

        public void Initalize(GameObject gameObject)
        {
            link.AddComponent(attackAnimator);
            link.AddComponent(idleAnimator);
            link.AddComponent(runAnimator);
            link.AddComponent(damagedAnimator);

            link.AddComponent(spriteRenderer);
            link.OnVulnerabilityChanged += ToggleAnimationGroup;
        }

        private void ToggleAnimationGroup()
        {
            var sprites = link.IsInvulnerable ? invunerableLink : genericLink;

            runAnimator.SwapAnimation(sprites);
            idleAnimator.SwapAnimation(sprites);
        }

        public void OnDestroy()
        {
            link.OnVulnerabilityChanged -= ToggleAnimationGroup;
        }

        public void OnDraw()
        {
            
        }

        public void OnUpdate(GameTime gameTime)
        {
            
        }
    }
}