using GhostEngine.DesktopGL.Editor.Model.Objects;
using GhostEngine.DesktopGL.Editor.Settings;
using Myra.Graphics2D.UI;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;


namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class Player
    {
        public static Widget Create(GameObject obj)
        {
            var column = new VerticalStackPanel { Spacing = 4 };
            column.Widgets.Add(CreateTextbox(obj,Localization.Get("Propertis.Player.MaxHP"),"MaxHP","3"));
            column.Widgets.Add(CreateTextbox(obj, Localization.Get("Propertis.Player.speed"), "speed", "5"));
            column.Widgets.Add(CreateTextbox(obj, Localization.Get("Propertis.Player.jump"), "jumpUp", "15"));
            column.Widgets.Add(CreateTextbox(obj, Localization.Get("Propertis.Player.gravity"), "gravity", "0.5"));
            column.Widgets.Add(CreateTextbox(obj, Localization.Get("Propertis.Player.maxFall"), "maxFall", "10"));


            return column;
        }

        private static HorizontalStackPanel CreateTextbox(GameObject obj,string name,string pr,string dvalue)
        {
            var panel = new HorizontalStackPanel { 
                Background = null
            };
            var title = new Label { Text = name+": " };
            panel.Widgets.Add(title);

            obj.Properties.TryGetValue(pr, out string value);
            var box = new TextBox { Text = value ?? dvalue, ClipToBounds = true, Width = 100 };

            box.TextChangedByUser += (s, e) =>
            {
                obj.Properties[pr] = box.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };
            panel.Widgets.Add(box);

            return panel;
        }

    }
}
