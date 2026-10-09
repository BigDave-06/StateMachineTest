using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace StateMachineTest.scripts
{
    internal class Creature
    {
        protected Vector2 initPos;
        protected Vector2 currentPos;
        protected Texture2D sprite;

        public Creature(Vector2 position) 
        {
            currentPos = position;
            initPos = currentPos;
        }

        public virtual void Up()
        {
            currentPos.Y -= 1;
        }

        public virtual void Down()
        {
            currentPos.Y += 1;
        }

        public virtual void Left()
        {
            currentPos.X -= 1;
        }

        public virtual void Right()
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

        public void LoadContent(ContentManager cm, string name)
        {
            sprite = cm.Load<Texture2D>(name);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle rect)
        {
            spriteBatch.Draw(sprite, currentPos, rect, Color.White);
        }
    }
}
