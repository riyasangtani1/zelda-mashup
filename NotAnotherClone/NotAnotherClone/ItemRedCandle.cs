using System.Numerics;

namespace NotAnotherClone
{
    /* Red Candle created by Maguire */
    public class ItemRedCandle : IItem
    {
        public ItemRedCandle(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("itemRedCandle")));
        }
    }
}
