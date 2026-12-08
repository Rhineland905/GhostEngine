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

        public static void Draw(SpriteBatch spriteBatch, Texture2D sheet, Texture2D pixel, Level level)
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
                            src = autotiling(level, x, y);
                            spriteBatch.Draw(sheet, cell, new Rectangle(src.X * 16, src.Y * 16, 16, 16), Color.White); //Floar
                            break;
                        case 2:
                            src = new Point(18, 5);
                            spriteBatch.Draw(sheet, cell, new Rectangle(src.X * 16, src.Y * 16, 16, 16), Color.White); //Platform
                            break;
                        case 3:
                            src = new Point(22, 0);
                            spriteBatch.Draw(sheet, cell, new Rectangle(src.X * 16, src.Y * 16, 16, 16), Color.White); // Spikes
                            break;
                        default:
                            spriteBatch.Draw(pixel, cell, tile.PreviewColor);
                            break;

                    }


                }
            }
        }

        private static Point autotiling(Level level,int x, int y)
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
            
            if (!left)
            {
                col = 18;
            }else if (!right)
            {
                col = 20;
            }else{
                col = 19;
            }

            if (!up){
                row = 0;
            } else if (!down)
            {
                row = 2;
            }else
            {
                row = 1;
            }
            if (row == 1 && col == 19) return new Point(-1, -1);
            return new Point(col, row);

        }


        // Objects go on top of tiles; drawn smaller than a cell so they stand out from tiles
        public static void DrawObjects(SpriteBatch spriteBatch, Texture2D pixel, Level level)
        {
            if (level == null)
            {
                return;
            }

            int size = CellSize;
            int inset = size / 5;

            foreach (GameObject gameObject in level.Objects)
            {
                if (gameObject.Definition.Id == 1 || gameObject.Definition.Id == 4) continue;
                var cell = new Rectangle(gameObject.Cell.X * size, gameObject.Cell.Y * size, size, size);
                

                cell.Inflate(-inset, -inset);
                spriteBatch.Draw(pixel, cell, gameObject.Definition.PreviewColor);
            }
        }
    }
}
