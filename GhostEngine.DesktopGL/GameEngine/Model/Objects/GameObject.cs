using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GhostEngine.DesktopGL.GameEngine.Model.Objects
{
    internal class GameObject
    {
        public GameObjectDefinition Definition { get; }

        public Point Cell { get; set; }

        // Extra values of this object, e.g. "NextLevel" of an exit; names are in Definition.PropertyNames
        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();

        public GameObject(GameObjectDefinition definition, Point cell)
        {
            Definition = definition;
            Cell = cell;
        }
    }
}
