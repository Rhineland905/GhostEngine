using GhostEngine.DesktopGL.Editor.Model.Objects;
using GhostEngine.DesktopGL.Editor.Settings;
using Myra.Graphics2D.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class CrumblingPlatform
    {
        public static Widget Create(GameObject obj)
        {
            var panel = new HorizontalStackPanel
            {
                Spacing = 0
            };
            obj.Properties.TryGetValue("Time", out string value);
            var title = new Label { Text = Localization.Get("Propertis.CrumblingPlatform.Time") };

            var time = new TextBox { Text = value ?? "30", ClipToBounds = true, Width = 100 };

            time.TextChangedByUser += (s, e) =>
            {
                obj.Properties["Time"] = time.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };

            var panel2 = new HorizontalStackPanel
            {
                Spacing = 0
            };
            var title2 = new Label { Text = Localization.Get("Propertis.CrumblingPlatform.ResetTime") };

            obj.Properties.TryGetValue("ResetTime", out string value2);
            var restTime = new TextBox { Text = value2 ?? "30", ClipToBounds = true, Width = 100 };

            restTime.TextChangedByUser += (s, e) =>
            {
                obj.Properties["ResetTime"] = restTime.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };

            panel.Widgets.Add(title);
            panel.Widgets.Add(time);

            panel2.Widgets.Add(title2);
            panel2.Widgets.Add(restTime);
            var column = new VerticalStackPanel { Spacing = 4 };

            column.Widgets.Add(panel);
            column.Widgets.Add(panel2);

            return column;
        }
    }
}
