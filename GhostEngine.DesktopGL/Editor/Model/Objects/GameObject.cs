using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GhostEngine.DesktopGL.Editor.Model.Objects
{
    internal class GameObject
    {
        public GameObjectDefinition Definition { get; }

        public Point Cell { get; set; }

        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();

        public GameObject(GameObjectDefinition definition, Point cell)
        {
            Definition = definition;
            Cell = cell;
        }
    }
}
