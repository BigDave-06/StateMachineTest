using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.IO;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace StateMachineTest.scripts
{
    internal class PlayGame
    {

        private Enemy enemy;
        private Player player;
        private Level level;
        private bool jumpIsPressed;
        private RenderTarget2D renderTarget;
        private Texture2D background;
        private Texture2D background2;
        private Texture2D foreground;
        private Vector2 currentPosition;
        private Audio audio;
        private bool isPlaying;

        public PlayGame (Audio audio)
        {
            level = new Level();        

            jumpIsPressed = false;

            player = new Player(new Vector2(170, 350), 3, level, new Rectangle (52 * 3, 72 * 4, 52, 72), 2f, audio); //player start pos, lives,
                                                                                                      //current level, sprite/collision box, and speed

            //System.Console.WriteLine("Player position = " + player.GetCurrentPos()); //prints location+lives
            System.Console.WriteLine("Player lives left = " + player.GetLives());

            enemy = new Enemy(new Vector2(170, 150), level, new Rectangle(52 * 9, 72 * 4, 52, 72), 1, audio); //enemy start pos, etc

            //System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

            currentPosition = Vector2.Zero;

            this.audio = audio;
            isPlaying = false;

        }

        public E_Gamestates Update(Game1 game, double delta, GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice) //Input checks for scene logic, and movement methods
        {
            if (isPlaying == false)
            {
                audio.PlaySong(1, true);
                isPlaying = true;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                ResetGame(graphicsDevice);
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
                ResetGame(graphicsDevice);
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
                player.Left(0, 0.25f);

                if (player.GetCanScroll())
                {
                    if (player.GetCurrentPos().X < GetLevelWH().X - graphics.PreferredBackBufferWidth / 2
                        && player.GetCurrentPos().X > graphics.PreferredBackBufferWidth / 2)
                    {
                        currentPosition.X += player.GetSpeed();
                    }
                }
                player.SetAnimState(Creature.AnimStates.Left);
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.D) || (Keyboard.GetState().IsKeyDown(Keys.Right)))
            {
                player.Right(0, 0.25f);

                if (player.GetCanScroll())
                {
                    if (player.GetCurrentPos().X < GetLevelWH().X - graphics.PreferredBackBufferWidth / 2
                        && player.GetCurrentPos().X > graphics.PreferredBackBufferWidth / 2)
                    {
                        currentPosition.X -= player.GetSpeed();
                    }
                }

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
                audio.PlaySFX(0.5f, 3);

                player.ReduceLives();
                System.Console.WriteLine("Player lives left = " + player.GetLives());
                player.ResetPos();
                enemy.ResetPos();
            }

            if (player.GetLives() == 0) //if player has 0 lives, reset level, render gameover screen
            {
                ResetGame(graphicsDevice);

                System.Console.WriteLine("The player is Dead");

                return E_Gamestates.gameover;
            }

            return E_Gamestates.play;
        }

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch, HUD gameHUD, GraphicsDeviceManager graphicsManager)
        {
            DrawRenderTarget(spriteBatch, graphics);
            
            graphics.Clear(Color.Aquamarine); //background colour

            spriteBatch.Begin();

            int rectX = (int)player.GetCurrentPos().X - graphicsManager.PreferredBackBufferWidth / 2;

            if (rectX > (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth)
            {
                rectX = (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth;
            }

            else if (rectX < 0)
            {
                rectX = 0;
            }

            int rectY = (int)player.GetCurrentPos().Y - graphicsManager.PreferredBackBufferHeight / 2;

            if (rectY > (int)GetLevelWH().Y - graphicsManager.PreferredBackBufferHeight)
            {
                rectY = (int)GetLevelWH().Y - graphicsManager.PreferredBackBufferHeight;
            }

            else if (rectY < 0)
            {
                rectY = 0;
            }

            spriteBatch.Draw(renderTarget, Vector2.Zero, new Rectangle(rectX, rectY,
                graphicsManager.PreferredBackBufferWidth, graphicsManager.PreferredBackBufferHeight), 
                Color.White);

            gameHUD.SetMessage("Level: " + GetLevelNumber());
            gameHUD.DrawString(spriteBatch, new Vector2((graphicsManager.PreferredBackBufferWidth / 2) - 100, 0), Color.Blue);

            gameHUD.SetMessage("Lives: ");
            gameHUD.DrawString(spriteBatch, new Vector2(20, 10), Color.Blue);
            gameHUD.DrawLives(spriteBatch, new Vector2(0,20), player.GetLives());

            gameHUD.SetMessage("Score: " + player.GetScore());
            gameHUD.DrawString(spriteBatch, new Vector2(graphicsManager.PreferredBackBufferWidth - 300, 0), Color.Blue);

            spriteBatch.End();
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            player.LoadContent(cm, "Chara6");       //loads respective sprites
            enemy.LoadContent(cm, "Orc2");
            level.LoadContent(cm, "Wall1", "hplat1");

            graphics.PreferredBackBufferWidth = 1024;        //renders correct screen size
            graphics.PreferredBackBufferHeight = 768;
            graphics.ApplyChanges();

            renderTarget = new RenderTarget2D(graphicsDevice,
                (int)level.GetLevelSize().X, (int)level.GetLevelSize().Y);

            background = cm.Load<Texture2D>("backgroundCastlesbig");
            background2 = cm.Load<Texture2D>("castle_grey");
            foreground = cm.Load<Texture2D>("tree31");
        }

        public Vector2 GetLevelWH()
        {
            return level.GetLevelSize();        //gets width/height of level
        }

        public int GetLevelNumber()
        {
            return level.GetLevelNum();         //returns current level number
        }
            
        private void DrawRenderTarget(SpriteBatch spriteBatch, GraphicsDevice graphics)
        {
            graphics.SetRenderTarget(renderTarget);

            graphics.Clear(Color.Aquamarine);

            spriteBatch.Begin();

            for (int i = 0; i < 2; i++)
            {
                spriteBatch.Draw(background, new Vector2(background.Width * i + currentPosition.X * 0.1f,
                    0), Color.White);
            }

            for (int i = 0; i < 11;i++)
            {
                spriteBatch.Draw(background2, new Vector2(1000 * i + currentPosition.X * 0.25f, 
                    GetLevelWH().Y - background2.Height - 128), Color.White);
            }

            level.Draw(spriteBatch);                                //draws player/enemy/level sprites
            player.Draw(spriteBatch);
            enemy.Draw(spriteBatch);

            for (int i = 0; i < 10; i++)
            {
                spriteBatch.Draw(foreground, new Vector2(500 * i + currentPosition.X * 1.25f, 
                    GetLevelWH().Y - foreground.Height), Color.White);
            }

            spriteBatch.End();

            graphics.SetRenderTarget(null);             //a
        }

        private void StopMusic()
        {
            isPlaying = false;

            if (MediaPlayer.State == MediaState.Playing)
            {
                MediaPlayer.Stop();
            }
        }

        private void ResetGame(GraphicsDevice graphicsDevice)
        {
            player.ResetPos();
            player.ResetLives();
            enemy.ResetPos();
            level.ResetLevels();

            currentPosition = Vector2.Zero;
            jumpIsPressed = false;

            renderTarget.Dispose();
            renderTarget = new RenderTarget2D(graphicsDevice,
                (int)level.GetLevelSize().X, (int)level.GetLevelSize().Y);

            StopMusic();
        }

    }
}
