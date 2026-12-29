using GhostEngine.DesktopGL.Editor.Model.Objects;
using GhostEngine.DesktopGL.Editor.SaveLoadData;
using GhostEngine.DesktopGL.Editor.Settings;
using Microsoft.Xna.Framework;

using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class SettingsPanel
    {
        private static VerticalStackPanel _panel;

        public static VerticalStackPanel Create()
        {
            _panel = new VerticalStackPanel
            {
                Width = 240,
                Spacing = 8,
                Padding = new Thickness(10),
                VerticalAlignment = VerticalAlignment.Stretch,
                Background = new SolidBrush(ButtonsEventsSettings.SurfaceColor),
                Border = new SolidBrush(ButtonsEventsSettings.BorderColor),
                BorderThickness = new Thickness(1, 0, 0, 0),
                Visible = false
            };
            
            return _panel;
        }
        

        public static void Show(GameObject obj)
        {
            if (_panel == null) return;
            _panel.Widgets.Clear();

           

            var header = new Panel
            {
                Background = null,
               
            };
            var exit = new Button
            {
                Width = 24,
                Height = 24,
                HorizontalAlignment = HorizontalAlignment.Right,
                Background = null,
                Content = new Label { 
                    Text = "X", 
                    OverTextColor = ButtonsEventsSettings.DimTextColor,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                },
                PressedBackground = new SolidBrush(new Color(200, 50, 50))
            };
            exit.Click += (s, e) =>
            {
                _panel.Visible = false;
                EditorState.GameSettings.Save();
            };
            

            Widget content;
            switch (obj.Definition.Id)
            {
                case 5:
                    EditorState.GameSettings = GameSettings.Load();

                    content = Exit.Create(obj);
                    break;
                case 1:
                    content = Player.Create(obj);
                    break;
                case 6:
                    content = CrumblingPlatform.Create(obj);
                    break;
                case 2:
                    content = Slime.Create(obj);
                    break;
                case 3:
                    content = Bat.Create(obj);
                    break;
                default:
                    content = null;
                    break;
            }


            _panel.Visible = content != null;
            if (content == null) return;
            string key = "Objects." + obj.Definition.Name.Replace(" ", "");
            header.Widgets.Add(new Label { Text = Localization.Get(key), VerticalAlignment = VerticalAlignment.Center });
            header.Widgets.Add(exit);
            _panel.Widgets.Add(header);
            _panel.Widgets.Add(new HorizontalSeparator());
            _panel.Widgets.Add(content);

        }
        public static void Show(int type,string title)
        {
            if (_panel == null) return;
            _panel.Widgets.Clear();

            EditorState.GameSettings = GameSettings.Load();

            var header = new Panel
            {
                Background = null,

            };

            var exit = new Button
            {
                Width = 24,
                Height = 24,
                HorizontalAlignment = HorizontalAlignment.Right,
                Background = null,
                Content = new Label
                {
                    Text = "X",
                    OverTextColor = ButtonsEventsSettings.DimTextColor,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                },
                PressedBackground = new SolidBrush(new Color(200, 50, 50))
            };
            exit.Click += (s, e) =>
            {
                _panel.Visible = false;
                EditorState.GameSettings.Save();
            };

            
            Widget content;
            switch (type)
            {
                case 1:
                    content = DeathScreen.Create();
                    break;
                case 2:
                    content = WinScreen.Create();
                    break;
                case 3:
                    content = BasicSettings.Create();
                    break;
                default:
                    content = null;
                    break;
            }
            

            _panel.Visible = content != null;
            if (content == null) return;

            header.Widgets.Add(new Label { Text = Localization.Get($"Propertis.{title}"), VerticalAlignment = VerticalAlignment.Center });
            header.Widgets.Add(exit);
            _panel.Widgets.Add(header);
            _panel.Widgets.Add(new HorizontalSeparator());
            _panel.Widgets.Add(content);

        }
    }
}
