using GhostEngine.DesktopGL.GameEngine.Entities;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Input
{
    internal class InputState
    {
        private static KeyboardState _current;
        private static KeyboardState _previous;

        public static bool IsDown(Keys key)
        {
            _current = Keyboard.GetState();
            if (_current.IsKeyDown(key))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public static void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }


        public static bool JustPressed(Keys key)
        {
            return _current.IsKeyDown(key) && _previous.IsKeyUp(key);
        }
    }
}
