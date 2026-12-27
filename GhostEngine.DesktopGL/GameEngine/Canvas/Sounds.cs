using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal class Sounds
    {
        public SoundEffect Coin, Crumble, Death, Exit, Hurt, Jump, Land, Win;


        private static SoundEffect Load(string name)
        {
            string path = Path.Combine(Path.GetFullPath(GameRunner.projectFolder), "Content", "Sounds", name);
            return SoundEffect.FromFile(path);
        }

        public void Load()
        {
            Coin = Load("coin.wav");
            Crumble = Load("crumble.wav");
            Death = Load("death.wav");
            Exit = Load("exit.wav");
            Hurt = Load("hurt.wav");
            Jump = Load("jump.wav");
            Land = Load("land.wav");
            Win = Load("win.wav");
        }
    }
}
