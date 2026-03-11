using System;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public class SwitchVarCommand : ICommand
    {
        private readonly bool shouldAdd;
        private readonly List<GameObject> sprites;
        private readonly SharedIndex index;

        private int Index { get => index.Index; set => index.Index = value; }

        public SwitchVarCommand(List<GameObject> sprites, SharedIndex index, bool shouldAdd)
        {
            this.sprites = sprites;
            this.shouldAdd = shouldAdd;
            this.index = index;
        }

        public void UseCommand()
        {
            Console.WriteLine(Index);

            if (shouldAdd)
            {
                if (Index >= sprites.Count - 1)
                {
                    Index = 0;
                }
                else
                {
                    Index++;
                }
            }
            else
            {
                if (Index <= 0)
                {
                    Index = sprites.Count - 1;
                }
                else
                {
                    Index--;
                }
            }

            HideAndShow(Index);
        }



        public void HideAndShow(int pos)
        {
            for (int i = 0; i < sprites.Count; i++)
            {
                Console.WriteLine(pos);
                if (i == pos)
                {
                    //Console.WriteLine("Hiding " + sprites[i]);
                    sprites[i].ToggleHide(false);
                }
                else
                {
                    sprites[i].ToggleHide(true);
                }
            }
        }
    }

    public class SharedIndex
    {
        private int index;

        public SharedIndex(int index)
        {
            this.Index = index;
        }

        public int Index { get => index; set => index = value; }
    }
}