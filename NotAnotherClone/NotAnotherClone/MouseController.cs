using Microsoft.Xna.Framework.Input;
using NotAnotherClone;

public class MouseController : IController
{
    private readonly Game1 myGame;
    private MouseState prevState;
    private readonly MouseMapping mouseMapping;

    public MouseController(Game1 myGame)
    {
        this.myGame = myGame;

        ICommand leftMouseButton = new GoToNextRoom(Directions.LEFT, myGame);
        ICommand rightMouseButton = new GoToNextRoom(Directions.RIGHT, myGame);

        mouseMapping = new MouseMapping(leftMouseButton, rightMouseButton);
    }

    public void HandleInput()
    {
        MouseState mouseState = Mouse.GetState();
        if (IncorrectStatus())
        {
            return;
        }

        mouseMapping.MapMouseInput(mouseState);
        prevState = mouseState;
    }

    public bool IncorrectStatus()
    {
        return Mouse.GetState() == prevState;
    }
}