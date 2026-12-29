using GhostEngine.DesktopGL.Editor.Model;
using GhostEngine.DesktopGL.Editor.Model.Objects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace GhostEngine.DesktopGL.Editor.SaveLoadData
{
    internal static class SaveLevel
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };
        public static LevelData ToData(Level level)
        {
            var data = new LevelData { 
                Width=level.Width, 
                Height=level.Height, 
                Tiles = new int[level.Width * level.Height] 
            };

            for (int y = 0; y < level.Height; y++)
            {
                for (int x = 0; x < level.Width; x++)
                {
                    data.Tiles[y * level.Width + x] = level.GetTile(x, y)?.Id ?? 0;
                }
            }

            foreach (GameObject gameObject in level.Objects)
            {
                data.Objects.Add(new ObjectData
                {
                    Id = gameObject.Definition.Id,
                    X = gameObject.Cell.X,
                    Y = gameObject.Cell.Y,
                    Properties = gameObject.Properties.Count > 0 ? new Dictionary<string, string>(gameObject.Properties) : null
                });
            }
            return data;
        }
        public static Level FromData(LevelData data)
        {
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
                        gameObject.Properties = new Dictionary<string, string>(objectData.Properties);
                    }
                }
            }


            return level;
        }
        public static bool Save(Level level, string path)
        {
            if (level == null || string.IsNullOrEmpty(path))
            {
                return false;
            }
            var data = new LevelData
            {
                Width = level.Width,
                Height = level.Height,
                Tiles = new int[level.Width * level.Height],
            };
            for (int y = 0; y < level.Height; y++)
            {
                for(int x=0; x < level.Width; x++)
                {
                    data.Tiles[y * level.Width + x] = level.GetTile(x, y)?.Id ?? 0;
                }
            }
            foreach(GameObject gameObject in level.Objects)
            {
                data.Objects.Add(new ObjectData
                {
                    Id = gameObject.Definition.Id,
                    X = gameObject.Cell.X,
                    Y = gameObject.Cell.Y,
                    Properties = gameObject.Properties.Count > 0 ? gameObject.Properties : null
                });
            }
            try
            {
                File.WriteAllText(path, JsonSerializer.Serialize(data, Options));
                return true;
            }
            catch (Exception ex) {
                Debug.WriteLine($"Level save failed: {ex.Message}");
                return false;
            }
        }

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
