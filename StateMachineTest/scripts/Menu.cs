using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace StateMachineTest.scripts
{
    internal class Menu
    {
        Vector2 screenWH; //for w/h of screen

        public Menu(Vector2 dimensions)
        {
            screenWH = dimensions;          //makes input variable = width/height of screen
        }

        public E_Gamestates Update(Game1 game) //collision detection if statements, detects if cursor is in game window
        {
            if (Mouse.GetState().X >= 0 && 
                Mouse.GetState().X <= screenWH.X - 1 && 
                Mouse.GetState().Y >= 0 && 
                Mouse.GetState().Y <= screenWH.Y - 1 &&
                Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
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
