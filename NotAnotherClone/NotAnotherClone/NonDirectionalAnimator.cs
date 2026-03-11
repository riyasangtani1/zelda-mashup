using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{

    // Non directional animators are for game objects that do not need to play an animation
    // that is based on direction, such as a torch
    public class NonDirectionalAnimator : IAnimator
    {
        private GameObject gameObject;
        private int frameRate;
        private int totalFrames;
        private int currentIndex;
        private ISprite sprite;
        private bool isPlaying;

        // Will handle whether this animator is controlling the sprite being displayed
        public bool IsPlaying { get => isPlaying; set => isPlaying = value; }
        protected ISprite Sprite { get => sprite; set => sprite = value; }

        public NonDirectionalAnimator(int frameRate, int totalFrames, ISprite sprite)
        {
            this.frameRate = frameRate;
            this.totalFrames = totalFrames;
            this.Sprite = sprite;
        }

        public virtual void Initalize(GameObject gameObject)
        {
            this.gameObject = gameObject;
        }

        public void OnDraw()
        {
        }

        public void OnUpdate(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.Ticks % frameRate != 0) return;
            if (!isPlaying) return;

            currentIndex = currentIndex + 1 >= totalFrames ? 0 : currentIndex + 1;
            AttemptToUpdateSprite();
        }

        private void AttemptToUpdateSprite()
        {
            if (gameObject.TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.SpriteIndex = currentIndex;
                spriteRenderer.SetSprite(Sprite);
            }
        }

        public void OnDestroy()
        {

        }

        public void SwapAnimation(ISprite[] sprites, int frameRate = -1, int totalFrames = -1)
        {
            this.frameRate = frameRate >= -1 ? frameRate : this.frameRate;
            this.totalFrames = totalFrames >= -1 ? totalFrames : this.totalFrames;
            Sprite = sprites[0];

            currentIndex = Math.Min(currentIndex, totalFrames);
        }
    }
}