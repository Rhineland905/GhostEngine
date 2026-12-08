using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Canvas
{
    internal class Camera
    {
        public Vector2 Position;

        public Matrix Transform => Matrix.CreateTranslation(-Position.X, -Position.Y, 0);

        public void Follow(Rectangle target, int screenW, int screenH, int levelW, int levelH)
        {
            Vector2 wanted = new Vector2(target.Center.X - screenW / 2f, target.Center.Y - screenH / 2f);
            Position = Vector2.Lerp(Position, wanted, 0.1f);

            Position.X = MathHelper.Clamp(Position.X, 0, Math.Max(0, levelW - screenW));
            Position.Y = MathHelper.Clamp(Position.Y, 0, Math.Max(0, levelH - screenH));
        }
    }
}
