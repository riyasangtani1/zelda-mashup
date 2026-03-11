using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public interface IComponent
    {
        public void Initalize(GameObject gameObject);
        public void OnDraw();
        public void OnUpdate(GameTime gameTime);
        public void OnDestroy();
    }
}