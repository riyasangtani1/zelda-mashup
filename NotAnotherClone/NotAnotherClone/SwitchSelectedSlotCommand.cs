using System;
namespace NotAnotherClone
{
	public class SwitchSelectedSlotCommand : ICommand
	{
        readonly int amount;

        public SwitchSelectedSlotCommand(int amount)
		{
            this.amount = amount;
		}

        public void UseCommand()
        {
            InventoryTracker.SwitchSlot(amount);
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.ItemSelection);
        }
    }
}

