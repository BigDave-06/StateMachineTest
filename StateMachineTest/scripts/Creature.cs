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
        protected bool isJumping;
        protected int maxH;
        protected int currentH;

        public Creature(Vector2 position, Level level, Rectangle rect, float speed) 
        {
            currentPos = position;                  //defines variables to be inherited by all creature child classes
            initPos = currentPos;
            currentLevel = level;
            spriteDim = rect;
            moveSpeed = speed;
            isJumping = false;
            maxH = 170;
            currentH = 0;
        }

        public virtual void Up(int speed)
        {
            Vector2 newPos = currentPos;                //up movement logic, runs wall collision checks with a temporary value
            newPos.Y -= speed;
            float left = newPos.X;
            float top = newPos.Y;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsWall(left, top) || currentLevel.IsWall(right, top))
            {

            }
            else
            {
                currentPos = newPos;
                
                if (isJumping == true)
                {
                    isJumping = false;
                }
            }
            
        }

        public virtual void Down()
        {
            Vector2 newPos = currentPos;                //down movement logic, runs wall collision checks with a temporary value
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
            Vector2 newPos = currentPos;            //left movement logic, runs wall collision checks with a temporary value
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
            Vector2 newPos = currentPos;            //right movement logic, runs wall collision checks with a temporary value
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
            return currentPos;              //gets current positions
        }

        public void ResetPos()
        {
            currentPos = initPos;           //resets position to startpoint
        }

        public void LoadContent(ContentManager cm, string name)
        {
            sprite = cm.Load<Texture2D>(name);                      //loads sprite texture for inherited classes
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle rect)
        {
            spriteBatch.Draw(sprite, currentPos, rect, Color.White);    //draws loaded sprites
        }

        protected int GetWidth()
        {
            return spriteDim.Width;         //gets the width of a single sprite
        }

        protected int GetHeight()
        {
            return spriteDim.Height;        //gets the height of a single sprite
        }

        public bool CollidesWith(Creature creature)
        {
            if (currentPos.X <= creature.currentPos.X + creature.GetWidth() - 1 &&          //runs AABB collision checks (tut 8)
                currentPos.X + GetWidth() - 1 >= creature.currentPos.X &&
                currentPos.Y <= creature.currentPos.Y + creature.GetHeight() - 1 &&
                currentPos.Y + GetHeight() - 1 >= creature.currentPos.Y)
            {
                return true;
            }

            return false;
        }

        protected void SetIsJumping()
        {

        }

        protected void JumpOrFall()
        {
            if (isJumping == true)
            {
                Up();
                currentH =+ speed;

                if (currentH >= maxH)
                { 
                    isJumping = false; 
                }
            }

            else
            {
                Down();
            }
                
        }

    }
}
