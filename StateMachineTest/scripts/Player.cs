using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class Player : Creature
    {
        private int currentLives;
        private int initLives;
        private int score;

        public Player(Vector2 position, int lives, Level level, Rectangle rect, float speed, Audio audio) 
            : base(position, level, rect, speed, audio)        //constructor initialises variables
        {
            currentLives = lives;
            initLives = currentLives;
            score = 0;
        }

        public int GetLives()
        {
            return currentLives;            //returns lives remaining
        }

        public int GetScore()
        {
            return score;            //returns current score
        }

        public void ReduceLives()
        {
            currentLives -= 1;              //decrements player lives variable
        }

        public void ResetLives()
        {
            currentLives = initLives;       //resets amount of lives to initial amount
        }

    }
}
