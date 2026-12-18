using FontStashSharp;
using GhostEngine.DesktopGL.GameEngine.Canvas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;


using System.IO;


namespace GhostEngine.DesktopGL.GameEngine.UI
{
    internal class Hud
    {
        public SpriteFontBase _font;
        


        public void Load(GraphicsDevice gd)
        {
            string paht = Path.Combine(Path.GetFullPath(GameRunner.projectFolder), "Content", "Fonts", "PressStart2P-Regular.ttf");
            var fontSystem = new FontSystem();
            fontSystem.AddFont(File.ReadAllBytes(paht));
            _font = fontSystem.GetFont(28);
        }

        public void DrawHeart(SpriteBatch sb, int hp, int maxHp, int screenWidth,Sprite[] sprite)
        {
            int size = 64,gap =4,margin=10;
            for (int i = 0; i < maxHp; i++) {
                int x = screenWidth - margin - (maxHp - i) * (size + gap);
                var rect = new Rectangle(x, margin, size, size);
                if (i < hp) {
                    sprite[0].Draw(sb,rect,Color.White);
                }else{
                    sprite[1].Draw(sb, rect, Color.White);
                }
                
            }
            
        }

        public void Draw(SpriteBatch sb, Texture2D pixel,int score)
        {
            sb.DrawString(_font, "Coins: " + score, new Vector2(10, 10), Color.White);
        }

        
    }
}
