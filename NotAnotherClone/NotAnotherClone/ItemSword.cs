using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
	/* Sword class created by Maguire */
	public class ItemSword : IItem
	{
		public ItemSword(Game1 game, Vector2 startingPosition)
		{
            SubscribeToGameEvents(game);
            InitializeItem(startingPosition);
            AddComponent(new SpriteRenderer(SpriteFactory.Instance.GetSingleSprite("itemSword")));
			//SoundEffects.Instance.PlaySound(SoundEffects.Sounds.SwordSound);
        }
	}
}

