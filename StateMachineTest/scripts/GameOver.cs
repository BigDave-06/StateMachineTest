using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace StateMachineTest.scripts
{
    internal class GameOver
    {
        private double timeLimit;
        private double totalTime;
        private Audio audio;
        private bool isPlaying;

        public GameOver(Audio audio)
        {
            totalTime = 0.0f;           //defines the length and cooldown of gameover screen
            timeLimit = 5.0f;

            this.audio = audio;
            isPlaying = false;
        }

        public E_Gamestates Update(double deltatime) //creates time limit for length of gameover screen
        {
            if (isPlaying == false)
            {
                audio.PlaySong(2, false);
                isPlaying = true;
            }

            totalTime += deltatime;

            if (totalTime >= timeLimit)
            {
                totalTime = 0.0f;
                isPlaying = false;

                if (MediaPlayer.State == MediaState.Playing)
                {
                    MediaPlayer.Stop();
                }

                return E_Gamestates.menu;
            }

            else
            {
                return E_Gamestates.gameover;
            }
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.Black);                    //sets the background colour
        }
    }
}
