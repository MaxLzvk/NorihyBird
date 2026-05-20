using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace NorihyBird
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Texture2D pixel;
        private SpriteFont font;

        private GameState state;

        private List<Bird> birds;
        private int playerCount;
        private List<PipePair> pipes;
        private ScoreManager scoreManager;
        private Menu menu;

        private Random random;
        private KeyboardState oldKeyboard;
        private MouseState oldMouse;

        private static readonly Color[] PlayerColors = { Color.Yellow, Color.Cyan, Color.Orange, Color.Red };
        private static readonly int[] PlayerStartX = { 100, 140, 180, 220 };
        private static readonly int[] PlayerStartY = { 220, 220, 220, 220 };

        private const int ScreenWidth = 800;
        private const int ScreenHeight = 480;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            graphics.PreferredBackBufferWidth = ScreenWidth;
            graphics.PreferredBackBufferHeight = ScreenHeight;
        }

        protected override void Initialize()
        {
            birds = new List<Bird>();
            pipes = new List<PipePair>();
            scoreManager = new ScoreManager();
            menu = new Menu();
            random = new Random();

            state = GameState.Menu;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] {Color.White});

            font = Content.Load<SpriteFont>("Font");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            KeyboardState keyboard = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            bool spacePressed  = keyboard.IsKeyDown(Keys.Space) && oldKeyboard.IsKeyUp(Keys.Space);
            bool mPressed = keyboard.IsKeyDown(Keys.M) && oldKeyboard.IsKeyUp(Keys.M);
            bool upPressed     = keyboard.IsKeyDown(Keys.Up)    && oldKeyboard.IsKeyUp(Keys.Up);
            bool wPressed      = keyboard.IsKeyDown(Keys.W)     && oldKeyboard.IsKeyUp(Keys.W);
            bool lmbPressed    = mouse.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released;
            bool key1Pressed   = keyboard.IsKeyDown(Keys.D1)    && oldKeyboard.IsKeyUp(Keys.D1);
            bool key2Pressed   = keyboard.IsKeyDown(Keys.D2)    && oldKeyboard.IsKeyUp(Keys.D2);
            bool key3Pressed   = keyboard.IsKeyDown(Keys.D3)    && oldKeyboard.IsKeyUp(Keys.D3);
            bool key4Pressed   = keyboard.IsKeyDown(Keys.D4)    && oldKeyboard.IsKeyUp(Keys.D4);

            switch (state)
            {
                case GameState.Menu:
                    if (key1Pressed)      StartGame(1);
                    else if (key2Pressed) StartGame(2);
                    else if (key3Pressed) StartGame(3);
                    else if (key4Pressed) StartGame(4);
                    break;

                case GameState.Playing:
                    if (playerCount >= 1 && spacePressed) birds[0].Flap();
                    if (playerCount >= 2 && upPressed)    birds[1].Flap();
                    if (playerCount >= 3 && wPressed)     birds[2].Flap();
                    if (playerCount >= 4 && lmbPressed)   birds[3].Flap();
                    UpdateGame();
                    break;

                case GameState.GameOver:
                    if (keyboard.IsKeyDown(Keys.M) && oldKeyboard.IsKeyUp(Keys.M))
                        state = GameState.Menu;
                    else if (keyboard.IsKeyDown(Keys.R) && oldKeyboard.IsKeyUp(Keys.R))
                        StartGame(playerCount);
                    break;
            }

            oldKeyboard = keyboard;
            oldMouse = mouse;
            base.Update(gameTime);
        }

        private void StartGame(int count)
        {
            playerCount = count;
            birds.Clear();
            for (int i = 0; i < count; i++)
                birds.Add(new Bird(PlayerStartX[i], PlayerStartY[i], PlayerColors[i]));

            scoreManager.Reset();
            pipes.Clear();
            AddPipe(ScreenWidth + 200);
            AddPipe(ScreenWidth + 500);
            AddPipe(ScreenWidth + 800);
            state = GameState.Playing;
        }

        private void UpdateGame()
        {
            foreach (Bird b in birds)
                b.Update();

            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                pipes[i].Update();

                foreach (Bird b in birds)
                {
                    if (b.IsAlive && pipes[i].CollidesWith(b.Hitbox))
                        b.IsAlive = false;
                }

                if (pipes[i].PassedBird(birds[0].Hitbox) && !pipes[i].Scored)
                {
                    pipes[i].Scored = true;
                    scoreManager.AddPoint();
                }

                if (pipes[i].isOffscreen())
                {
                    pipes.RemoveAt(i);
                    AddPipe(ScreenWidth + 200);
                }
            }

            foreach (Bird b in birds)
            {
                if (b.IsAlive && (b.Hitbox.Top < 0 || b.Hitbox.Bottom > ScreenHeight))
                    b.IsAlive = false;
            }

            foreach (Bird b in birds)
                if (!b.IsAlive) { state = GameState.GameOver; break; }
        }

        private void AddPipe(int x)
        {
            int gapY = random.Next(100, 300);
            pipes.Add(new PipePair(x, gapY));
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            if (state == GameState.Menu)
            {
                menu.DrawMainMenu(spriteBatch, font);
            } else
            {
                foreach (PipePair pipe in pipes)
                    pipe.Draw(spriteBatch, pixel);

                foreach (Bird b in birds)
                    b.Draw(spriteBatch, pixel);

                scoreManager.Draw(spriteBatch, font);

                if (state == GameState.GameOver)
                {
                    menu.DrawGameOver(spriteBatch, font, scoreManager.Score);
                }
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
