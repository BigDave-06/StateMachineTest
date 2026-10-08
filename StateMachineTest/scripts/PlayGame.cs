using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class PlayGame
    {


        public E_Gamestates Update(Game1 game) //Input checks
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                return E_Gamestates.menu;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Q))
            {
                return E_Gamestates.gameover;
            }

            return E_Gamestates.play;
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.Aquamarine);
        }
    }
}
