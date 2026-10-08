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
            screenWH = dimensions;
        }

        public E_Gamestates Update(Game1 game)
        {
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                return E_Gamestates.play;
            }
            else if (Mouse.GetState().RightButton == ButtonState.Pressed)
            {
                game.Exit();
            }

            return E_Gamestates.menu;
        }

        public void Draw(GraphicsDevice graphics)
        {
            graphics.Clear(Color.MintCream);
        }

    }
}
