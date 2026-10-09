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

        public Player(Vector2 position, int lives) : base(position) //constructor initialises variables
        {
            currentLives = lives;
            initLives = currentLives;
            score = 0;
        }

        public int GetLives()
        {
            return currentLives;
        }

        public void ReduceLives()
        {
            currentLives -= 1;
        }

        public void ResetLives()
        {
            currentLives = initLives;
        }

        public override void Up()
        {
            currentPos.Y -= 2;
        }

        public override void Down()
        {
            currentPos.Y += 2;
        }

        public override void Left()
        {
            currentPos.X -= 2;
        }

        public override void Right()
        {
            currentPos.X += 2;
        }
    }
}
