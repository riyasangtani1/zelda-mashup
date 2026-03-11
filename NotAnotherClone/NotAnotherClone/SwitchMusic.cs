using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;


namespace NotAnotherClone
{

    public class SwitchMusic : ICommand
    {


        public SwitchMusic()
        {

        }

        public void UseCommand()
        {

            BackgroundMusic.Instance.SwitchMusicSettings();
        }
    }
}