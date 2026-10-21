using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;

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

        public Vector2 GetLevelSize()
        {
            return new Vector2(
                (GetArrayWidth() * wallDim.X), 
                (GetArrayHeight() * wallDim.Y));
        }

        public void IncreaseLevelNum()
        {
            levelNum++;
        }

        public int GetLevelNum()
        {
            return levelNum;
        }

        public void BuildNewLevel()
        {
            levelContents = File.ReadAllLines(@"..\levels\level" + levelNum + ".txt");
            foreach (var line in levelContents)
            {
                Console.WriteLine(line);
            }
        }

        public void ResetLevels()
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

        public bool IsWall(float x, float y)
        {
            int arrayX = (int)(x / wallDim.X);
            int arrayY = (int)(y / wallDim.Y);

            if (levelContents[arrayY][arrayX] == 'W')
            {
                return true;
            }

            return false;
        }

    }
}
