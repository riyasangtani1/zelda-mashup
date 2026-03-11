using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public interface ISprite
    {
        public void Draw(Vector2 position, int index = 0);
    }
}