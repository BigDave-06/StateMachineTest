using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Security.Policy;

namespace StateMachineTest.scripts
{

    enum E_Gamestates //the different states the game can be in
    {
        menu,
        play,
        gameover
    }

    internal class SceneManager
    {
        private E_Gamestates e_scene;
        private Menu menu;
        private PlayGame play;
        private GameOver gameover;
        private HUD hud;
        private Audio audio;
        private ContentManager contentManager;

        public SceneManager(Vector2 screenDimensions, ContentManager cm)
        {
            contentManager = cm;
            audio = new Audio(contentManager);
            
            e_scene = E_Gamestates.menu;  //constructs these objects to be called on
            play = new PlayGame(audio);
            gameover = new GameOver(audio);
            hud = new HUD();
        }

        public void Update(Game1 game, GameTime time, GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            double deltatime = time.ElapsedGameTime.TotalSeconds;

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value

                case E_Gamestates.menu: 
                    SwitchState(menu.Update(game));
                    hud.SetMessage("This is the Menu screen, Welcome");
                    break;
                case E_Gamestates.play:
                    SwitchState(play.Update(game, deltatime, graphics, graphicsDevice));              //tutorial-6, adds text to each scene
                    break;
                case E_Gamestates.gameover:
                    SwitchState(gameover.Update(deltatime));
                    hud.SetMessage("This is the Game Over screen, You're Dead!");
                    break;
            }
        }

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch, GraphicsDeviceManager graphicsManager) //used to set the clear colour
        {

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value, as well as drawing the font in eache respective scene

                case E_Gamestates.menu:
                    spriteBatch.Begin();
                    menu.Draw(graphics);
                    hud.DrawString(spriteBatch, new Vector2((graphicsManager.PreferredBackBufferWidth / 3) - 256, 0), Color.Purple, 0.5f);
                    spriteBatch.End();
                    break;
                case E_Gamestates.play:
                    play.Draw(graphics, spriteBatch, hud, graphicsManager);
                    break;
                case E_Gamestates.gameover:
                    spriteBatch.Begin();
                    gameover.Draw(graphics);
                    hud.DrawString(spriteBatch, new Vector2((graphicsManager.PreferredBackBufferWidth / 3) - 256, 0), Color.White, 0.5f);
                    spriteBatch.End();
                    break;
            }

        }

        private void SwitchState(E_Gamestates state) //method for reading the games current state
        {
            e_scene = state;
        }

        public void LoadContent(GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            play.LoadContent(contentManager, graphics, graphicsDevice);                 //loads content from the content manager, such as my font
            hud.LoadContent(contentManager);
            menu = new Menu(new Vector2(graphics.PreferredBackBufferWidth, graphics.PreferredBackBufferHeight), audio);
        }

    }
}
