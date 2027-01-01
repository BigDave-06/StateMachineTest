using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;


namespace StateMachineTest.scripts
{
    internal class Menu
    {
        Vector2 screenWH; //for w/h of screen
        private Audio audio;
        private bool isPlaying;

        public Menu(Vector2 dimensions, Audio audio)
        {
            screenWH = dimensions;          //makes input variable = width/height of screen

            this.audio = audio;
            isPlaying = false;
        }

        public E_Gamestates Update(Game1 game) //collision detection if statements, detects if cursor is in game window
        {
            if (isPlaying == false)
            {
                audio.PlaySong(0, true);
                isPlaying = true;
            }

            if (Mouse.GetState().X >= 0 && 
                Mouse.GetState().X <= screenWH.X - 1 && 
                Mouse.GetState().Y >= 0 && 
                Mouse.GetState().Y <= screenWH.Y - 1 &&
                Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                isPlaying = false;

                if (MediaPlayer.State == MediaState.Playing)
                {
                    MediaPlayer.Stop();
                }

                return E_Gamestates.play;
            }
            else if (Mouse.GetState().X >= 0 &&
                Mouse.GetState().X <= screenWH.X - 1 &&
                Mouse.GetState().Y >= 0 &&
                Mouse.GetState().Y <= screenWH.Y - 1 &&
                Mouse.GetState().RightButton == ButtonState.Pressed)
            {
                game.Exit();
            }

            return E_Gamestates.menu;
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.HotPink);                  //sets background colour
        }

    }
}
