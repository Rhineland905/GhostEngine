using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal class Assets
    {
        public Sprite Platform, Spikes, FloorAllNull;
        public Sprite[,] Floor = new Sprite[4,4];
        public Sprite[] Heart = new Sprite[2];
        public Sprite[] Coin = new Sprite[2];
        public Sprite[] Player = new Sprite[2];

        private static Texture2D Load(GraphicsDevice gd, string path)
        {
            return Texture2D.FromFile(gd, Path.Combine(AppContext.BaseDirectory, "Content", "Sprites",path));
        }
        public void Load(GraphicsDevice gd) {
            //Heart
            Heart[0] = new Sprite(Load(gd, "Objects/HeartFull.png"),null);
            Heart[1] = new Sprite(Load(gd, "Objects/HeartEmpty.png"), null);

            //Floor
            Floor[0,0] = new Sprite(Load(gd, "Tiles/Floor_00.png"), null);
            Floor[1,0] = new Sprite(Load(gd, "Tiles/Floor_01.png"), null);
            Floor[2,0] = new Sprite(Load(gd, "Tiles/Floor_02.png"), null);
            Floor[3,0] = new Sprite(Load(gd, "Tiles/Floor_300.png"), null);

            Floor[0, 1] = new Sprite(Load(gd, "Tiles/Floor_10.png"), null);
            Floor[1, 1] = new Sprite(Load(gd, "Tiles/Floor_11.png"), null);
            Floor[2, 1] = new Sprite(Load(gd, "Tiles/Floor_12.png"), null);
            Floor[3, 1] = new Sprite(Load(gd, "Tiles/Floor_311.png"), null);

            Floor[0, 2] = new Sprite(Load(gd, "Tiles/Floor_20.png"), null);
            Floor[1, 2] = new Sprite(Load(gd, "Tiles/Floor_21.png"), null);
            Floor[2, 2] = new Sprite(Load(gd, "Tiles/Floor_22.png"), null);
            Floor[3, 2] = new Sprite(Load(gd, "Tiles/Floor_322.png"), null);

            Floor[0, 3] = new Sprite(Load(gd, "Tiles/Floor_30.png"), null);
            Floor[1, 3] = new Sprite(Load(gd, "Tiles/Floor_31.png"), null);
            Floor[2, 3] = new Sprite(Load(gd, "Tiles/Floor_32.png"), null);
            Floor[3, 3] = new Sprite(Load(gd, "Tiles/Floor_330.png"), null);

            //Coin 
            Coin[0] = new Sprite(Load(gd, "Objects/Coin1.png"), null);
            Coin[1] = new Sprite(Load(gd, "Objects/Coin2.png"), null);

            //Player 
            Player[0] = new Sprite(Load(gd, "Objects/Player/1.png"),null);
            Player[1] = new Sprite(Load(gd, "Objects/Player/2.png"),null);

        }

    }
}
