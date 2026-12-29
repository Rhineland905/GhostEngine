using GhostEngine.DesktopGL.Editor.Model;
using GhostEngine.DesktopGL.Editor.SaveLoadData;
using System;

namespace GhostEngine.DesktopGL.Editor
{
    internal enum EditorTool { Select, Paint, Erase, Move }

    internal static class EditorState
    {

        public const int DefaultLevelWidth = 64;
        public const int DefaultLevelHeight = 32;

        public static Level CurrentLevel { get; set; }
        public static EditorTool CurrentTool { get; set; } = EditorTool.Paint;

        public static GameSettings GameSettings { get; set; } = new GameSettings();

        public static Action<int, int> PickCell;
    }
}
