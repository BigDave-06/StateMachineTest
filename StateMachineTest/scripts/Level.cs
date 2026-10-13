using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.MediaFoundation;
using System;
using System.IO;
using System.Security.Policy;

namespace StateMachineTest.scripts
{
    internal class Level
    {
        private Texture2D wallTex;
        private Vector2 wallDim;
        private string[] levelContents;
        private int levelNum;

        public Level()
        {
            levelNum = 1;

            BuildNewLevel();
        }

        public void LoadContent(ContentManager cm, string name)
        {
            wallTex = cm.Load<Texture2D>(name);

            int width = wallTex.Bounds.Width;
            int height = wallTex.Bounds.Height;

            wallDim = new Vector2(width, height);
        }

        private int GetArrayWidth()
        {
            return levelContents[0].Length;
        }

        private int GetArrayHeight()
        {
            return levelContents.Length;
        }

        private Vector2 GetLevelSize()
        {
            return new Vector2(
                (GetArrayWidth() * wallDim.X), 
                (GetArrayHeight() * wallDim.Y));
        }

        private void IncreaseLevelNum()
        {
            levelNum++;
        }

        private int GetLevelNum()
        {
            return levelNum;
        }

        private void BuildNewLevel()
        {
            levelContents = File.ReadAllLines(@"..\levels\level " +  levelNum + ".txt");
            foreach (var line in levelContents)
            {
                Console.WriteLine(line);
            }
        }

        private void ResetLevels()
        {
            levelNum = 1;

            BuildNewLevel();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < GetArrayWidth(); i++)
            {
                for (int j = 0; j < GetArrayHeight(); j++)
                {
                    if (levelContents[j][i] == 'W')
                    {
                        spriteBatch.Draw(wallTex, new Vector2(wallTex.Width * i, wallTex.Height * j), Color.White);
                    }
                }
            }
        }

    }
}
