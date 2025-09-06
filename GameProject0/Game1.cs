using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameProject0
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Texture2D backgroundTexture;
        private SpriteFont spriteFont;

        private Texture2D head;
        private Texture2D pupil1;
        private Texture2D pupil2;

        private Vector2 eyePosition1 = new Vector2(797, 910);
        private Vector2 eyePosition2 = new Vector2(956, 910);

        private Vector2 leftPupil;
        private Vector2 rightPupil;

        private float pupilMaxDistance = 18;

        private Texture2D titleBaner;
        private Texture2D startButton;
        private Texture2D settingsButton;

        /// <summary>
        /// A game that's just a title screen
        /// </summary>
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        /// <summary>
        /// Initializes the game 
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            graphics.PreferredBackBufferWidth = 1800;
            graphics.PreferredBackBufferHeight = 1000;
            graphics.ApplyChanges();


            base.Initialize();
        }

        /// <summary>
        /// Loads content for the game
        /// </summary>
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            backgroundTexture = Content.Load<Texture2D>("background");

            // TODO: use this.Content to load your game content here
            head = Content.Load<Texture2D>("head");
            pupil1 = Content.Load<Texture2D>("pupil");
            pupil2 = Content.Load<Texture2D>("pupil");

            titleBaner = Content.Load<Texture2D>("titleBaner");
            startButton = Content.Load<Texture2D>("button");
            settingsButton = Content.Load<Texture2D>("button");

            spriteFont = Content.Load<SpriteFont>("bangers");
        }

        /// <summary>
        /// Updates the game world
        /// </summary>
        /// <param name="gameTime">The game time</param>
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            MouseState mouse = Mouse.GetState();
            Vector2 mousePosition = new Vector2(mouse.X, mouse.Y);
            Vector2 direction1 = mousePosition - eyePosition1;
            Vector2 direction2 = mousePosition - eyePosition2;
            if (direction1 != Vector2.Zero) 
            {
                direction1.Normalize();
            }
            leftPupil = direction1 * pupilMaxDistance;
            if (direction2 != Vector2.Zero)
            {
                direction2.Normalize();
            }
            rightPupil = direction2 * pupilMaxDistance;

            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            base.Update(gameTime);
        }

        /// <summary>
        /// Draws the game world
        /// </summary>
        /// <param name="gameTime">The game time</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            Rectangle screenBounds = GraphicsDevice.Viewport.Bounds;
            spriteBatch.Draw(backgroundTexture, screenBounds, Color.White);

            spriteBatch.Draw(head, new Vector2(650, 40), Color.White);
            Vector2 pupilOrigin = new Vector2(pupil1.Width/2, pupil1.Height/2);
            spriteBatch.Draw(pupil1, eyePosition1 + leftPupil, Color.Black);
            spriteBatch.Draw(pupil2, eyePosition2 + rightPupil, Color.Black);

            spriteBatch.Draw(titleBaner, new Vector2(450, 50), Color.White);
            spriteBatch.Draw(startButton, new Vector2(300, 425), Color.White);
            spriteBatch.Draw(settingsButton, new Vector2(1175, 425), Color.White);
                        
            spriteBatch.DrawString(spriteFont, "Press ESC\nTo Exit", new Vector2(30, 30), Color.Black);
            spriteBatch.DrawString(spriteFont, "Start", new Vector2(390, 460), Color.LightGreen);
            spriteBatch.DrawString(spriteFont, "Settings", new Vector2(1235, 460), Color.LightGreen);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
