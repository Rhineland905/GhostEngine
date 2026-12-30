using GhostEngine.DesktopGL.GameEngine;
using GhostEngine.DesktopGL.GameEngine.SaveLoadData;
using System;
using System.IO;
using System.Linq;

namespace GhostEngine.Runtime
{
    // Точка входа экспортированной игры. Папка exe = папка проекта:
    // рядом лежат Content\, Levels\ и GameSettings.json.
    internal class Program
    {
        private static void Main(string[] args)
        {
            string level = FindFirstLevel();
            if (level == null)
            {
                return;
            }

            using var game = new GameRunner(level);
            game.Run();
        }

        private static string FindFirstLevel()
        {
            string gameFolder = AppContext.BaseDirectory;
            string levels = Path.Combine(gameFolder, "Levels");
            if (!Directory.Exists(levels))
            {
                return null;
            }

            // Первый уровень из настроек (Basic Settings / Exit -> First Level).
            // GameSettings.Load падает, если файла нет, поэтому сначала проверка.
            string first = null;
            if (File.Exists(Path.Combine(gameFolder, "GameSettings.json")))
            {
                first = GameSettings.Load(gameFolder).BasicSettings.FirstLevelPath;
            }
            if (!string.IsNullOrEmpty(first))
            {
                string path = Path.Combine(levels, first);
                if (File.Exists(path))
                {
                    return path;
                }
            }

            // Иначе первый .json по алфавиту.
            return Directory.GetFiles(levels, "*.json").OrderBy(f => f).FirstOrDefault();
        }
    }
}
