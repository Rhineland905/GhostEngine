using GhostEngine.DesktopGL.Editor.Settings;
using GhostEngine.DesktopGL.Editor.UI;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.File;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class BasicSettings
    {
        public static Widget Create()
        {
            var gs = EditorState.GameSettings.BasicSettings;
            var column = new VerticalStackPanel { Spacing = 4 };

            column.Widgets.Add(CreateTextbox(gs.Title, Localization.Get("Propertis.BasicSettings.Title"), "", t => gs.Title = t));
            column.Widgets.Add(new HorizontalSeparator());
            column.Widgets.Add(new Label { Text = Localization.Get("Propertis.BasicSettings.Background")+": " });
            column.Widgets.Add(CreateTextbox(gs.Red.ToString(), Localization.Get("Propertis.BasicSettings.Red"), "100", t => { if (int.TryParse(t, out int v)) gs.Red = v; }));
            column.Widgets.Add(CreateTextbox(gs.Green.ToString(), Localization.Get("Propertis.BasicSettings.Green"), "149", t => { if (int.TryParse(t, out int v)) gs.Green = v; }));
            column.Widgets.Add(CreateTextbox(gs.Blue.ToString(), Localization.Get("Propertis.BasicSettings.Blue"), "237", t => { if (int.TryParse(t, out int v)) gs.Blue = v; }));
            column.Widgets.Add(new HorizontalSeparator());
            column.Widgets.Add(new Label { Text = Localization.Get("Propertis.BasicSettings.Icon") + ": " });
            column.Widgets.Add(CreateIcon("bmp", gs.IconBmp, t => gs.IconBmp = t));
            column.Widgets.Add(CreateIcon("ico", gs.IconIco, t => gs.IconIco = t));

            return column;
        }
        private static HorizontalStackPanel CreateTextbox(string value, string name, string dvalue, Action<string> setValue)
        {
            var panel = new HorizontalStackPanel
            {
                Spacing = 0,
                Background = null
            };
            var title = new Label { Text = name + ": " };
            panel.Widgets.Add(title);

            var box = new TextBox { Text = value ?? dvalue, ClipToBounds = true, Width = 100 };
            box.TextChangedByUser += (s, e) =>
            {
                setValue(box.Text);
            };
            panel.Widgets.Add(box);
            return panel;

        }
        private static HorizontalStackPanel CreateIcon(string filter, string value, Action<string> setValue)
        {
            var panel = new HorizontalStackPanel
            {
                Spacing = 0
            };

            var title = new Label { Text = Localization.Get("Propertis.BasicSettings.IconSet") + $" (.{filter}): " };
            var box = new TextBox { Text = value ?? "", ClipToBounds = true, Width = 55 };

            box.TextChangedByUser += (s, e) =>
            {
                setValue(box.Text);
            };

            panel.Widgets.Add(title);
            panel.Widgets.Add(box);
            panel.Widgets.Add(CreateFolderButton(filter, box, setValue));
            return panel;
        }
        private static FileDialog CreateFile(string filter, TextBox box, Action<string> setValue)
        {
            var dialog = new FileDialog(FileDialogMode.OpenFile)
            {
                Filter = $"*.{filter}",
                Folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            dialog.Closed += (s, e) =>
            {
                if (!dialog.Result) return;
                string name = CopyToProject(dialog.FilePath);
                if (name == null) return;
                box.Text = name;
                setValue(name);
            };
            return dialog;
        }
        private static string CopyToProject(string source)
        {
            try
            {
                string content = Path.Combine(ButtonsEvents.PathLastProject, "Content");
                Directory.CreateDirectory(content);

                string name = Path.GetFileName(source);
                string target = Path.GetFullPath(Path.Combine(content, name));

                if (!string.Equals(Path.GetFullPath(source), target, StringComparison.OrdinalIgnoreCase))
                    File.Copy(source, target, true);
                return name;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.ShowError(ex.Message);
                return null;
            }
        }
        private static Button CreateFolderButton(string filter, TextBox box, Action<string> setValue)
        {
            var folderButton = new Button
            {
                Width = 24,
                Height = 22,
                Padding = new Thickness(2),
                Content = new Image { Renderable = ToolChoice.LoadIcon("folder") }
            };
            folderButton.Click += (s, e) =>
            {
                var dialog = CreateFile(filter, box, setValue);
                dialog.ShowModal(ButtonsEvents.DesktopInstance);
            };
            return folderButton;
        }
    }
}
