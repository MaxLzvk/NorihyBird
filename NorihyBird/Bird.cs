using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace NorihyBird
{
    internal class Bird
    {
        public Rectangle Hitbox;
        public bool IsAlive;
        private float _velocity;
        private readonly Color _color;
        private readonly int _startX;
        private readonly int _startY;

        private const float Gravity = 0.4f;
        private const float FlapPower = -7;

        public Bird(int startX, int startY, Color color)
        {
            _startX = startX;
            _startY = startY;
            _color = color;
            Reset();
        }

        public void Reset()
        {
            Hitbox = new Rectangle(_startX, _startY, 32, 32);
            _velocity = 0;
            IsAlive = true;
        }

        public void Flap()
        {
            if (IsAlive)
                _velocity = FlapPower;
        }

        public void Update()
        {
            if (!IsAlive) return;
            _velocity += Gravity;
            Hitbox.Y += (int)_velocity;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
        {
            if (IsAlive)
                spriteBatch.Draw(pixel, Hitbox, _color);
        }
    }
}
