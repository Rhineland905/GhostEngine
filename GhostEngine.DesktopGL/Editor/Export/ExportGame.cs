
using GhostEngine.DesktopGL.Editor.Settings;
using GhostEngine.DesktopGL.Editor.UI;
using Myra.Graphics2D.UI.File;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.Export
{
    internal class ExportGame
    {
        private static string exportPath;
        public static void Export()
        {
            if (String.IsNullOrEmpty(ButtonsEvents.PathLastProject)) { 
                MessageBox.ShowError(Localization.Get("ExportGame.NullProject"));
                return;
            }

            string levels = Path.Combine(ButtonsEvents.PathLastProject, "Levels");
            if (!Directory.Exists(levels) || Directory.GetFiles(levels, "*.json").Length == 0)
            {
                MessageBox.ShowError(Localization.Get("ExportGame.NoLevels"));
                return;
            }
            var ExportPath = new FileDialog(FileDialogMode.SaveFile) { Folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) };
            ExportPath.Closed += (s, a) =>
            {
                if (!ExportPath.Result) return;
                exportPath = ExportPath.FilePath;
                ExportProjectFiles(exportPath);
            };
            ExportPath.ShowModal(ButtonsEvents.DesktopInstance);

        }
        private static void ExportProjectFiles(string path)
        {
            Directory.CreateDirectory(path);
            Directory.CreateDirectory(path + "\\Content");
            Directory.CreateDirectory(path + "\\Content\\Fonts");
            Copy("Fonts");

            Directory.CreateDirectory(path + "\\Content\\Sounds");
            Copy("Sounds");

            CopySprites(path);
            Directory.CreateDirectory(path + "\\Levels");
            CopyLevels("Levels");

            CopyRunTime(path);

            string settings = Path.Combine(ButtonsEvents.PathLastProject, "GameSettings.json");
            if (File.Exists(settings)) File.Copy(settings, Path.Combine(path, "GameSettings.json"), true);
            else File.WriteAllText(Path.Combine(path, "GameSettings.json"), "{}");

            bool IconCopy = false;
            foreach(var file in Directory.GetFiles(Path.Combine(ButtonsEvents.PathLastProject, "Content"))){
                if (Path.GetExtension(file).ToLower() == ".ico")
                {
                    
                    File.Copy(file, Path.Combine(path, "Content", Path.GetFileName(file)), true);
                    IconCopy = true;
                }
                else if(Path.GetExtension(file).ToLower() == ".bmp")
                {
                    string pahtIcon = path + "\\Content";
                    File.Copy(file, Path.Combine(path, "Content", Path.GetFileName(file)), true);
                }
            }
            using Stream src = typeof(ExportGame).Assembly.GetManifestResourceStream("Icon.bmp");
            using FileStream dst = File.Create(Path.Combine(path, "Content", "Icon.bmp"));
            src.CopyTo(dst);

            using Stream src2 = typeof(ExportGame).Assembly.GetManifestResourceStream("Icon.ico");
            using FileStream dst2 = File.Create(Path.Combine(path, "Content", "Icon.ico"));
            src.CopyTo(dst2);
        }


        private static void Copy(string nameFol)
        {
            string appPath = Path.Combine(ButtonsEvents.PathLastProject, "Content");
            foreach (string file in Directory.GetFiles(appPath + "\\" + nameFol))
            {
                string destFile = Path.Combine(exportPath, "Content", nameFol, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }
        }

        private static void CopySprites(string copyPath)
        {
            Directory.CreateDirectory(Path.Combine(copyPath, "Content", "Sprites"));
            string appPath = Path.Combine(ButtonsEvents.PathLastProject, "Content", "Sprites");
            foreach (string folder in Directory.GetDirectories(appPath))
            {

                string path = Path.Combine(copyPath, "Content", "Sprites", Path.GetFileName(folder));
                Directory.CreateDirectory(path);

                foreach (string folderIn in Directory.GetDirectories(Path.Combine(appPath, Path.GetFileName(folder))))
                {
                    string pahtIn = Path.Combine(path, Path.GetFileName(folderIn));
                    Directory.CreateDirectory(pahtIn);
                    string rel = Path.GetRelativePath(Path.Combine(ButtonsEvents.PathLastProject, "Content"), folderIn);
                    Copy(rel);
                }
            }
        }
        
        private static void CopyLevels(string nameFol)
        {
            
            foreach (string file in Directory.GetFiles(ButtonsEvents.PathLastProject + "\\" + nameFol))
            {
                string destFile = Path.Combine(exportPath, nameFol, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }
        }


        private static void CopyRunTime(string path)
        {
            string runtime = Path.Combine(AppContext.BaseDirectory, "Runtime");
            foreach (string dir in Directory.GetDirectories(runtime, "*", SearchOption.AllDirectories)) Directory.CreateDirectory(Path.Combine(path, Path.GetRelativePath(runtime, dir)));
            foreach (string file in Directory.GetFiles(runtime, "*", SearchOption.AllDirectories)) File.Copy(file, Path.Combine(path, Path.GetRelativePath(runtime, file)), true);
        }
    }
}
