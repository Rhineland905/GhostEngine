using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.UI
{
    internal class Hud
    {
        private SpriteFontBase _font;

       

        public void Load()
        {
            string paht = Path.Combine(AppContext.BaseDirectory, "Content", "Fonts", "PressStart2P-Regular.ttf");
            var fontSystem = new FontSystem();
            fontSystem.AddFont(File.ReadAllBytes(paht));
            _font = fontSystem.GetFont(28);
        }

        public void Draw(SpriteBatch sb, Texture2D pixel,int score)
        {
            sb.DrawString(_font, "Coins: " + score, new Vector2(10, 10), Color.White);
        }
    }
}
