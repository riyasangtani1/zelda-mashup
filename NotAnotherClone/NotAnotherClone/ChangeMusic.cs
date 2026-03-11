using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;


namespace NotAnotherClone
{

    public class ChangeMusic : ICommand
    {


        public ChangeMusic()
        {

        }

        public void UseCommand()
        {

            BackgroundMusic.Instance.ChangeMusic();
        }
    }
}