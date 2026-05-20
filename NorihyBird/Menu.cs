using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace NorihyBird
{
    public class Menu
    {
        public void DrawMainMenu(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.DrawString(font, "Norihy Bird", new Vector2(170, 100), Color.White);
            spriteBatch.DrawString(font, "[1] - 1 Player   (SPACE to flap)", new Vector2(130, 190), Color.Yellow);
            spriteBatch.DrawString(font, "[2] - 2 Players  (SPACE / UP)", new Vector2(130, 225), Color.Cyan);
            spriteBatch.DrawString(font, "[3] - 3 Players  (SPACE / UP / W)", new Vector2(130, 260), Color.Orange);
            spriteBatch.DrawString(font, "[4] - 4 Players  (SPACE / UP / W / LMB)", new Vector2(130, 295), Color.Red);
        }

        public void DrawGameOver(SpriteBatch spriteBatch, SpriteFont font, int score)
        {
            spriteBatch.DrawString(font, "GAME OVER", new Vector2(180, 150), Color.Red);
            spriteBatch.DrawString(font, "Final Score: " + score, new Vector2(160, 210), Color.White);
            spriteBatch.DrawString(font, "[M] - Menu   [R] - Restart", new Vector2(195, 270), Color.White);
        }
    }
}
