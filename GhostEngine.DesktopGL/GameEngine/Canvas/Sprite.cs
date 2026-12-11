using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal class Sprite{
        private Rectangle? Source;
        private Texture2D Texture;
        public Sprite(Texture2D Texture, Rectangle? Source)
        {
            this.Texture = Texture;
            this.Source = Source;
        }
        public void Draw(SpriteBatch sb, Rectangle dest, Color color)
        {
            sb.Draw(Texture, dest, Source, color);
        }
        public void Draw(SpriteBatch sb, Rectangle dest, Color color, SpriteEffects flip)
        {
            sb.Draw(Texture, dest, Source, color, 0f, Vector2.Zero, flip, 0f);
        }

    }
}
