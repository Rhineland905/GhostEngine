using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GhostEngine.DesktopGL.GameEngine.SaveLoadData
{
    internal class LevelData
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public int[] Tiles { get; set; }

        public List<ObjectData> Objects { get; set; } = new List<ObjectData>();
    }

    internal class ObjectData
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string> Properties { get; set; }
    }
}
