using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class Creature
    {
        protected Vector2 initPos;
        protected Vector2 currentPos;

        public Creature(Vector2 position) 
        {
            currentPos = position;
            initPos = currentPos;
        }

        public void Up()
        {
            currentPos.Y -= 1;
        }

        public void Down()
        {
            currentPos.Y += 1;
        }

        public void Left()
        {
            currentPos.X -= 1;
        }

        public void Right()
        {
            currentPos.X += 1;
        }

        public Vector2 GetCurrentPos()
        {
            return currentPos;
        }

        public void ResetPos()
        {
            currentPos = initPos;
        }
    }
}
