using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Drawing.Imaging.Effects;

namespace StateMachineTest.scripts
{
    internal class HUD
    {
        private SpriteFont font;
        private string screenText;
        private Texture2D lifeIcon;

        public void LoadContent(ContentManager cm)
        {
            font = cm.Load<SpriteFont>("MojanglesFont");
            lifeIcon = cm.Load<Texture2D>("hud_heartFull");
        }

        public void SetMessage(string text)
        {
            screenText = text;
        }

        public void DrawString(SpriteBatch spriteBatch, Vector2 position, Color colour, float scale = 1f)
        {
            spriteBatch.DrawString(font, screenText, position, colour, 
                0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        public void DrawLives(SpriteBatch spriteBatch, Vector2 position, int lives)
        {
            for (int lifeIndex = 0; lifeIndex < lives; lifeIndex++)
            {
                spriteBatch.Draw(lifeIcon,
                    new Vector2(position.X + font.MeasureString(screenText).X + lifeIndex * lifeIcon.Width, position.Y),
                    new Rectangle(0, 0, lifeIcon.Width, lifeIcon.Height), Color.White);
            }
        }

    }
}
