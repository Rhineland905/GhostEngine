using Microsoft.Xna.Framework;

namespace GhostEngine.DesktopGL.GameEngine.Model
{
    internal class TileDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Color PreviewColor { get; set; }
        public string Category { get; set; } 
        public TileCollision Collision { get; set; } = TileCollision.Impassable;
    }
}
