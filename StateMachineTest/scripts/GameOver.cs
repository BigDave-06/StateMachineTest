using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class GameOver
    {
        private double timeLimit;
        private double totalTime;

        public GameOver()
        {
            totalTime = 0.0f;           //defines the length and cooldown of gameover screen
            timeLimit = 5.0f;
        }

        public E_Gamestates Update(double deltatime) //creates time limit for length of gameover screen
        {
            totalTime += deltatime;

            if (totalTime >= timeLimit)
            {
                totalTime = 0.0f;

                return E_Gamestates.menu;
            }

            else
            {
                return E_Gamestates.gameover;
            }
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.Black);                    //sets the background colour
        }
    }
}
