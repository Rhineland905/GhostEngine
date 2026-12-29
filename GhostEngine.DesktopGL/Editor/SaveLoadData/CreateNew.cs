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
                ButtonsEvents.PathLastProject = path;

                Directory.CreateDirectory(path);
                Directory.CreateDirectory(path + "\\Content");

                //Create Fonts
                Directory.CreateDirectory(path + "\\Content\\Fonts");
                Copy("Fonts");

                //Sounds
                Directory.CreateDirectory(path + "\\Content\\Sounds");
                Copy("Sounds");

                /*
                //Create Sprites
                Directory.CreateDirectory(path + "\\Content\\Sprites");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Tiles");

                //Create Sprites Objects
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects\\Coins");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects\\Exit");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects\\Hearts");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects\\Player");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Objects\\CrumblingPlatform");

                //Create Sprites Tiles
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Tiles\\Floor");
                Directory.CreateDirectory(path + "\\Content\\Sprites\\Tiles\\Platforms");


                //Others Folders
                Directory.CreateDirectory(path + "\\Levels");
                Directory.CreateDirectory(path + "\\Lang");

                //Copy Fonts
                Copy("Fonts");

                //Copy Sounds
                Copy("Sounds");

                //Copy Sprites Objects
                Copy("Sprites\\Objects\\Coins");
                Copy("Sprites\\Objects\\Exit");
                Copy("Sprites\\Objects\\Hearts");
                Copy("Sprites\\Objects\\Player");
                Copy("Sprites\\Objects\\CrumblingPlatform");


                //Copy Sprites Tiles
                Copy("Sprites\\Tiles\\Floor");
                Copy("Sprites\\Tiles\\Platforms");
                Copy("Sprites\\Tiles\\");
                */
                CopySprites();

            }
            catch (Exception ex) { MessageBox.ShowError(ex.Message); }
            
        }

        private static void CopySprites()
        {
            Directory.CreateDirectory(Path.Combine(ButtonsEvents.PathLastProject, "Content", "Sprites"));
            string appPath = Path.Combine(AppContext.BaseDirectory, "Content","Sprites");
            foreach (string folder in Directory.GetDirectories(appPath))
            {
    
                string path = Path.Combine(ButtonsEvents.PathLastProject, "Content", "Sprites", Path.GetFileName(folder));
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

