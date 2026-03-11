using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public interface IDirectionable
    {
        public event Action<Vector2> OnDirectionChange;

        public Vector2 DirectionFacing { get; }
    }
}
