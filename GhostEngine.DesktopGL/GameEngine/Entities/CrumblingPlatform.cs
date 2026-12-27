using GhostEngine.DesktopGL.GameEngine.Canvas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class CrumblingPlatform
    {
        private const int Size = 32;

        private Vector2 Position;
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        private float fixTime;
        private float GoneTime;

        public bool IsGone;
        private float _timer;
        private float _goneTimer;
        
        public CrumblingPlatform(float Time,Vector2 position,float goneTimer)
        {
            fixTime = Time;
            GoneTime = goneTimer;
            IsGone = false;
            Position = position;
        }

        public void Draw(SpriteBatch sb, Sprite[] sprite)
        {
            if (IsGone)
            {
                sprite[2].Draw(sb, Bounds, Color.White);
                return;
            }else { 
                int frame = Math.Min((int)(_timer / fixTime * sprite.Length), sprite.Length - 1);
                sprite[frame].Draw(sb, Bounds, Color.White);
            }
        }

        public bool Update(Rectangle player) {
            if (IsGone)
            {
                _goneTimer += 1f / 60;
                if (_goneTimer >= GoneTime)
                {
                    IsGone = false;
                    _goneTimer = 0;
                    _timer = 0;
                }
                return false;
            }

            var feet = new Rectangle(player.X, player.Bottom, player.Width, 1);
            bool onTop = feet.Intersects(Bounds);

            if (onTop || _timer > 0) _timer += 1f / 60;
            if (_timer >= fixTime)
            {
                IsGone = true;
                return true;
            }
            return false;

        }


    }
}
