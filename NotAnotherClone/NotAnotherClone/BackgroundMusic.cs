using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
namespace NotAnotherClone
{
    public class BackgroundMusic : IMusic
    {
        Song song;
        ContentManager content;
        List<Song> backgroundMusic;
        private readonly string videoGame = "Mario and Zelda mashup";
        private readonly string dancingQueen = "dancingqueentrimmed";
        private readonly string toxic = "toxic";
        private readonly string highHopes = "highHopes";
        bool playSong = true;
        private static int pos;
        private BackgroundMusic()
        {
            backgroundMusic = new List<Song>();
        }
        private static readonly BackgroundMusic instance = new BackgroundMusic();

        public static BackgroundMusic Instance
        {
            get
            {
                return instance;
            }
        }
        public override void LoadMusic(ContentManager content)
        {

            this.content = content;
            backgroundMusic.Add(content.Load<Song>(videoGame));
            backgroundMusic.Add(content.Load<Song>(dancingQueen));
            backgroundMusic.Add(content.Load<Song>(toxic));
            backgroundMusic.Add(content.Load<Song>(highHopes));
            this.song = backgroundMusic[pos];
            MediaPlayer.Play(song);
        }

        public override void SwitchMusicSettings()
        {

            playSong = !playSong;
            ResumePlay();

        }

        private void ResumePlay()
        {
            if (playSong)
            {
                MediaPlayer.Resume();

            }
            else
            {
                MediaPlayer.Pause();
              

            }
        }

        public override void ChangeMusic()
        {
            if (pos == backgroundMusic.Count - 1)
            {
                pos = 0;
            }
            else
            {
                pos++;
            }
            song = backgroundMusic[pos];
            MediaPlayer.Play(song);
            ResumePlay();
        }

        public static void PauseMusic()
        {
            MediaPlayer.IsMuted = true;
        }

        public static void ContinueMusic()
        {
            MediaPlayer.IsMuted = false;
            MediaPlayer.Volume = 1;
            MediaPlayer.IsRepeating = true;
        }



    }
}
