using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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
            e_scene = E_Gamestates.menu;

            menu = new Menu(screenDimensions); //constructs these objects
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

        public void Draw(GraphicsDevice graphics) //used to set the clear colour
        {
            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value

                case E_Gamestates.menu:
                    menu.Draw(graphics);
                    break;
                case E_Gamestates.play:
                    play.Draw(graphics);
                    break;
                case E_Gamestates.gameover:
                    gameover.Draw(graphics);
                    break;
            }
        }

        private void SwitchState(E_Gamestates state) //method for reading the games current state
        {
            e_scene = state;
        }

    }
}
