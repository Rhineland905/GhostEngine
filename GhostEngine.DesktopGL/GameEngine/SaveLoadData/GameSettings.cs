using GhostEngine.DesktopGL.GameEngine.Settings;
using GhostEngine.DesktopGL.GameEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.SaveLoadData
{
    
    internal class GameSettings
    {
        private const string FileName = "GameSettings.json";
        public DeathScreenSettings DeathScreen { get; set; } = new();
        public WinScreenSettings WinScreen { get; set; } = new();

        public static GameSettings Load(string _levelPath)
        {
            string levelsFolder = Path.GetDirectoryName(_levelPath);
            string projectFolder = Path.GetDirectoryName(levelsFolder);
            string settingsPath = Path.Combine(projectFolder, FileName);

            try { 
                return JsonSerializer.Deserialize<GameSettings>(File.ReadAllText(settingsPath)) ?? new GameSettings(); 
            }
            catch (JsonException) { 
                return new GameSettings(); 
            }

        }

    }
}
