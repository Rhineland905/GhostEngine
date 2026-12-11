using GhostEngine.DesktopGL.GameEngine.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Settings
{
    internal class PlayerSetting
    {
        public int JumpUp { get; set; } = 15;
        public int Speed { get; set; } = 5;
        public float Gravity { get; set; } = 0.5f;
        public float MaxFall { get; set; } = 10;
        public int MaxHp { get; set; } = 3;

        
    }
}
