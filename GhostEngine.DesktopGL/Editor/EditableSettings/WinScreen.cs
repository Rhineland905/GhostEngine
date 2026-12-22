using GhostEngine.DesktopGL.Editor.Settings;
using Myra.Graphics2D.UI;
using System;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class WinScreen
    {
        public static Widget Create()
        {
            var panel = new HorizontalStackPanel
            {
                Spacing = 0
            };
            var gs = EditorState.GameSettings.WinScreen;
            var column = new VerticalStackPanel { Spacing = 4 };

            column.Widgets.Add(CreateTextbox(gs.Title, Localization.Get("Propertis.WinScreen.Title"), "", t => gs.Title = t));
            column.Widgets.Add(CreateTextbox(gs.Description, Localization.Get("Propertis.WinScreen.Description"), "", t => gs.Description = t));
            column.Widgets.Add(CreateTextbox(gs.Red.ToString(), Localization.Get("Propertis.WinScreen.Red"), "255", t => { if (int.TryParse(t, out int v)) gs.Red = v; }));
            column.Widgets.Add(CreateTextbox(gs.Green.ToString(), Localization.Get("Propertis.WinScreen.Green"), "0", t => { if (int.TryParse(t, out int v)) gs.Green = v; }));
            column.Widgets.Add(CreateTextbox(gs.Blue.ToString(), Localization.Get("Propertis.WinScreen.Blue"), "0", t => { if (int.TryParse(t, out int v)) gs.Blue = v; }));

            var showScroce = new CheckButton
            {
                Content = new Label { Text = Localization.Get("Propertis.WinScreen.ShowScore") },
                IsChecked = gs.ShowScore
            };

            showScroce.IsCheckedChanged += (s, e) =>
            {
                gs.ShowScore = showScroce.IsChecked;
            };
            

            var restarFirstLevel = new CheckButton
            {
                Content = new Label { Text = Localization.Get("Propertis.WinScreen.RestartFromFirstLevel") },
                IsChecked = gs.RestarFirstLevel
            };

            restarFirstLevel.IsCheckedChanged += (s, e) =>
            {
                gs.RestarFirstLevel = restarFirstLevel.IsChecked;
            };

            column.Widgets.Add(showScroce);
            column.Widgets.Add(restarFirstLevel);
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
    }
}
