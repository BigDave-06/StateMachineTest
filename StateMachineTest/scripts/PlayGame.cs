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
        private bool jumpIsPressed;

        public PlayGame ()
        {
            level = new Level();        

            jumpIsPressed = false;

            player = new Player(new Vector2(170, 350), 3, level, new Rectangle (52 * 3, 72 * 4, 52, 72), 2f); //player start pos, lives,
                                                                                                      //current level, sprite/collision box, and speed

            //System.Console.WriteLine("Player position = " + player.GetCurrentPos()); //prints location+lives
            System.Console.WriteLine("Player lives left = " + player.GetLives());

            enemy = new Enemy(new Vector2(170, 150), level, new Rectangle(52 * 9, 72 * 4, 52, 72), 1); //enemy start pos, etc

            //System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

        }

        public E_Gamestates Update(Game1 game, double delta) //Input checks for scene logic, and movement methods
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                return E_Gamestates.menu;
            }

            player.JumpOrFall();

            /*if (Keyboard.GetState().IsKeyDown(Keys.D2) && level.GetLevelNum() < 2)
            {
                level.IncreaseLevelNum();
                level.BuildNewLevel();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.D1) && level.GetLevelNum() > 1)
            {
                level.ResetLevels();
            } */

            if (Keyboard.GetState().IsKeyDown(Keys.Q))
            {
                return E_Gamestates.gameover;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.W) || (Keyboard.GetState().IsKeyDown(Keys.Up)))      //movement inputs
            {
                if (jumpIsPressed == false)
                {
                    jumpIsPressed = true;
                    player.SetIsJumping();
                }
            }

            if (Keyboard.GetState().IsKeyUp(Keys.W) &&
                Keyboard.GetState().IsKeyUp(Keys.Up))
            {
                jumpIsPressed = false;
            }

            /*else if (Keyboard.GetState().IsKeyDown(Keys.S) || (Keyboard.GetState().IsKeyDown(Keys.Down)))
            {
                player.Down();
            }*/

            if (Keyboard.GetState().IsKeyDown(Keys.A) || (Keyboard.GetState().IsKeyDown(Keys.Left)))
            {
                player.Left();
                player.SetAnimState(Creature.AnimStates.Left);
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.D) || (Keyboard.GetState().IsKeyDown(Keys.Right)))
            {
                player.Right();
                player.SetAnimState(Creature.AnimStates.Right);
            }

            player.SetFrame(delta);

            if (Keyboard.GetState().IsKeyUp(Keys.A) &&
                Keyboard.GetState().IsKeyUp(Keys.Left) &&
                Keyboard.GetState().IsKeyUp(Keys.D) &&
                Keyboard.GetState().IsKeyUp(Keys.Right))
            {
                player.SetAnimState(Creature.AnimStates.Idle);
            }

            enemy.Chase(player); //enemy starts chasing player

            enemy.SetFrame(delta);

            //System.Console.WriteLine("Player position = " + player.GetCurrentPos());
            //System.Console.WriteLine("Player lives left = " + player.GetLives());
            //System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

            if (enemy.CollidesWith(player) || player.CollidesWith(enemy)) //if enemy collides with player, reduce lives and reset positions
            {
                player.ReduceLives();
                System.Console.WriteLine("Player lives left = " + player.GetLives());
                player.ResetPos();
                enemy.ResetPos();
            }

            if (player.GetLives() == 0) //if player has 0 lives, reset level, render gameover screen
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

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch, HUD gameHUD)
        {
            graphics.Clear(Color.Aquamarine); //background colour

            level.Draw(spriteBatch);                                //draws player/enemy sprites
            player.Draw(spriteBatch);
            enemy.Draw(spriteBatch);

            gameHUD.SetMessage("Level: " + GetLevelNumber());
            gameHUD.DrawString(spriteBatch, new Vector2((GetScreenWH().X / 2) - 100, 0), Color.Blue);

            gameHUD.SetMessage("Lives: ");
            gameHUD.DrawString(spriteBatch, new Vector2(20, 10), Color.Blue);
            gameHUD.DrawLives(spriteBatch, new Vector2(0,20), player.GetLives());

            gameHUD.SetMessage("Score: " + player.GetScore());
            gameHUD.DrawString(spriteBatch, new Vector2(GetScreenWH().X - 300, 0), Color.Blue);
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphics)
        {
            player.LoadContent(cm, "Chara6");       //loads respective sprites
            enemy.LoadContent(cm, "Orc2");
            level.LoadContent(cm, "Wall1", "hplat1");

            graphics.PreferredBackBufferWidth = (int)level.GetLevelSize().X;        //renders correct screen size
            graphics.PreferredBackBufferHeight = (int)level.GetLevelSize().Y;
            graphics.ApplyChanges();
        }

        public Vector2 GetScreenWH()
        {
            return level.GetLevelSize();        //gets width/height of level
        }

        public int GetLevelNumber()
        {
            return level.GetLevelNum();         //returns current level number
        }
            
    }
}
