using GhostEngine.DesktopGL.Editor.EditableSettings;
using GhostEngine.DesktopGL.Editor.UI;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace GhostEngine.DesktopGL.Editor.Canvas
{
    internal class PlacementTool
    {
        

        public static void Update(MouseState current, MouseState previous, bool isActive)
        {
            if (!isActive) return;
            if(!WorkSpace.ScreenBounds.Contains(current.Position)) return;
            if (ButtonsEvents.SettingsWindowInstance != null) return;
            var level = EditorState.CurrentLevel;
            if (level == null) return;

            
            var area = WorkSpace.ScreenBounds;
            var world = Camera.ScreenToWorld(current.Position, area);
            int x = (int)System.Math.Floor(world.X / GridRenderer.CellSize);
            int y = (int)System.Math.Floor(world.Y / GridRenderer.CellSize);


            if (EditorState.PickCell != null && JustPressed(current.LeftButton, previous.LeftButton))
            {
                EditorState.PickCell(x, y);
                EditorState.PickCell = null;
                return;
            }

            if (JustPressed(current.LeftButton, previous.LeftButton) && (ToolChoice.CheckToolState() == 2 || ToolChoice.CheckToolState() == 3))
            {
                if (level.RemoveObjectAt(x, y))
                {
                    History.Save();
                }
                else if (ToolChoice.CheckToolState() == 2)
                {
                    History.Save();
                }

            }
            int wheelDelta = current.ScrollWheelValue - previous.ScrollWheelValue;


            if (current.LeftButton == ButtonState.Pressed && PaletteList.SelectedTile != null && ToolChoice.CheckToolState() == 2)
            {
                level.SetTile(x, y, PaletteList.SelectedTile);
               
            }
            else if (JustPressed(current.LeftButton, previous.LeftButton) && PaletteList.SelectedObject != null && ToolChoice.CheckToolState() == 2)
            {
                level.PlaceObject(x, y, PaletteList.SelectedObject);
                
            }
            else if (current.LeftButton == ButtonState.Pressed && ToolChoice.CheckToolState() == 3)
            {
                if (!level.RemoveObjectAt(x, y))
                {
                    level.SetTile(x, y, null);
                   
                }
            }
            else if (wheelDelta != 0)
            {
                Camera.ZoomAt(wheelDelta, current.Position, area);
            }
            else if (ToolChoice.CheckToolState() == 4 && current.LeftButton == ButtonState.Pressed || current.MiddleButton == ButtonState.Pressed) 
            {
                Camera.Offset -= (current.Position - previous.Position).ToVector2();
                return;
            }
            if (JustPressed(current.LeftButton, previous.LeftButton) && ToolChoice.CheckToolState() == 1)
            {
                var obj = level.GetObjectAt(x, y);
                if (obj != null)
                {
                    SettingsPanel.Show(obj);
                }
                return;
            }
            
        }

        private static bool JustPressed(ButtonState current, ButtonState previous)
        {
            return current == ButtonState.Pressed && previous == ButtonState.Released;
        }

    }
}
