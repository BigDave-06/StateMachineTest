using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StateMachineTest.scripts
{
    internal class Enemy : Creature
    {



        public Enemy(Vector2 position) : base(position)
        {
            
        }

        public void Chase()
        {

        }

        public bool Caught()
        {
            return false;
        }
    }
}
