using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Model;
using Microsoft.Xna.Framework;
using System;

namespace GhostEngine.DesktopGL.GameEngine.Physics
{
    internal class TileCollider
    {
        public static int ToCell(float px)
        {
            return (int)Math.Floor(px / LevelRenderer.CellSize);
        }

        public static bool IsSolid(Level level, int cx, int cy)
        {
            if (!level.IsInside(cx, cy)) return true;
            return level.GetTile(cx, cy)?.Collision == TileCollision.Impassable;
        }

        public static bool Hits(Level level, Rectangle r)
        {
            for (int y = ToCell(r.Top); y <= ToCell(r.Bottom - 1); y++)
                for (int x = ToCell(r.Left); x <= ToCell(r.Right - 1); x++)
                    if (IsSolid(level, x, y)) return true;
            return false;
        }

        public static bool Touches(Level level, Rectangle r, int id)
        {
            for (int y = ToCell(r.Top); y <= ToCell(r.Bottom - 1); y++) { 
                for (int x = ToCell(r.Left); x <= ToCell(r.Right - 1); x++)
                {
                    if(level.GetTile(x,y)?.Id == id) return true;
                }
            }
            return false;
        }
       
    }
}
