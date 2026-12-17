using GhostEngine.DesktopGL.Editor.Config;
using GhostEngine.DesktopGL.Editor.Model.Objects;
using GhostEngine.DesktopGL.Editor.Settings;
using GhostEngine.DesktopGL.Editor.UI;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.File;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class Exit
    {
        public static Widget Create(GameObject obj)
        {
            var panel = new HorizontalStackPanel
            {
                Spacing = 0
            };
            obj.Properties.TryGetValue("NextLevel", out string value);

            var title = new Label { Text = Localization.Get("Propertis.Exit.NextLevel") };
            var box = new TextBox { Text = value ?? "", ClipToBounds = true ,Width=100};

            box.TextChangedByUser += (s, e) =>
            {
                obj.Properties["NextLevel"] = box.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };

            var folderButton = new Button
            {
                Width = 24,
                Height = 22,
                Padding = new Thickness(2),
                Content = new Image { Renderable = ToolChoice.LoadIcon("folder") }
            };
            folderButton.Click += (s, e) =>
            {
                var dialog = CreateFile(box, obj);
                dialog.ShowModal(ButtonsEvents.DesktopInstance);
            };

            obj.Properties.TryGetValue("lastLevel", out string lastLevel);
            var lastLevelButton = new CheckButton
            {
                Content = new Label { Text = Localization.Get("Propertis.Exit.lastLevel") },
                IsChecked = bool.TryParse(lastLevel, out bool b) && b
            };
            lastLevelButton.IsCheckedChanged += (s, e) =>
            {
                obj.Properties["lastLevel"] = Convert.ToString(lastLevelButton.IsChecked);
                EditorState.CurrentLevel.IsDirty = true;
            };


            panel.Widgets.Add(title);
            panel.Widgets.Add(box);
            panel.Widgets.Add(folderButton);

            var column = new VerticalStackPanel { Spacing = 4 };
            column.Widgets.Add(panel);
            column.Widgets.Add(lastLevelButton);


            return column;
        }
        private static FileDialog CreateFile(TextBox box, GameObject obj)
        {
            var dialog = new FileDialog(FileDialogMode.OpenFile)
            {
                Filter = "*.json",
                FilePath = ButtonsEvents.LevelsFolder() + "/Levels"
            };
            dialog.Closed += (s2, e2) =>
            {
                if (!dialog.Result) return;
                box.Text = Path.GetFileName(dialog.FilePath);
                obj.Properties["NextLevel"] = box.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };
            return dialog;
        }
    }
}
