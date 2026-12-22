using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Settings
{

    internal class DeathScreenSettings
    {
        public string Title { get; set; } = "Game Over";
        public string Description { get; set; } = "Press Enter";
        public int Red { get; set; } = 255;
        public int Blue { get; set; } = 0;
        public int Green { get; set; } = 0;
        public bool ShowScore { get; set; } = true;
        public bool RestarFirstLevel { get; set; } = false;

    }

}
