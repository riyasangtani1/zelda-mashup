using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    public class MainCamera : GameObject
    {
        private Vector2 destination;
        private readonly double transitionTime = 0.5f;
        private double timeElapsed;
        private Vector2 startingPosition;
        public event Action<Vector2> OnPositionChanged;

        #region Singleton Pattern
        private static MainCamera self;
        public static MainCamera Self
        {
            get
            {
                if (self == null)
                {
                    self = new MainCamera();
                }

                return self;
            }
        }

        private MainCamera()
        {

        }
        #endregion

        public void InitializeCamera(Game1 game)
        {
            SubscribeToGameEvents(game);
        }

        public void PanCameraTo(Vector2 destination)
        {
            startingPosition = Position;
            this.destination = destination;
            timeElapsed = 0;
        }

        protected override void OnUpdate(GameTime gameTime)
        {
            base.OnUpdate(gameTime);

            if (timeElapsed < transitionTime)
            {
                MoveTo(Vector2.Lerp(startingPosition, destination, (float)(timeElapsed / transitionTime)));
                timeElapsed += gameTime.ElapsedGameTime.TotalSeconds;

                if (timeElapsed > transitionTime)
                {
                    MoveTo(destination);
                    OnPositionChanged?.Invoke(Position);
                }
            }

        }
    }

}