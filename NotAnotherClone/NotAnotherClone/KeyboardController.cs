using Microsoft.Xna.Framework.Input;
using System.Linq;

namespace NotAnotherClone
{
    /*
     * This will handle the keyboard control mappings.
     * 
     * To Add commands go into press key commands and add in a key pair where your key is the key needed to push and the 
     * value is the command to use when key is pressed.
     */
    public class KeyboardController : IController
    {
        private readonly IKeyboardMapping keyboardButtonMappings;

        private KeyboardState keyboard;
        private KeyboardState previousKeyboard;

        public KeyboardController(IKeyboardMapping mapping)
        {
            keyboardButtonMappings = mapping;
            keyboard = Keyboard.GetState();
        }

        public void HandleInput()
        {
            previousKeyboard = keyboard;
            keyboard = Keyboard.GetState();
            keyboardButtonMappings.GetKeyCommands()
                .Where(x => CheckIfKeyPressed(x.Key))
                .ToList()
                .ForEach(x => x.Value.UseCommand());
            keyboardButtonMappings.GetKeyCommands()
                .Where(x => x.Value is IReleaseable && CheckIfKeyReleased(x.Key))
                .ToList()
                .ForEach(x => ((IReleaseable)x.Value).OnRelease());
        }

        private bool CheckIfKeyPressed(Keys key)
        {
            return keyboard.IsKeyDown(key) && !previousKeyboard.IsKeyDown(key);
        }

        private bool CheckIfKeyReleased(Keys key)
        {
            return !keyboard.IsKeyDown(key) && previousKeyboard.IsKeyDown(key);

        }
    }
}