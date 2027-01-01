using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StateMachineTest.scripts;

namespace StateMachineTest
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SceneManager _sceneManager;
        Vector2 screenWH;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);            //defines root location, and sets cursor visible
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            _sceneManager = new SceneManager(screenWH);         //defines the scene manager

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);        

            _sceneManager.LoadContent(Content, _graphics, GraphicsDevice);          //loads the graphics device and sprite variables for rendering

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            //if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                //Exit();

            // TODO: Add your update logic here

            _sceneManager.Update(this, gameTime, _graphics, GraphicsDevice);       //advances gametime every tick

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);         //sets background colour

            // TODO: Add your drawing code here

            _sceneManager.Draw(GraphicsDevice, _spriteBatch, _graphics);       //renders sprites, and graphics device variables

            base.Draw(gameTime);
        }
    }
}
