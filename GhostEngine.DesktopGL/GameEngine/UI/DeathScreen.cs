using FontStashSharp;
using GhostEngine.DesktopGL.GameEngine.Settings;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.UI
{
    internal class DeathScreen
    {
        public void Draw(SpriteBatch sb,Texture2D pixel,SpriteFontBase font, DeathScreenSettings s, int score, int screenW, int screenH)
        {
            sb.Draw(pixel, new Rectangle(0, 0, screenW, screenH), new Color(s.Red, s.Green, s.Blue) * 0.7f);

            DrawCentered(sb, font, s.Title, screenW, screenH / 2 - 60);
            if (s.ShowScore)
            {
                DrawCentered(sb, font, "Coins: " + score, screenW, screenH / 2);
            }
            DrawCentered(sb, font, s.Description, screenW, screenH / 2 + 60);
        }

        private void DrawCentered(SpriteBatch sb, SpriteFontBase font, string text, int screenW, int y)
        {
            Vector2 size = font.MeasureString(text);
            sb.DrawString(font, text, new Vector2((screenW - size.X) / 2, y), Color.White);
        }
    }
}
