using System;
using Microsoft.Xna.Framework.Audio;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Reflection.Metadata;

namespace NotAnotherClone
{
	public class SoundEffects: IMusic
	{
        List<SoundEffect> soundEffects;
        ContentManager content;
        public enum Sounds
        {
            DeathSound=0,
            WandSound=1,
            CollectItemSound=2,
            RoomSound=3,
            BoomerangSound=4,
            HitSound = 5,
            PeachSound=6,
            StarSound=7,
            FireSound=8,
            ItemSelection=9
        }
        private static readonly SoundEffects instance = new SoundEffects();
        private readonly string DEATH_SOUND = "death";
        private readonly string MAGIC_SOUND = "magic";
        private readonly string COLLECT_ITEM_SOUND = "collectItem";
        private readonly string ZELDA_SOUND = "Legend of Zelda Hidden Area Sound Effect";
        private readonly string BOOMERANG_SOUND = "boomerangSound";
        private readonly string HIT_SOUND = "hit";
        private readonly string PEACH_SOUND = "Peach Sound Effect";
        private readonly string STAR_SOUND = "starSound";
        private readonly string FIRE_SOUND = "Fire Sound Effect";
        private readonly string ITEM_SELECTION_SOUND = "ping";



        public static SoundEffects Instance
        {
            get
            {
                return instance;
            }
        }
        private SoundEffects()
		{
            soundEffects = new List<SoundEffect>();
            
        }



        public override void ChangeMusic()
        {
            throw new NotImplementedException();
        }

        public override void LoadMusic(ContentManager content)
        {

            this.content = content;
            soundEffects.Add(content.Load<SoundEffect>(DEATH_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(MAGIC_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(COLLECT_ITEM_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(ZELDA_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(BOOMERANG_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(HIT_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(PEACH_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(STAR_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(FIRE_SOUND));
            soundEffects.Add(content.Load<SoundEffect>(ITEM_SELECTION_SOUND));


        }

        

        public void PlaySound(Sounds effect)
        {
            soundEffects[(int)effect].Play();

        }

        public override void SwitchMusicSettings()
        {
            throw new NotImplementedException();
        }
    }
}


