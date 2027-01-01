using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace StateMachineTest.scripts
{
    internal class Creature
    {
        public enum AnimStates
        {
            Left,
            Right,
            Up,
            Down,
            Idle
        }

        protected Vector2 initPos;
        protected Vector2 currentPos;
        protected Texture2D sprite;
        protected Level currentLevel;
        protected Rectangle spriteDim;
        protected float moveSpeed;
        protected bool isJumping;
        protected int maxH;
        protected int currentH;
        private int animFrameIndex;
        private double currentFrameTime;
        private double frameTimeLimit;
        private AnimStates currentAnimState;
        private bool canScroll;
        private Audio audio;

        public Creature(Vector2 position, Level level, Rectangle rect, float speed, Audio audio) 
        {
            currentPos = position;                  //defines variables to be inherited by all creature child classes
            initPos = currentPos;
            currentLevel = level;
            spriteDim = rect;
            moveSpeed = speed;
            isJumping = false;
            maxH = 150;
            currentH = 0;
            animFrameIndex = 0;
            currentFrameTime = 0.0f;
            frameTimeLimit = 0.05f;
            currentAnimState = AnimStates.Idle;
            canScroll = false;
            this.audio = audio;
        }

        public virtual void Up(int speed)
        {
            Vector2 newPos = currentPos;                //up movement logic, runs wall collision checks with a temporary value
            newPos.Y -= speed;
            float left = newPos.X;
            float top = newPos.Y;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsTile(left, top, 'W') || currentLevel.IsTile(right, top, 'W'))    //detects if a wall is above the player, if true
            {                                                                                   //the player stops jumping and falls
                if (isJumping == true)
                {
                    isJumping = false;
                }
            }
            else
            {
                currentPos = newPos;
            }
            
        }

        public virtual void Down(int speed)
        {
            Vector2 newPos = currentPos;                //down movement logic, runs wall collision checks with a temporary value
            newPos.Y += speed;
            float left = newPos.X;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float right = newPos.X + spriteDim.Width - 1;

            bool onFloor = currentLevel.IsTile((int)currentPos.X, (int)currentPos.Y + (spriteDim.Height - 1) + speed, 'W') ||               //detects if the player is grounded
                currentLevel.IsTile((int)currentPos.X + (spriteDim.Width - 1), (int)currentPos.Y + (spriteDim.Height - 1) + speed, 'W');

            bool onPlatform = currentLevel.IsTile((int)currentPos.X, (int)currentPos.Y + (spriteDim.Height - 1) + speed, 'P') ||            //detects if the player is on platform
                currentLevel.IsTile((int)currentPos.X + (spriteDim.Width - 1), (int)currentPos.Y + (spriteDim.Height - 1) + speed, 'P');

            bool sameRow = currentLevel.IsInSameRow((int)currentPos.Y + (spriteDim.Height - 1),     //check the pixel below the player to see if stood on platform
                (int)currentPos.Y + (spriteDim.Height - 1) + speed);

            if (!onFloor && !(onPlatform && !sameRow))
            {
                currentPos.Y += speed;
            }
        }

        public virtual void Left(int index, float volume)
        {
            Vector2 newPos = currentPos;            //left movement logic, runs wall collision checks with a temporary value
            newPos.X -= moveSpeed;
            float left = newPos.X;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float top = newPos.Y;

            if (currentLevel.IsTile(left, top, 'W') || currentLevel.IsTile(left, bottom, 'W'))
            {
                canScroll = false;
            }
            else
            {
                currentPos = newPos;
                canScroll = true;

                if (!isJumping && IsGrounded())
                {
                    audio.PlaySFX(volume, index);
                }
            }
        }

        public virtual void Right(int index, float volume)
        {
            Vector2 newPos = currentPos;            //right movement logic, runs wall collision checks with a temporary value
            newPos.X += moveSpeed;
            float top = newPos.Y;
            float bottom = newPos.Y + spriteDim.Height - 1;
            float right = newPos.X + spriteDim.Width - 1;

            if (currentLevel.IsTile(right, top, 'W') || currentLevel.IsTile(right, bottom, 'W'))
            {
                canScroll = false;
            }
            else
            {
                currentPos = newPos;
                canScroll = true;

                if (!isJumping && IsGrounded())
                {
                    audio.PlaySFX(volume, index);
                }
            }
        }

        public Vector2 GetCurrentPos()
        {
            return currentPos;              //gets current positions
        }

        public void ResetPos()
        {
            currentPos = initPos;           //resets position to startpoint
            isJumping = false;
            currentH = 0;
            canScroll = false;
            SetAnimState(AnimStates.Idle);
        }

        public void LoadContent(ContentManager cm, string name)
        {
            sprite = cm.Load<Texture2D>(name);                      //loads sprite texture for inherited classes
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            switch (currentAnimState)    //draws loaded sprites
            {


                case AnimStates.Left:
                    spriteBatch.Draw(sprite, currentPos,
                    new Rectangle(spriteDim.X + animFrameIndex * spriteDim.Width,
                        spriteDim.Y + spriteDim.Height, spriteDim.Width, spriteDim.Height),
                    Color.White);
                    break;
                case AnimStates.Right:
                    spriteBatch.Draw(sprite, currentPos,
                    new Rectangle(spriteDim.X + animFrameIndex * spriteDim.Width,
                        spriteDim.Y + spriteDim.Height * 2, spriteDim.Width, spriteDim.Height),
                    Color.White);
                    break;
                case AnimStates.Up:
                    spriteBatch.Draw(sprite, currentPos,
                    new Rectangle(spriteDim.X + animFrameIndex * spriteDim.Width,
                        spriteDim.Y + spriteDim.Height * 3, spriteDim.Width, spriteDim.Height),
                    Color.White);
                    break;
                case AnimStates.Down:
                    spriteBatch.Draw(sprite, currentPos,
                    new Rectangle(spriteDim.X + animFrameIndex * spriteDim.Width,
                        spriteDim.Y, spriteDim.Width, spriteDim.Height),
                    Color.White);
                    break;
                case AnimStates.Idle:
                    spriteBatch.Draw(sprite, currentPos, spriteDim, Color.White);
                    break;
            }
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

        public void SetIsJumping()
        {
            if (IsGrounded())
            {
                isJumping = true;
                currentH = 0;

                audio.PlaySFX(0.25f, 2);
            }    
        }

        public void JumpOrFall()
        {
            if (isJumping == true)
            {
                Up((int)moveSpeed);
                currentH += (int)moveSpeed;

                if (currentH >= maxH)
                { 
                    isJumping = false; 
                }
            }

            else
            {
                Down((int)moveSpeed);
            }
                
        }

        public void SetAnimState(AnimStates animStates)
        {
            currentAnimState = animStates;
        }

        public void SetFrame(double deltaTime)
        {
            currentFrameTime += deltaTime;

            if (currentFrameTime >= frameTimeLimit)
            {
                animFrameIndex++;
                currentFrameTime = 0.0f;

                if (animFrameIndex == 3)
                {
                    animFrameIndex = 0;
                }
            }
        }

        public float GetSpeed()
        {
            return moveSpeed;
        }

        public bool GetCanScroll()
        {
            return canScroll;
        }

        private bool IsGrounded()
        {
            bool onFloor = currentLevel.IsTile((int)currentPos.X, (int)currentPos.Y + spriteDim.Height, 'W') ||             //
                currentLevel.IsTile((int)currentPos.X + spriteDim.Width, (int)currentPos.Y + spriteDim.Height, 'W');

            bool onPlatform = currentLevel.IsTile((int)currentPos.X, (int)currentPos.Y + spriteDim.Height, 'P') ||
                currentLevel.IsTile((int)currentPos.X + spriteDim.Width, (int)currentPos.Y + spriteDim.Height, 'P');

            bool sameRow = currentLevel.IsInSameRow((int)currentPos.Y + (spriteDim.Height - 1),
                (int)currentPos.Y + (spriteDim.Height - 1) + 1);

            return onFloor || (onPlatform && !sameRow);
        }

    }
}
