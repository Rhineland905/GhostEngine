using GhostEngine.DesktopGL.Editor.Settings;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.UI
{
    internal class MenuBar
    {
        public static Panel CreateMenuBar()
        {
            var menu = new HorizontalMenu
            {
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            var file = new MenuItem { Text = Localization.Get("MenuBar.File") };
            AddItem(file, "New Project", "MenuBar.NewProject", "Ctrl+N");
            AddItem(file, "Open Project", "MenuBar.OpenProject", "Ctrl+P");
            AddItem(file, "New Level", "MenuBar.NewLevel", "");
            AddItem(file, "Open", "MenuBar.Open", "Ctrl+O");
            AddItem(file, "Save", "MenuBar.Save", "Ctrl+S");
            file.Items.Add(new MenuSeparator());
            AddItem(file, "Settings", "MenuBar.Settings", "");
            file.Items.Add(new MenuSeparator());
            AddItem(file, "Exit", "MenuBar.Exit", "Alt+F4");

            menu.Items.Add(file);

            var deathScreen = new MenuItem { Text = Localization.Get("MenuBar.DeathScreen") };
            deathScreen.Selected += (s, e) => ButtonsEvents.HandleMenuEvent("Death Screen");
            menu.Items.Add(deathScreen);

            var winScreen = new MenuItem { Text = Localization.Get("MenuBar.WinScreen") };
            winScreen.Selected += (s, e) => ButtonsEvents.HandleMenuEvent("Win Screen");
            menu.Items.Add(winScreen);

            var playButton = new Button
            {
                Content = new Label { Text = Localization.Get("MenuBar.Play") },
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(12, 2),
                Margin = new Thickness(0, 0, 8, 0),
                Background = new SolidBrush(new Color(46, 160, 67)),
                OverBackground = new SolidBrush(new Color(63, 185, 80)),
                PressedBackground = new SolidBrush(new Color(35, 134, 54)),

            };
            playButton.Click += (s, e) => ButtonsEvents.PlayButton();

            var bar = new Panel();
            bar.Widgets.Add(menu);
            bar.Widgets.Add(playButton);

            return bar;
        }
        private static void AddItem(MenuItem parent, string command, string textKey, string shortcut)
        {
            var item = new MenuItem { Text = Localization.Get(textKey), ShortcutText = shortcut };
            item.Selected += (s, e) => ButtonsEvents.HandleMenuEvent(command);
            parent.Items.Add(item);
        }
    }
}
