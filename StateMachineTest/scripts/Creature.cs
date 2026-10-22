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
        protected Level currentLevel;
        protected Rectangle spriteDim;
        protected float moveSpeed;

        public Creature(Vector2 position, Level level, Rectangle rect, float speed) 
        {
            currentPos = position;
            initPos = currentPos;
            currentLevel = level;
            spriteDim = rect;
            moveSpeed = speed;
        }

        public virtual void Up()
        {
            Vector2 newPos = currentPos;
            newPos.Y -= moveSpeed;
            float left = newPos.X;
            float top = newPos.Y;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsWall(left, top) || currentLevel.IsWall(right, top))
            {

            }
            else
            {
                currentPos = newPos;
            }
            
        }

        public virtual void Down()
        {
            Vector2 newPos = currentPos;
            newPos.Y += moveSpeed;
            float left = newPos.X;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsWall(left, bottom) || currentLevel.IsWall(right, bottom))
            {

            }
            else
            {
                currentPos = newPos;
            }
        }

        public virtual void Left()
        {
            Vector2 newPos = currentPos;
            newPos.X -= moveSpeed;
            float left = newPos.X;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float top = newPos.Y;

            if (currentLevel.IsWall(left, top) || currentLevel.IsWall(left, bottom))
            {

            }
            else
            {
                currentPos = newPos;
            }
        }

        public virtual void Right()
        {
            Vector2 newPos = currentPos;
            newPos.X += moveSpeed;
            float top = newPos.Y;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsWall(right, top) || currentLevel.IsWall(right, bottom))
            {

            }
            else
            {
                currentPos = newPos;
            }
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

        protected int GetWidth()
        {
            return spriteDim.Width;
        }

        protected int GetHeight()
        {
            return spriteDim.Height;
        }

        public bool CollidesWith(Creature creature)
        {
            if (currentPos.X <= creature.currentPos.X + creature.GetWidth() - 1 && 
                currentPos.X + GetWidth() - 1 >= creature.currentPos.X &&
                currentPos.Y <= creature.currentPos.Y + creature.GetHeight() - 1 &&
                currentPos.Y + GetHeight() - 1 >= creature.currentPos.Y)
            {
                return true;
            }

            return false;
        }

    }
}
