using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.IO;

namespace StateMachineTest.scripts
{
    internal class PlayGame
    {

        private Enemy enemy;
        private Player player;

        public PlayGame ()
        {
            player = new Player(new Vector2(200, 200), 3); //player start pos

            System.Console.WriteLine("Player position = " + player.GetCurrentPos()); //prints location+lives
            System.Console.WriteLine("Player lives left = " + player.GetLives());

            enemy = new Enemy(new Vector2(50, 50)); //enemy pos, etc

            System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());
        }

        public E_Gamestates Update(Game1 game) //Input checks
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                return E_Gamestates.menu;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Q))
            {
                return E_Gamestates.gameover;
            }

            enemy.Chase(player); //enemy starts chasing player

            System.Console.WriteLine("Player position = " + player.GetCurrentPos());
            System.Console.WriteLine("Player lives left = " + player.GetLives());
            System.Console.WriteLine("Enemy position = " + enemy.GetCurrentPos());

            if (enemy.Caught(player)) //if enemy catches player, reduce lives and reset pos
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

                System.Console.WriteLine("The player is Dead");

                return E_Gamestates.gameover;
            }

            return E_Gamestates.play;
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.Aquamarine);
        }
    }
}
