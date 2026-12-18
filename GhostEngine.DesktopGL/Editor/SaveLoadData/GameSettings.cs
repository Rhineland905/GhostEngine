using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.SaveLoadData
{
    public class DeathScreen
    {
        public string Title { get; set; } = "Game Over";
        public string Description { get; set; } = "Press Enter";
        public int Red { get; set; } = 255;
        public int Green { get; set; } = 0;
        public int Blue { get; set; } = 0;
        public bool ShowScore { get; set; } = true;
    }
    public class WinScreen
    {
        public string Title { get; set; } = "You win";
        public string Description { get; set; } = "Press Enter";
        public int Red { get; set; } = 218;
        public int Green { get; set; } = 165;
        public int Blue { get; set; } = 32;
        public bool ShowScore { get; set; } = true;
    }
    public class BasicSettings
    {
        public string Title { get; set; } = "GhostEngine";
        public int Red { get; set; } = 100;
        public int Green { get; set; } = 149;
        public int Blue { get; set; } = 237;
        public string IconBmp { get; set; } = ""; 
        public string IconIco { get; set; } = ""; 
    }
    internal class GameSettings
    {
        private const string FileName = "GameSettings.json";
        public DeathScreen DeathScreen { get; set; } = new();
        public WinScreen WinScreen { get; set; } = new();
        public BasicSettings BasicSettings { get; set; } = new();

        public void Save()
        {
            string path = Path.Combine(ButtonsEvents.PathLastProject, FileName);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(this, options));
        }

        public static GameSettings Load()
        {
            string path = Path.Combine(ButtonsEvents.PathLastProject, FileName);
            if (!File.Exists(path)) return new GameSettings();
            try { return JsonSerializer.Deserialize<GameSettings>(File.ReadAllText(path)) ?? new(); }
            catch (JsonException) { return new GameSettings(); }
        }


    }
}
