using System;

namespace NotAnotherClone
{
    [Serializable]
    public struct SpriteData
    {
        // Structs should have public fields so would be overly complicated to make each be a set / get method
#pragma warning disable CA1051 // Do not declare visible instance fields
        public string spriteFile;
        public int padding;
        public int width;
        public int height;
        public float pixelsPerUnit;
        public int startWidth;
        public int startHeight;
#pragma warning restore CA1051 // Do not declare visible instance fields
    }
}
