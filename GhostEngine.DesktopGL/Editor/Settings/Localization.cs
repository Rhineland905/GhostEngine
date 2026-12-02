using Myra;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.Settings
{
    internal class Localization
    {
        public static Dictionary<string, string> _dict = new();
        public static Dictionary<string, string> _nameDict = new();
        public static string LangType { get; set; }
        public static void load(string lan)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Content","Lan",lan+".json");

            if (!File.Exists(path)) {
                _dict = new();
                return;
            }
            try
            {
                string json = File.ReadAllText(path);
                _dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();

            }
            catch (JsonException) {
                _dict = new();
            }

        }
        
        public static string Get(string key)
        {
            return _dict.TryGetValue(key,out var value) ? value : key;
        }
        public static string GetLangName(string key)
        {
            return _nameDict.TryGetValue(key, out var value) ? value : key;
        }

        public static string[] GetAllLang()
        {
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Content", "Lan");
                string[] list = Directory.GetFiles(path, "*.json").Where(f => Path.GetFileNameWithoutExtension(f) != "LangName").ToArray();
                return list;
            }
            catch (Exception e) {
                MyraEnvironment.Game.Exit();
                string[] list = { "may", "may" };
                return list;
            }
            

        }
        public static int GetIndexLang()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Content", "Lan");
            string[] files = Directory.GetFiles(path, "*.json").Where(f => Path.GetFileNameWithoutExtension(f) != "LangName").ToArray(); ;

            for (int i = 0; i < files.Length; i++) {
                if (LangType == Path.GetFileNameWithoutExtension(files[i]))
                {
                    return i;
                }
            }
            return 0;
        }
        public static void LoadAllNameLang()
        {
            
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Content", "Lan", "LangName.json");
                string json = File.ReadAllText(path);
                _nameDict = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
            }
            catch 
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Content", "Lan");
                string[] files = Directory.GetFiles(path, "*.json");
                foreach (string file in files) {
                    string nameKey = Path.GetFileNameWithoutExtension(file);
                    _nameDict.Add(nameKey, nameKey);
                }
                
            }
        }

    }
}
