using GhostEngine.DesktopGL.Editor.Settings;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace GhostEngine.DesktopGL.Editor.Config
{
    internal class SaveLoadConfig
    {
        private const string FolderName = "Editor/Config";
        private const string FileName = "Data.json";

        private static readonly string DataFilePath = Path.Combine(AppContext.BaseDirectory, FolderName, FileName);

        public class EngineData
        {
            public bool IsDarkMode { get; set; } = true;
            public string PathLastProject { get; set; }
            public string PathLastLevel { get; set; }
            public string Lang { get; set; } = "en";

        }


        public static void SaveData()
        {
            string lang;
            if (Path.GetFileNameWithoutExtension(Localization.LangType) == null)
            {
                lang = "en";
            } else {
                lang = Path.GetFileNameWithoutExtension(Localization.LangType);
            }

            EngineData Data = (new EngineData
            {
                IsDarkMode = ButtonsEventsSettings.DarkMode,
                PathLastProject = ButtonsEvents.PathLastProject,
                PathLastLevel = ButtonsEvents.PathLastSaveLevel,
                Lang = lang

            });

            string directoryPath = Path.GetDirectoryName(DataFilePath);
            
            if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(Data, options);
            
            File.WriteAllText(DataFilePath, jsonString);
        }

        public static EngineData LoadData()
        {
            try
            {
                if (!File.Exists(DataFilePath))
                {
                    return new EngineData();
                }
                string jsonString = File.ReadAllText(DataFilePath);
                return JsonSerializer.Deserialize<EngineData>(jsonString) ?? new EngineData();
            }
            catch 
            {
                DataError();
                return new EngineData();
            }
            
        }

        public static void Check()
        {
            if (!File.Exists(DataFilePath))
            {
                SaveData(); 
            }
        }
        private static void DataError()
        {
            File.Delete(DataFilePath);
            Check();
        }
        
    }
}