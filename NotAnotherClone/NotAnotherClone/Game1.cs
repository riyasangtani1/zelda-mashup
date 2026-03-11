using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Diagnostics;

namespace NotAnotherClone
{
    public class Game1 : Game
    {
        private Action onDraw;
        private Action<GameTime> onUpdate;
        private Action onRestart;

        private readonly GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private ILink player;

        public ILink Player { get => player; set { player = value; } }

        public Action OnRestart { get => onRestart; set => onRestart = value; }
        public Action<GameTime> OnGameplayUpdate { get => onUpdate; set => onUpdate = value; }
        public Action OnDraw { get => onDraw; set => onDraw = value; }

        private IController gameplayKeyboardController;
        private IController UIKeyboardController;
        private IController mouseController;
        private IController DeathScreenKeyboardController;

        private Vector2 screenSize;

        private enum mode
        {
            gameplay,
            pause,
            death,
            win,
        }

        private mode currentMode;

        public void SwitchToPauseScreen() => currentMode = mode.pause;
        public void SwitchToGameplay() => currentMode = mode.gameplay;
        public void SwitchToDeathScreen() => currentMode = mode.death;
        public void SwitchToWinScreen() => currentMode = mode.win;

        public bool GamePaused => currentMode == mode.pause;
        public bool DeathScreen => currentMode == mode.death;
        public bool WinScreen => currentMode == mode.win;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferHeight += 164;
            _graphics.ApplyChanges();

            screenSize.X = _graphics.PreferredBackBufferWidth;
            screenSize.Y = _graphics.PreferredBackBufferHeight;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            base.Initialize();

        }

        private void SetupGame()
        {
            Credits.ResetCredits();


            SwitchToPauseScreen();
            MainCamera.Self.InitializeCamera(this);
            MainCamera.Self.MoveTo(Vector2.Zero);

            _ = new TitleScreenDisplay(this, Layer.PauseUIBackground);
            UIKeyboardController = new KeyboardController(new PauseScreenMapping(this));
        }

        private void LoadStartingLevel()
        {
            SwitchToGameplay();

            MainCamera.Self.InitializeCamera(this);
            MainCamera.Self.MoveTo(Vector2.Zero);

            LevelFactory.Instance.LoadLevelsIntoGame(this);
            UIDisplayCreator.CreateDisplay(this);
            UIDisplayCreator.CreateDeathDisplay(this);

            InventoryTracker.Reset();

            gameplayKeyboardController = new KeyboardController(new GameplayMapping(this));
            UIKeyboardController = new KeyboardController(new UIMapping(this));
            DeathScreenKeyboardController = new KeyboardController(new UIDeathMapping(this));
            mouseController = new MouseController(this);
        }

        public void RestartGame()
        {
            OnRestart?.Invoke();
            LoadStartingLevel();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            SoundEffects.Instance.LoadMusic(Content);
            BackgroundMusic.Instance.LoadMusic(Content);
            SpriteFactory.Instance.LoadAllTextures(Content);
            SpriteFactory.Instance.SetSpriteBatch(_spriteBatch);
            LevelFactory.Instance.LoadLevelsFromFile(Content);


            SetupGame();
        }

        protected override void Update(GameTime gameTime)
        {
            base.Update(gameTime);


            switch (currentMode)
            {
                case mode.gameplay:
                    gameplayKeyboardController.HandleInput();
                    mouseController.HandleInput();
                    OnGameplayUpdate?.Invoke(gameTime);
                    BackgroundMusic.ContinueMusic();
                    break;
                case mode.pause:
                    UIKeyboardController.HandleInput();
                    BackgroundMusic.PauseMusic();
                    break;
                case mode.death:
                    DeathScreenKeyboardController.HandleInput();
                    break;
                case mode.win:
                    DeathScreenKeyboardController.HandleInput();
                    Credits.RollCredits();
                    break;
                default:
                    Debug.Assert(false);
                    //mode not recognized, something has gone wrong
                    break;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            var screenColor = Color.Black;

            switch (currentMode)
            {
                case mode.gameplay:
                    screenColor = Color.SandyBrown;
                    break;
                case mode.pause:
                    screenColor = Color.Black;
                    break;
                case mode.death:
                case mode.win:
                    screenColor = Color.Black;
                    break;
                default:
                    Debug.Assert(false);
                    //mode not recognized, something has gone wrong
                    break;
            }


            GraphicsDevice.Clear(screenColor);

            _spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp, // Nearest Neighbor Zoom, other params are defaults
                                         //helps with graphics of sprites
                DepthStencilState.None,
                RasterizerState.CullCounterClockwise
            );

            // Notifies game objects that a draw call has been made by the game
            // this helps the sprite renderes know that they would now display an
            // image to the screen since a new sprite batch has started
            LayerManager.DrawGameObjects();


            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

