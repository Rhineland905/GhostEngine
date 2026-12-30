using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal class Assets
    {
        public Sprite Spikes, FloorAllNull;
        public Sprite[,] Floor = new Sprite[4, 4];
        public Sprite[] Heart = new Sprite[2];
        public Sprite[] Coin = new Sprite[2];
        public Sprite[] Player = new Sprite[2];
        public Sprite Platform;
        public Sprite[] CrumblingPlatform = new Sprite[3];
        public Sprite[] Exit = new Sprite[2];
        public Sprite[] Bat = new Sprite[3];
        public Sprite[] Slime = new Sprite[3];

        private static Texture2D Load(GraphicsDevice gd, string path)
        {
            return Texture2D.FromFile(gd, Path.Combine(Path.GetFullPath(GameRunner.projectFolder), "Content", "Sprites",path));
        }
        public void Load(GraphicsDevice gd) {
            //Heart
            Heart[0] = new Sprite(Load(gd, "Objects/Hearts/HeartFull.png"),null);
            Heart[1] = new Sprite(Load(gd, "Objects/Hearts/HeartEmpty.png"), null);

            //Floor
            Floor[0,0] = new Sprite(Load(gd, "Tiles/Floor/Floor_00.png"), null);
            Floor[1,0] = new Sprite(Load(gd, "Tiles/Floor/Floor_01.png"), null);
            Floor[2,0] = new Sprite(Load(gd, "Tiles/Floor/Floor_02.png"), null);
            Floor[3,0] = new Sprite(Load(gd, "Tiles/Floor/Floor_300.png"), null);

            Floor[0, 1] = new Sprite(Load(gd, "Tiles/Floor/Floor_10.png"), null);
            Floor[1, 1] = new Sprite(Load(gd, "Tiles/Floor/Floor_11.png"), null);
            Floor[2, 1] = new Sprite(Load(gd, "Tiles/Floor/Floor_12.png"), null);
            Floor[3, 1] = new Sprite(Load(gd, "Tiles/Floor/Floor_311.png"), null);

            Floor[0, 2] = new Sprite(Load(gd, "Tiles/Floor/Floor_20.png"), null);
            Floor[1, 2] = new Sprite(Load(gd, "Tiles/Floor/Floor_21.png"), null);
            Floor[2, 2] = new Sprite(Load(gd, "Tiles/Floor/Floor_22.png"), null);
            Floor[3, 2] = new Sprite(Load(gd, "Tiles/Floor/Floor_322.png"), null);

            Floor[0, 3] = new Sprite(Load(gd, "Tiles/Floor/Floor_30.png"), null);
            Floor[1, 3] = new Sprite(Load(gd, "Tiles/Floor/Floor_31.png"), null);
            Floor[2, 3] = new Sprite(Load(gd, "Tiles/Floor/Floor_32.png"), null);
            Floor[3, 3] = new Sprite(Load(gd, "Tiles/Floor/Floor_330.png"), null);

            //Coin 
            Coin[0] = new Sprite(Load(gd, "Objects/Coins/Coin1.png"), null);
            Coin[1] = new Sprite(Load(gd, "Objects/Coins/Coin2.png"), null);

            //Player 
            Player[0] = new Sprite(Load(gd, "Objects/Player/1.png"),null);
            Player[1] = new Sprite(Load(gd, "Objects/Player/2.png"),null);

            Spikes = new Sprite(Load(gd, "Tiles/Spike/Spike.png"),null);

            //Platform
            Platform = new Sprite(Load(gd, "Tiles/Platforms/Platform1.png"), null);

            //CrumblingPlatform
            CrumblingPlatform[0] = new Sprite(Load(gd, "Objects/CrumblingPlatform/1.png"),null);
            CrumblingPlatform[1] = new Sprite(Load(gd, "Objects/CrumblingPlatform/2.png"),null);
            CrumblingPlatform[2] = new Sprite(Load(gd, "Objects/CrumblingPlatform/3.png"),null);

            //Exit
            Exit[0] = new Sprite(Load(gd, "Objects/Exit/Exit1.png"), null);
            Exit[1] = new Sprite(Load(gd, "Objects/Exit/Exit2.png"), null);

            //Bat 
            Bat[0] = new Sprite(Load(gd, "Objects/Bat/1.png"), null);
            Bat[1] = new Sprite(Load(gd, "Objects/Bat/2.png"), null);
            Bat[2] = new Sprite(Load(gd, "Objects/Bat/3.png"), null);

            //Slime
            Slime[0] = new Sprite(Load(gd, "Objects/Slime/1.png"), null);
            Slime[1] = new Sprite(Load(gd, "Objects/Slime/2.png"), null);
            Slime[2] = new Sprite(Load(gd, "Objects/Slime/3.png"), null);
        }

    }
}
