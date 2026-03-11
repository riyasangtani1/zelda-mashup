using Microsoft.Xna.Framework.Input;

namespace NotAnotherClone
{
    public class MouseMapping
    {
        private readonly ICommand leftMouseButton;
        private readonly ICommand rightMouseButton;

        public MouseMapping(ICommand leftMouseButton, ICommand rightMouseButton)
        {
            this.leftMouseButton = leftMouseButton;
            this.rightMouseButton = rightMouseButton;

        }

        public void MapMouseInput(MouseState mouseState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                leftMouseButton.UseCommand();
            }
            if (mouseState.RightButton == ButtonState.Pressed)
            {
                rightMouseButton.UseCommand();

            }
        }
    }
}