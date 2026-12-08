using FontStashSharp;
using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Model;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class Coin
    {
        private Vector2 Position;
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Coin(Vector2 position ) {
            Position = position;
        }

        public const int Size = 24;

        public void Draw(SpriteBatch sb, Texture2D sheet, float time)
        {
            int bob = (int)(Math.Sin(time * 4 + Position.X * 0.1f) * 3);
            var dest = new Rectangle(Bounds.X, Bounds.Y + bob, Bounds.Width, Bounds.Height);

            sb.Draw(sheet, dest, new Rectangle(41 * 16, 3 * 16, 16, 16), Color.White);
        }

    }
}
