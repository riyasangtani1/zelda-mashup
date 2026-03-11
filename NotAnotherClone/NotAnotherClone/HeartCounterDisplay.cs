using Microsoft.Xna.Framework;

namespace NotAnotherClone
{

    public class HeartCounterDisplay : UIImageDisplayManager
    {
        private readonly SpriteRenderer[] heartImages;
        private const string HEART_IMAGE_FILE_NAME_FULL = "UIHeartFull";
        private const string HEART_IMAGE_FILE_NAME_EMPTY = "UIHeartEmpty";
        private const int HEART_IMAGE_OFFSET_Y = 30;
        private const int HEART_IMAGE_OFFSET_X = 30;
        private const string HEALTH_TEXT = "-LIFE-";
        private const int HEALTH_TEXT_OFFSET_X = 14;

        private readonly IHealth healthToTrack;
        readonly ISprite fullHeart;
        readonly ISprite emptyHeart;

        public HeartCounterDisplay(Game1 game, IHealth healthToTrack, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            this.healthToTrack = healthToTrack;
            heartImages = new SpriteRenderer[healthToTrack.MaxHealth];

            fullHeart = SpriteFactory.Instance.GetSingleSprite(HEART_IMAGE_FILE_NAME_FULL);
            emptyHeart = SpriteFactory.Instance.GetSingleSprite(HEART_IMAGE_FILE_NAME_EMPTY);

            for (int i = 0; i < heartImages.Length; i++)
            {
                var temp = new UIImageDisplay(game, DisplayOffset + new Vector2(HEART_IMAGE_OFFSET_X * i, HEART_IMAGE_OFFSET_Y), fullHeart, layer);
                heartImages[i] = temp.GetComponent<SpriteRenderer>() as SpriteRenderer;
            }

            UpdateHealth();
            healthToTrack.OnHealthChanged += UpdateHealth;

            _ = new UITextDisplay(game, displayOffset + new Vector2(HEALTH_TEXT_OFFSET_X, 0), HEALTH_TEXT, Color.LightGray, layer);
        }

        private void UpdateHealth()
        {
            for(int i = 0; i < heartImages.Length; i++)
            {
                heartImages[i].SetSprite(i >= healthToTrack.HealthRemaining ? emptyHeart : fullHeart);   
            }
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            healthToTrack.OnHealthChanged -= UpdateHealth;
        }
    }
}
