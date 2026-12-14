using System;
using Microsoft.Xna.Framework;

namespace GhostEngine.DesktopGL.GameEngine.Model.Objects
{
    internal class GameObjectDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } 
        public Color PreviewColor { get; set; }
        public bool IsUnique { get; set; }

        // Which keys objects of this type have in GameObject.Properties
        public string[] PropertyNames { get; set; } = Array.Empty<string>();
    }
}
