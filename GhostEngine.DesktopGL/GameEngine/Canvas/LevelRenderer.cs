using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Model.Objects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using System.Xml.Serialization;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal static class LevelRenderer
    {
        // one tile in pixels; must match the editor grid (Editor GridRenderer.CellSize = 32)
        public const int CellSize = 32;

        public static void Draw(SpriteBatch spriteBatch, Assets assets, Texture2D pixel, Level level)
        {
            if (level == null) return;

            int size = CellSize;

            for (int y = 0; y < level.Height; y++)
            {
                for (int x = 0; x < level.Width; x++)
                {
                   TileDefinition tile = level.GetTile(x, y);
                   if(tile == null) continue;
                    var cell = new Rectangle(x * size, y * size, size, size);
                    Point src = new Point();
                    switch (tile.Id) {
                        case 1:
                            autotiling(level, x, y, assets.Floor).Draw(spriteBatch, cell, Color.White);

                            break;
                        case 2:
                            assets.Platform[0].Draw(spriteBatch, cell, Color.White);
                            break;
                        case 3:
                             assets.Spikes.Draw(spriteBatch, cell, Color.White);
                            break;
                        default:
                            spriteBatch.Draw(pixel, cell, tile.PreviewColor);
                            break;

                    }


                }
            }
        }

        private static Sprite autotiling(Level level,int x, int y,Sprite[,] sprite)
        {
            bool left = false;
            bool right = false;
            bool up = false;
            bool down = false;

            int col;
            int row;
            if(level.GetTile(x-1, y)?.Id == 1)
            {
                left = true;
            }
            if(level.GetTile(x + 1, y)?.Id == 1)
            {
                right = true;
            }
            if (level.GetTile(x, y - 1)?.Id == 1)
            {
                up = true;
            }
            if (level.GetTile(x, y + 1)?.Id == 1)
            {
                down = true;
            }
            if (!left && !right)
            {
                col = 3;
            }
            else if (!left)
            {
                col = 0;
            }
            else if (!right)
            {
                col = 2;
            }
            else
            {
                col = 1;
            }

            if (!up && !down)
            {
                row = 3;
            }else if (!up){
                row = 0;
            }else if (!down)
            {
                row = 2;
            }
            else{
                row = 1;
            }

            return sprite[col, row];

        }


        
    }
}
