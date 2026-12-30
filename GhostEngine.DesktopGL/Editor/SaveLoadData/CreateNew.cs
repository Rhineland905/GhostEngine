using GhostEngine.DesktopGL.Editor.Settings;
using GhostEngine.DesktopGL.Editor.UI;
using System;
using System.Diagnostics;
using System.IO;

namespace GhostEngine.DesktopGL.Editor.SaveLoadData
{
    internal class CreateNew
    {
        static public void Create(string path) {
            try
            {
                if (Directory.Exists(path))
                {
                    MessageBox.ShowError(Localization.Get("CreateNew.ThisFolderAlreadyExists"));
                    return;
                }
               

                Directory.CreateDirectory(path);
                Directory.CreateDirectory(path + "\\Content");

                //Create Fonts
                Directory.CreateDirectory(path + "\\Content\\Fonts");
                Copy("Fonts");

                //Sounds
                Directory.CreateDirectory(path + "\\Content\\Sounds");
                Copy("Sounds");

                CopySprites(path);
                Directory.CreateDirectory(path + "\\Levels");

            }
            catch (Exception ex) { MessageBox.ShowError(ex.Message); }
            
        }

        private static void CopySprites(string copyPath)
        {
            Directory.CreateDirectory(Path.Combine(copyPath, "Content", "Sprites"));
            string appPath = Path.Combine(AppContext.BaseDirectory, "Content","Sprites");
            foreach (string folder in Directory.GetDirectories(appPath))
            {
    
                string path = Path.Combine(copyPath, "Content", "Sprites", Path.GetFileName(folder));
                Directory.CreateDirectory(path);
         
                foreach (string folderIn in Directory.GetDirectories(Path.Combine(appPath,Path.GetFileName(folder)))){
                    string pahtIn = Path.Combine(path,Path.GetFileName(folderIn));
                    Directory.CreateDirectory(pahtIn);
                    string rel = Path.GetRelativePath(Path.Combine(AppContext.BaseDirectory, "Content"), folderIn);
                    Copy(rel);
                }
            }
        }

        private static void Copy(string nameFol) {
            string appPath = Path.Combine(AppContext.BaseDirectory, "Content");
            foreach (string file in Directory.GetFiles(appPath + "\\" +nameFol))
            {
                string destFile = Path.Combine(ButtonsEvents.PathLastProject + "\\Content\\" + nameFol, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }
        }
    }
    
}

