using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.IO;
using Microsoft.Xna.Framework.Content;

namespace StateMachineTest.scripts
{
    internal class PlayGame
    {

        private Enemy enemy;
        private Player player;
        private Level level;

        public PlayGame ()
        {
            level = new Level();

            player = new Player(new Vector2(170, 350), 3, level, new Rectangle (0, 0, 52, 72), 1.5f); //player start pos

            //System.Console.WriteLine("Player position = " + player.GetCurrentPos()); //prints location+lives
            System.Console.WriteLine("Player lives left = " + player.GetLives());

            enemy = new Enemy(new Vector2(170, 150), level, new Rectangle(0, 0, 52, 72), 1); //enemy pos, etc

            //System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

        }

        public E_Gamestates Update(Game1 game) //Input checks
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                return E_Gamestates.menu;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.D2) && level.GetLevelNum() < 2)
            {
                level.IncreaseLevelNum();
                level.BuildNewLevel();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.D1) && level.GetLevelNum() > 1)
            {
                level.ResetLevels();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Q))
            {
                return E_Gamestates.gameover;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.W) || (Keyboard.GetState().IsKeyDown(Keys.Up)))
            {
                player.Up();
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.S) || (Keyboard.GetState().IsKeyDown(Keys.Down)))
            {
                player.Down();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.A) || (Keyboard.GetState().IsKeyDown(Keys.Left)))
            {
                player.Left();
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.D) || (Keyboard.GetState().IsKeyDown(Keys.Right)))
            {
                player.Right();
            }

                enemy.Chase(player); //enemy starts chasing player

            //System.Console.WriteLine("Player position = " + player.GetCurrentPos());
            //System.Console.WriteLine("Player lives left = " + player.GetLives());
            //System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

            if (enemy.CollidesWith(player) || player.CollidesWith(enemy)) //if enemy catches player, reduce lives and reset pos
            {
                player.ReduceLives();
                System.Console.WriteLine("Player lives left = " + player.GetLives());
                player.ResetPos();
                enemy.ResetPos();
            }

            if (player.GetLives() == 0) //if player has 0 lives, reset
            {
                player.ResetPos();
                player.ResetLives();
                enemy.ResetPos();
                level.ResetLevels();

                System.Console.WriteLine("The player is Dead");

                return E_Gamestates.gameover;
            }

            return E_Gamestates.play;
        }

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch)
        {
            graphics.Clear(Color.Aquamarine);

            level.Draw(spriteBatch);
            player.Draw(spriteBatch, new Rectangle(0,0,52,72));
            enemy.Draw(spriteBatch, new Rectangle(0, 0, 52, 72));
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphics)
        {
            player.LoadContent(cm, "Chara6");
            enemy.LoadContent(cm, "Orc2");
            level.LoadContent(cm, "Wall1");

            graphics.PreferredBackBufferWidth = (int)level.GetLevelSize().X;
            graphics.PreferredBackBufferHeight = (int)level.GetLevelSize().Y;
            graphics.ApplyChanges();
        }

        public Vector2 GetScreenWH()
        {
            return level.GetLevelSize();
        }

        public int GetLevelNumber()
        {
            return level.GetLevelNum();
        }
            
    }
}
