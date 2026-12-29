using GhostEngine.DesktopGL.Editor.SaveLoadData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.Editor
{
    internal class History
    {
        private static readonly LinkedList<LevelData> _undo = new LinkedList<LevelData>();
        private static readonly Stack<LevelData> _redo = new Stack<LevelData>();

        public static void Save()
        {
            _undo.AddLast(SaveLevel.ToData(EditorState.CurrentLevel));
            if (_undo.Count > 10) _undo.RemoveFirst();
            _redo.Clear();
        }
        public static void Undo()
        {
            if(_undo.Count<=0) return;
            _redo.Push(SaveLevel.ToData(EditorState.CurrentLevel));
            EditorState.CurrentLevel = SaveLevel.FromData(_undo.Last.Value);
            _undo.RemoveLast();
        }
        public static void Redo() {
            if (_redo.Count <= 0) return;
            _undo.AddLast(SaveLevel.ToData(EditorState.CurrentLevel));
            if (_undo.Count > 10) _undo.RemoveFirst();
            EditorState.CurrentLevel = SaveLevel.FromData(_redo.Pop());
        }

    }
}
