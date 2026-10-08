using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Security.Cryptography.X509Certificates;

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

            menu = new Menu(screenDimensions);
            play = new PlayGame();
            gameover = new GameOver();

        }

        public void Update(Game1 game, GameTime time) 
        {

        }

        public void Draw(GraphicsDevice graphics) //used to set the clear colour
        {

        }

        private void SwitchState(E_Gamestates state) //method for reading the games current state
        {
            e_scene = state;
        }

    }
}
