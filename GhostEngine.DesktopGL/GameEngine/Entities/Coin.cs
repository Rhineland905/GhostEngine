using FontStashSharp;
using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Model;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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

        public void Draw(SpriteBatch sb, Texture2D pixel)
        {
            sb.Draw(pixel, Bounds, Color.Gold);
        }

    }
}
