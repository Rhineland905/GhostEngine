using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Model.Objects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal static class LevelRenderer
    {
        // one tile in pixels; must match the editor grid (Editor GridRenderer.CellSize = 32)
        public const int CellSize = 32;

        public static void Draw(SpriteBatch spriteBatch, Texture2D pixel, Level level)
        {
            if (level == null)
            {
                return;
            }

            int size = CellSize;

            for (int y = 0; y < level.Height; y++)
            {
                for (int x = 0; x < level.Width; x++)
                {
                    TileDefinition tile = level.GetTile(x, y);
                    if (tile == null)
                    {
                        continue;
                    }

                    var cell = new Rectangle(x * size, y * size, size, size);
                    spriteBatch.Draw(pixel, cell, tile.PreviewColor);
                }
            }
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
