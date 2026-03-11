using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NotAnotherClone
{
    public abstract class GameObject : IStateable
    {
        private Vector2 position;
        private Game1 game;
        private bool isHidden;
        private bool destroyNextFrame;
        private IState currentState;
        private Layer layer = Layer.Default;
        private readonly List<IComponent> components = new List<IComponent>();

        private static readonly List<GameObject> gameObjects = new List<GameObject>();

        public event Action<IState> OnStateUpdate;

        public Layer Layer {get => layer; set => layer = value; }
        public bool IsHidden => isHidden;
        public Vector2 Position => position;

        public virtual IState CurrentState
        {
            get
            {
                if (currentState == null) currentState = new IdleState(this);
                return currentState;
            }

            set
            {
                if (currentState != null && currentState != value) currentState.OnEnd();
                if (currentState != value) value.OnStart();
                currentState = value;
                OnStateUpdate?.Invoke(currentState);
            }
        }

        public static List<GameObject> GetGameObjects<T>() where T : GameObject
        {
            return gameObjects.Where(x => !x.IsHidden && x is T).ToList();
        }

        /*
         * This method will tell the game that your game object wants to be
         * notified if draw or updates is called, mainly used when you create 
         * a new game object
         */
        protected void SubscribeToGameEvents(Game1 game)
        {
            LayerManager.Subscribe(this, layer);

            game.OnGameplayUpdate += HandleUpdate;
            game.OnRestart += DestroySelf;

            gameObjects.Add(this);

            this.game = game;
        }

        /*
         * This method will tell the game that your game object wants to no longer be
         * notified if draw or updates is called, mainly used when you destroy 
         * a game object so that it can be garbage collected
         */
        private void UnsubscribeToGameEvents()
        {
            if (game == null) return;

            LayerManager.Unsubscribe(this, layer);
            game.OnGameplayUpdate -= HandleUpdate;
            game.OnRestart -= DestroySelf;

            gameObjects.Remove(this);

            game = null;
        }

        public void ToggleHide(bool shouldHide)
        {
            isHidden = shouldHide;
        }

        public void AddComponent(IComponent component)
        {
            component.Initalize(this);
            components.Add(component);
        }

        public void RemoveComponent(IComponent component)
        {
            if (!components.Contains(component)) return;
            component.OnDestroy();
            components.Remove(component);
        }

        public IComponent GetComponent<T>() where T : IComponent
        {
            return TryGetComponent(out T comp) ? comp : null;
        }

        public bool TryGetComponent<T>(out T component) where T : IComponent
        {
            component = (T)components.Where(component => component is T).FirstOrDefault();
            return component != null;
        }

        public bool TryGetComponents<T>(out List<T> component) where T : IComponent
        {
            component = components.Where(component => component is T).Select(c => (T)c).ToList();
            return component.Count > 0;
        }

        protected void SetStartingPosition(Vector2 startingPosition)
        {
            position = startingPosition;
        }

        public void MoveTo(Vector2 newPosition)
        {
            position = newPosition;
        }

        protected virtual void OnUpdate(GameTime gameTime) { }

        private void HandleUpdate(GameTime gameTime)
        {
            OnUpdate(gameTime);

            components.ForEach(component => component.OnUpdate(gameTime));

            if (destroyNextFrame)
            {
                HandleDestroySelf();
            }
        }

        public void DrawGameObject()
        {
            if (game == null) return; // If being destroyed
                                      // This will cause UI to be drawn if game is paused otherwise draw other layers


            //if (game.GamePaused != (Layer == Layer.PauseUI || Layer == Layer.PauseUIBackground)) return;

            if (game.WinScreen != (Layer == Layer.Credits)) return;

            if (game.GamePaused != (Layer == Layer.PauseUI || Layer == Layer.PauseUIBackground)) return;

            if (game.DeathScreen != (Layer == Layer.DeathUI || Layer == Layer.DeathUIBackground)) return;

            OnDraw();
            DrawComponents();
        }

        protected virtual void OnDraw() { }
        private void DrawComponents()
        {
            components.ForEach(component => component.OnDraw());
        }

        public virtual void DestroySelf()
        {
            destroyNextFrame = true;
        }

        private void HandleDestroySelf()
        {
            UnsubscribeToGameEvents();
            components.ForEach(component => component.OnDestroy());
            components.Clear();
        }
    }
}