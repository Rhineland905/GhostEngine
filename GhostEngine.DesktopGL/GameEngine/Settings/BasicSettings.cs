using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Settings
{
    internal class BasicSettings
    {
       
        public string Title { get; set; } = "GhostEngine";
        public int Red { get; set; } = 100;
        public int Green { get; set; } = 149;
        public int Blue { get; set; } = 237;
        public string IconBmp { get; set; } = "";
        public string FirstLevelPath { get; set; } = "";

    }
}
