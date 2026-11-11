using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class Enemy : Creature
    {



        public Enemy(Vector2 position, Level level, Rectangle rect, float speed) : base(position, level, rect, speed)
        {
            
        }

        public void Chase(Player player)
        {
            Vector2 playerPos = player.GetCurrentPos();         //moves the enemy toward the players current position

            if (playerPos.X > currentPos.X)
            {
                Right();
            }
            else if (playerPos.X < currentPos.X)
            {
                Left();
            }

            if (playerPos.Y > currentPos.Y)
            {
                Down((int)moveSpeed);
            }
            else if (playerPos.Y < currentPos.Y)
            {
                Up((int)moveSpeed);
            }
        }

        /* public bool Caught(Player player)
        {
            Vector2 playerPos = player.GetCurrentPos();

            if (playerPos == currentPos)
            {
                return true;
            }
            
            return false;
        } */
    }
}
