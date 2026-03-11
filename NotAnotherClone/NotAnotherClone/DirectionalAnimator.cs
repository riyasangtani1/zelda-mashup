using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    /*
     * Direction animators are for animations that are dependent on the current
     * direction that a game object is facing and will update the image being
     * displayed when the game object changes direction. This is useful for
     * cases such as walking in a specified direction.
     */
    public class DirectionalAnimator : IAnimator
    {
        private GameObject gameObject;
        private ISprite currentSprite;
        private ISprite[] sprites;
        private bool isPlaying;
        private int frameRate;
        private int totalFrames;
        private int currentIndex;
        private Vector2 lastDirection;

        public bool IsPlaying { get => isPlaying; set => isPlaying = value; }

        public DirectionalAnimator(int frameRate, int frameCount, ISprite[] directionalSprites)
        {
            this.frameRate = frameRate;
            this.totalFrames = frameCount;
            sprites = directionalSprites;
        }

        public virtual void Initalize(GameObject gameObject)
        {
            this.gameObject = gameObject;
            if (gameObject is IDirectionable directionable)
            {
                OnDirectionChange(directionable.DirectionFacing);
                directionable.OnDirectionChange += OnDirectionChange;
            }
        }

        private void OnDirectionChange(Vector2 direction)
        {
            lastDirection = direction;
            currentSprite = sprites[DirectionalSprites.GetSpriteIndex(direction)];
            AttemptToUpdateSprite();
        }

        public void OnUpdate(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.Ticks % frameRate != 0) return;
            if (!isPlaying) return;

            currentIndex = currentIndex + 1 >= totalFrames ? 0 : currentIndex + 1;
            AttemptToUpdateSprite();
            AttemptToUpdateSpriteIndex();
        }

        private void AttemptToUpdateSpriteIndex()
        {
            if (IsPlaying && gameObject.TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.SpriteIndex = currentIndex;
            }
        }

        private void AttemptToUpdateSprite()
        {
            if (IsPlaying && gameObject.TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.SetSprite(currentSprite);
            }
        }

        public void OnDraw()
        {
        }

        public void OnDestroy()
        {
            if (gameObject is IDirectionable directionable)
            {
                directionable.OnDirectionChange -= OnDirectionChange;
            }
        }

        public void SwapAnimation(ISprite[] sprites, int frameRate = -1, int totalFrames = -1)
        {
            this.frameRate = frameRate >= 0 ? frameRate : this.frameRate;
            this.totalFrames = totalFrames >= 0 ? totalFrames : this.totalFrames;
            this.sprites = sprites;

            currentIndex = Math.Min(totalFrames, currentIndex);
            OnDirectionChange(lastDirection);
        }
    }
}