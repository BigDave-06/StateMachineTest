using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Security.Policy;

namespace StateMachineTest.scripts
{

    enum E_Gamestates //the different states the game can be in
    {
        menu,
        play,
        gameover
    }

    internal class SceneManager
    {
        private E_Gamestates e_scene;
        private Menu menu;
        private PlayGame play;
        private GameOver gameover;
        private SpriteFont font;
        private string screenText;

        public SceneManager(Vector2 screenDimensions)
        {
            e_scene = E_Gamestates.menu;  //constructs these objects to be called on
            play = new PlayGame();
            gameover = new GameOver();

        }

        public void Update(Game1 game, GameTime time)
        {
            double deltatime = time.ElapsedGameTime.TotalSeconds;

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value

                case E_Gamestates.menu: 
                    SwitchState(menu.Update(game));
                    SetMessage("This is the Menu screen, Welcome");
                    break;
                case E_Gamestates.play:
                    SwitchState(play.Update(game, deltatime));
                    SetMessage("This is the Gameplay screen, Level: " + play.GetLevelNumber()); //tutorial-6, adds text to each scene
                    break;
                case E_Gamestates.gameover:
                    SwitchState(gameover.Update(deltatime));
                    SetMessage("This is the Game Over screen, You're Dead!");
                    break;
            }
        }

        public void Draw(GraphicsDevice graphics, SpriteBatch spriteBatch) //used to set the clear colour
        {
            spriteBatch.Begin();

            switch (e_scene) //switch statement attached to state enum
            {
                //each scene update function returns an enum value, as well as drawing the font in eache respective scene

                case E_Gamestates.menu:
                    menu.Draw(graphics);
                    spriteBatch.DrawString(font, screenText, new Vector2((play.GetScreenWH().X / 3) - 256, 0), Color.Purple);
                    break;
                case E_Gamestates.play:
                    play.Draw(graphics, spriteBatch);
                    spriteBatch.DrawString(font, screenText, new Vector2((play.GetScreenWH().X / 3) - 256, 0), Color.DarkGreen);
                    break;
                case E_Gamestates.gameover:
                    gameover.Draw(graphics);
                    spriteBatch.DrawString(font, screenText, new Vector2((play.GetScreenWH().X / 3) - 384, 0), Color.White);
                    break;
            }

            spriteBatch.End();
        }

        private void SwitchState(E_Gamestates state) //method for reading the games current state
        {
            e_scene = state;
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphics)
        {
            play.LoadContent(cm, graphics);                 //loads content from the content manager, such as my font
            font = cm.Load<SpriteFont>("MojanglesFont");
            menu = new Menu(play.GetScreenWH());
        }

        private void SetMessage(string text)            //sets the text on screen to an input variable
        {
            screenText = text;
        }
    }
}
