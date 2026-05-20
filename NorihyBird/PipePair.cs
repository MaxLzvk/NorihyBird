using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.IO;


namespace NorihyBird
{
    public class PipePair
    {
        public Rectangle TopPipe;
        public Rectangle BottomPipe;
        public bool Scored;

        private const int PipeWidth = 60;
        private const int GapSize = 130;
        private const int Speed = 5;
        private const int ScreenHeight = 480;

        public PipePair(int x, int gapY)
        {
            TopPipe = new Rectangle(x, 0, PipeWidth, gapY);
            BottomPipe = new Rectangle(x, gapY + GapSize, PipeWidth, ScreenHeight - gapY - GapSize);
            Scored = false;
        }

        public void Update()
        {
            TopPipe.X -= Speed;
            BottomPipe.X -= Speed;
        }

        public bool isOffscreen()
        {
            return TopPipe.Right < 0;
        }

        public bool CollidesWith(Rectangle bird)
        {
            return bird.Intersects(TopPipe) || bird.Intersects(BottomPipe);
        }

        public bool PassedBird(Rectangle bird)
        {
            return !Scored && TopPipe.Right < bird.Left;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
        {
            spriteBatch.Draw(pixel, TopPipe, Color.Green);
            spriteBatch.Draw(pixel, BottomPipe, Color.Green);
        }
    }
}
