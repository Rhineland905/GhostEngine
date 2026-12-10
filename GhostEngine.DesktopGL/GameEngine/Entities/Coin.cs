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

        private bool state =false;
        public Coin(Vector2 position ) {
            Position = position;
        }

        public const int Size = 24;

        public void Draw(SpriteBatch sb, Sprite[] sprite, float time)
        {

            int bob = (int)(Math.Sin(time * 4 + Position.X * 0.1f) * 3);
            var dest = new Rectangle(Bounds.X, Bounds.Y + bob, Bounds.Width, Bounds.Height);
            int frame = (int)(time * 2) % sprite.Length;
            sprite[frame].Draw(sb, dest, Color.White);

        }

    }
}
