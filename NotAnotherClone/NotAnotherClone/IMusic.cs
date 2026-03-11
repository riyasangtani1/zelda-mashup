using System;
using Microsoft.Xna.Framework.Content;

namespace NotAnotherClone
{
	public abstract class IMusic
	{
        public abstract void LoadMusic(ContentManager content);
        public abstract void SwitchMusicSettings();
        public abstract void ChangeMusic();
    }
}

