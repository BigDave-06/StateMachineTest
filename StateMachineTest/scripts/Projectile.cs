using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace StateMachineTest.scripts
{
    internal class Projectile
    {

        private bool inUse;
        private ContentManager contentManager;
        private GraphicsDevice graphicsDevice;
        private GraphicsDeviceManager graphicsManager;
        private Texture2D bullet;
        private Vector2 currentPos;
        private int speed;

        public Projectile (ContentManager cm, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphicsManager, int speed)
        {
            contentManager = cm;
            this.graphicsDevice = graphicsDevice;
            this.graphicsManager = graphicsManager;
            this.speed = speed;

            inUse = false;
            currentPos = Vector2.Zero;
        }

        public void LoadContent(string texName)
        {
            bullet = contentManager.Load<Texture2D>(texName);
        }

        public void Update(Level level, bool enemyFiring)
        {
            Vector2 newPos = currentPos;
            float top = newPos.Y;
            float bottom = newPos.Y + bullet.Height - 1;

            if (enemyFiring == true)
            {
                newPos.X -= speed;
                float left = newPos.X;

                if (level.IsTile(left, top, 'W') ||
                    level.IsTile(left, bottom, 'W'))
                {
                    inUse = false;
                }
                else
                {
                    currentPos = newPos;
                }
            }
            else
            {
                newPos.X += speed;
                float right = newPos.X + bullet.Width - 1;

                if (level.IsTile(right, top, 'W') ||
                    level.IsTile(right, bottom, 'W'))
                {
                    inUse = false;
                }
                else
                {
                    currentPos = newPos;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(bullet, currentPos, Color.White);
        }

        public bool CollidesWith(Creature creature)
        {
            Vector2 creaturePos = creature.GetCurrentPos();

            if (currentPos.X <= creaturePos.X + creature.GetWidth() - 1 &&          //runs AABB collision checks (tut 8)
                currentPos.X + bullet.Width - 1 >= creaturePos.X &&
                currentPos.Y <= creaturePos.Y + creature.GetHeight() - 1 &&
                currentPos.Y + bullet.Height - 1 >= creaturePos.Y)
            {
                inUse = false;
                return true;
            }

            return false;
        }

        public void Activate(Vector2 startPos)
        {
            currentPos = startPos;
            inUse = true;
        }

        public bool GetInUse()
        {
            return inUse;
        }

        public void Reset()
        {
            inUse = false;
            currentPos = Vector2.Zero;
        }

        public Vector2 GetCurrentPos()
        {
            return currentPos;
        }

        public void CheckOffScreen(float cameraX, float cameraY)
        {
            if (currentPos.X + bullet.Width <= cameraX ||
                currentPos.X >= cameraX + graphicsManager.PreferredBackBufferWidth ||
                currentPos.Y + bullet.Height <= cameraY ||
                currentPos.Y >= cameraY + graphicsManager.PreferredBackBufferHeight)
            {
                Reset();
            }
        }

    }
}
