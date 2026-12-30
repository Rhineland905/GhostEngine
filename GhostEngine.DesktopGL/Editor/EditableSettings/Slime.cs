using GhostEngine.DesktopGL.Editor.Model.Objects;
using GhostEngine.DesktopGL.Editor.Settings;
using GhostEngine.DesktopGL.Editor.UI;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor.EditableSettings
{
    internal class Slime
    {
        public static Widget Create(GameObject obj)
        {
            var damage = new HorizontalStackPanel
            {
                Spacing = 0
            };

            obj.Properties.TryGetValue("Damage", out string damageOut );
            var damageTitle = new Label { Text = Localization.Get("Propertis.Slime.Damage") };
            var damageBox = new TextBox { Text = damageOut ?? "1", ClipToBounds = true,Width=100 };

            damageBox.TextChangedByUser += (s, e) =>
            {
                obj.Properties["Damage"] = damageBox.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };
            damage.Widgets.Add( damageTitle );
            damage.Widgets.Add( damageBox );

            var Coordinates = new HorizontalStackPanel
            {
                Spacing = 0
            };
            var xTitle = new Label { Text = "X: " };
            var yTitle = new Label { Text = "Y: " };

            obj.Properties.TryGetValue("X2", out string X);
            var xBox = new TextBox { Text = X ?? "", ClipToBounds = true, Width = 50 };
            xBox.TextChangedByUser += (s, e) =>
            {
                obj.Properties["X2"] = damageBox.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };

            obj.Properties.TryGetValue("Y2", out string Y);
            var yBox = new TextBox { Text = Y ?? "", ClipToBounds = true, Width = 50 };
            yBox.TextChangedByUser += (s, e) =>
            {
                obj.Properties["Y2"] = damageBox.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };

            var pick = new Button {
                Width = 24,
                Height = 22,
                Padding = new Thickness(2),
                Content = new Image { Renderable = ToolChoice.LoadIcon("pin") }
            };
            pick.Click += (s, e) => EditorState.PickCell = (x, y) =>
            {
                xBox.Text = x.ToString(); 
                yBox.Text = y.ToString();

                obj.Properties["X2"] = xBox.Text; 
                obj.Properties["Y2"] = yBox.Text;

                EditorState.CurrentLevel.IsDirty = true;
            };


            Coordinates.Widgets.Add(xTitle);
            Coordinates.Widgets.Add(xBox);
            Coordinates.Widgets.Add(yTitle);
            Coordinates.Widgets.Add(yBox);
            Coordinates.Widgets.Add(pick);

            var speed = new HorizontalStackPanel
            {
                Spacing = 0
            };
            var speedTitle = new Label { Text = Localization.Get("Propertis.Bat.Speed") + ": " };
            obj.Properties.TryGetValue("Speed", out string speedOut);
            var boxSpeed = new TextBox { Text = speedOut ?? "2", ClipToBounds = true, Width = 100 };
            boxSpeed.TextChangedByUser += (s, e) =>
            {
                obj.Properties["Speed"] = boxSpeed.Text;
                EditorState.CurrentLevel.IsDirty = true;
            };
            speed.Widgets.Add(speedTitle);
            speed.Widgets.Add(boxSpeed);

            var column = new VerticalStackPanel { Spacing = 4 };
            column.Widgets.Add(damage);
            column.Widgets.Add(speed);
            column.Widgets.Add(new HorizontalSeparator());
            column.Widgets.Add(Coordinates);
            return column;
        }
    }
}
