using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace NotAnotherClone
{
    /* Interface for keyboard mapping
	 * Used to implement general mapping
	 * Created by Maguire
	 */
    public interface IKeyboardMapping
    {
        public Dictionary<Keys, ICommand> GetKeyCommands();
    }
}

