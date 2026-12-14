using System;
using System.Diagnostics;
using System.Text.Json;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Model.Objects;
using System.IO;


namespace GhostEngine.DesktopGL.GameEngine.SaveLoadData
{
    internal class LoadLevel
    {
        public static Level Load(string path)
        {
            LevelData data;
            try
            {
                data = JsonSerializer.Deserialize<LevelData>(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Level load failed: {ex.Message}");
                return null;
            }

            if (data == null || data.Width <= 0 || data.Height <= 0)
            {
                return null;
            }

            var level = new Level(data.Width, data.Height);

            if (data.Tiles != null)
            {
                for (int y = 0; y < data.Height; y++)
                {
                    for (int x = 0; x < data.Width; x++)
                    {
                        int index = y * data.Width + x;
                        if (index < data.Tiles.Length)
                        {
                            
                            level.SetTile(x, y, TileCatalog.GetById(data.Tiles[index]));
                        }
                    }
                }
            }

            if (data.Objects != null)
            {
                foreach (ObjectData objectData in data.Objects)
                {
                    GameObject gameObject = level.PlaceObject(objectData.X, objectData.Y, ObjectCatalog.GetById(objectData.Id));
                    if (gameObject != null && objectData.Properties != null)
                    {
                        gameObject.Properties = objectData.Properties;
                    }
                }
            }

            return level;
        }
    }
}
