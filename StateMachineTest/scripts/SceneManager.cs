using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Security.Policy;

namespace StateMachineTest.scripts
{

    enum E_Gamestates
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

        public SceneManager(Vector2 screenDimensions)
        {
            e_scene = E_Gamestates.menu; //constructs these objects
            play = new PlayGame();
            gameover = new GameOver();

        }

        public void Update(Game1 game, GameTime time) 
        {
            double deltatime = time.ElapsedGameTime.TotalSeconds;

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value

                case E_Gamestates.menu:
                    SwitchState(menu.Update(game));
                    break;
                case E_Gamestates.play:
                    SwitchState(play.Update(game));
                    break;
                case E_Gamestates.gameover:
                    SwitchState(gameover.Update(deltatime));
                    break;
            }
        }

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch) //used to set the clear colour
        {
            spriteBatch.Begin();

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value

                case E_Gamestates.menu:
                    menu.Draw(graphics);
                    break;
                case E_Gamestates.play:
                    play.Draw(graphics, spriteBatch);
                    break;
                case E_Gamestates.gameover:
                    gameover.Draw(graphics);
                    break;
            }

            spriteBatch.End();
        }

        private void SwitchState(E_Gamestates state) //method for reading the games current state
        {
            e_scene = state;
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphics)
        {
            play.LoadContent(cm, graphics);
            menu = new Menu(play.GetScreenWH());
        }
    }
}
