using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Settings
{
    internal class WinScreenSettings
    {
        public string Title { get; set; } = "You win";
        public string Description { get; set; } = "Press Enter";
        public int Red { get; set; } = 218;
        public int Green { get; set; } = 165;
        public int Blue { get; set; } = 32;
        public bool ShowScore { get; set; } = true;
        public bool RestarFirstLevel { get; set; } = true;

    }
}
