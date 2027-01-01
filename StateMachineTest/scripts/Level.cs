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
        private Texture2D platTex;

        public Level()
        {
            levelNum = 1;       //sets initial level to 1, builds level

            BuildNewLevel();
        }

        public void LoadContent(ContentManager cm, string name, string platname)
        {
            wallTex = cm.Load<Texture2D>(name);             //loads wall texture, defines width/height of wall, defines wall dimension vector

            int width = wallTex.Bounds.Width;
            int height = wallTex.Bounds.Height;

            wallDim = new Vector2(width, height);

            platTex = cm.Load<Texture2D>(platname);
        }

        private int GetArrayWidth()
        {
            return levelContents[0].Length;         //defines level array width
        }

        private int GetArrayHeight()
        {
            return levelContents.Length;            //defines level array height
        }

        public Vector2 GetLevelSize()   
        {
            return new Vector2(
                (GetArrayWidth() * wallDim.X),          //calculates the level size 
                (GetArrayHeight() * wallDim.Y));
        }

        public void IncreaseLevelNum()
        {
            levelNum++;                         //increments level number
        }

        public int GetLevelNum()
        {
            return levelNum;                    //returns current level number
        }

        public void BuildNewLevel()
        {
            levelContents = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,         //loads custom level .txt file, then reads said array
                "Content", "Levels", "Level" + levelNum + ".txt"));    
                
            foreach (var line in levelContents)
            {
                Console.WriteLine(line);
            }
        }

        public void ResetLevels()
        {
            levelNum = 1;                       //resets current level to 1, then builds it

            BuildNewLevel();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < GetArrayWidth(); i++)               //the logic behind the level building, draws a
                                                                    //wall sprite whenever there is a 'W' in the array. platforn when 'P'
            {
                for (int j = 0; j < GetArrayHeight(); j++)
                {
                    if (levelContents[j][i] == 'W')
                    {
                        spriteBatch.Draw(wallTex, new Vector2(wallTex.Width * i, wallTex.Height * j), Color.White);
                    }

                    if (levelContents[j][i] == 'P')
                    {
                        spriteBatch.Draw(platTex, new Vector2(wallTex.Width * i, wallTex.Height * j), Color.White);
                    }
                }
            }
        }

        public bool IsTile(float x, float y, char tileType)
        {
            int arrayX = (int)(x / wallDim.X);                  //detects whether a specific point is a unique tile or not
            int arrayY = (int)(y / wallDim.Y);

            if (levelContents[arrayY][arrayX] == tileType)      //looks through the level.txt and compares chars
            {
                return true;
            }

            return false;
        }

        public bool IsInSameRow(int yVal1, int yVal2)
        {
            int first = yVal1 / (int) wallDim.Y;            //uses y values to detect whether the player is on the same row as a platform
            int second = yVal2 / (int) wallDim.Y;

            if (first == second)                //if y values are equal, then the bool is true
            {
                return true;
            }

            return false;
        }

    }
}
