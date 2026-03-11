using Microsoft.Xna.Framework;

/*
 * @author Robert
 * 
 * Note: I made this class before knowing I was supposed to make rupee class
 * Oops
 * So its here anyways if we need it
 */
namespace NotAnotherClone
{
    public class ItemLadder : IItem
    {
        // Creates a new ItemHeart game object at the specified starting location
        public ItemLadder(Game1 game, Vector2 startingPosition)
        {
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);

            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("Ladder")));
        }
    }



}