using GhostEngine.DesktopGL.GameEngine.Canvas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace GhostEngine.DesktopGL.GameEngine.Triggers
{
    internal class Exit
    {
        public const int Size = 32;
        private Vector2 Position;
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
        public string NextLevel { get; set; }
        public bool LastLevel { get; set; }
        public Exit(Vector2 position,string next, bool lastLevel)
        {
            Position = position;
            NextLevel = next;
            LastLevel = lastLevel;
        }
        public void Draw(SpriteBatch sb, Sprite[] sprite)
        {
            var dest = new Rectangle(Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height);
            sprite[0].Draw(sb, dest, Color.White);
            dest = new Rectangle(Bounds.X, Bounds.Y - Bounds.Height, Bounds.Width, Bounds.Height);
            sprite[1].Draw(sb, dest, Color.White);
        }
        
    }
}
