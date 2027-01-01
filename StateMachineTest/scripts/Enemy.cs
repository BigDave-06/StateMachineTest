using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class Enemy : Creature
    {



        public Enemy(Vector2 position, Level level, Rectangle rect, float speed, Audio audio) 
            : base(position, level, rect, speed, audio)
        {
            
        }

        public void Chase(Player player)
        {
            Vector2 playerPos = player.GetCurrentPos();         //moves the enemy toward the players current position

            if (playerPos.X > currentPos.X)
            {
                Right(1, 0.1f);
                SetAnimState(AnimStates.Right);
            }
            else if (playerPos.X < currentPos.X)
            {
                Left(1, 0.1f);
                SetAnimState(AnimStates.Left);
            }

            if (playerPos.Y > currentPos.Y)
            {
                Down((int)moveSpeed);

                if (playerPos.X == currentPos.X)
                {
                    SetAnimState(AnimStates.Down);
                }
            }
            else if (playerPos.Y < currentPos.Y)
            {
                Up((int)moveSpeed);

                if (playerPos.X == currentPos.X)
                {
                    SetAnimState(AnimStates.Up);
                }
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
