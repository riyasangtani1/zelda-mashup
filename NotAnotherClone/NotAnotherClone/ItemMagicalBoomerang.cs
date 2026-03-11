using System.Numerics;

namespace NotAnotherClone
{
    /* Magic Boomerang class created by Maguire */
    public class ItemMagicBoomerang : IItem
    {
        public ItemMagicBoomerang(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("itemMagicBoomerang")));
            
        }
    }
}
