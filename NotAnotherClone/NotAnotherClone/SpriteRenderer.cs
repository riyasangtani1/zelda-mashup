using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    /*
     * Will handle displaying an image (aka sprite) to the screen at an objects location, other components can
     * go in and modify this image if needed to provide animations such as the IAnimators do.
     */
    public class SpriteRenderer : IComponent
  {
      private GameObject gameObject;
      private ISprite sprite;
      private int spriteIndex;

      protected virtual Vector2 Offset => MainCamera.Self.Position;

      public int SpriteIndex { get { return spriteIndex; } set { spriteIndex = value; } }

      public SpriteRenderer(ISprite sprite)
      {
          this.sprite = sprite;
      }

      public void Initalize(GameObject gameObject)
      {
          this.gameObject = gameObject;
      }

      public void SetSprite(ISprite sprite)
      {
          this.sprite = sprite;
      }

      public virtual void OnDraw()
      {
          if (gameObject.IsHidden) return;
          sprite.Draw(gameObject.Position - Offset, spriteIndex);
      }

      public void OnUpdate(GameTime gameTime)
      {
      }

      public void OnDestroy()
      {
      }
  }

  public class StaticSpriteRender : SpriteRenderer
  {
      protected override Vector2 Offset => Vector2.Zero; 

      public StaticSpriteRender(ISprite sprite) : base(sprite)
      {
          SetSprite(sprite);
      }
  }
}