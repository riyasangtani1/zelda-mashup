using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class DirectionalSprites
    {
        private readonly SpriteData[] spriteData;
        private static readonly Dictionary<Vector2, int> directionConversions = new Dictionary<Vector2, int>()
        {
            { Directions.UP, 0 },
            { Directions.DOWN, 1 },
            { Directions.LEFT, 2 },
            { Directions.RIGHT, 3 },
        };

        public SpriteData[] SpriteData => spriteData;

        public DirectionalSprites(SpriteData spriteData)
        {
            SpriteData southSprite = GetNextSpriteData(spriteData, 0);
            SpriteData northSprite = GetNextSpriteData(spriteData, 1);
            SpriteData westSprite = GetNextSpriteData(spriteData, 2);
            SpriteData eastSprite = GetNextSpriteData(spriteData, 3);
            this.spriteData = new SpriteData[] { northSprite, southSprite, westSprite, eastSprite };
        }

        private static SpriteData GetNextSpriteData(SpriteData spriteData, int number)
        {
            return new SpriteData()
            {
                height = spriteData.height,
                width = spriteData.width,
                padding = spriteData.padding,
                spriteFile = spriteData.spriteFile,
                pixelsPerUnit = spriteData.pixelsPerUnit,
                startHeight = spriteData.startHeight + spriteData.height * number,
            };
        }

        public static int GetSpriteIndex(Vector2 direction)
        {
            return directionConversions[direction];
        }
    }
}