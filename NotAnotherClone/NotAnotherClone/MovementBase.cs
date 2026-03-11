using Microsoft.Xna.Framework;

namespace NotAnotherClone
{
    public abstract class MovementBase : IComponent
    {
        private float moveSpeed = 80;
        protected float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

        public abstract void Initalize(GameObject gameObject);

        public virtual void OnDraw()
        {
        }

        public void SetSpeed(int speed)
        {
            this.MoveSpeed = speed;
        }

        public abstract void OnUpdate(GameTime gameTime);

        public abstract void OnDestroy();
    }
}