using System;
namespace NotAnotherClone
{
    public class SetSelectedSlotCommand : ICommand
	{

        public SetSelectedSlotCommand()
		{

		}

        public void UseCommand()
        {
            InventoryTracker.SetSlot();
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.ItemSelection);
        }
    }
}

