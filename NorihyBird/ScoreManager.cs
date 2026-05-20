using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NorihyBird
{
    public class ScoreManager
    {
        public int Score { get; private set; }

        public void Reset()
        {
            Score = 0;
        }

        public void AddPoint()
        {
            Score++;
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.DrawString(font, "Score: " + Score, new Vector2(10, 10), Color.White);
        }
    }
}
