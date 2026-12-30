using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static System.Net.Mime.MediaTypeNames;


namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class Slime
    {
        private float _waitTimer;
        private const float WaitTime = 1f;

        private bool _facingLeft;
        private const int Size = 32;
        private Vector2 Position;
        public int Damage;
        private int Speed;
        private Vector2 _end;
        private Vector2 _target;
        private Vector2 _start;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Slime(Vector2 position, int damage, float x2, float y2, int speed)
        {
            Position = position;
            _start = position;
            _end = new Vector2(x2 * 32, y2 * 32);
            _target = _end;
            Damage = damage;
            Speed = speed;
        }

        public void Update(Level level)
        {
            if (_waitTimer > 0) { 
                _waitTimer -= 1f / 60; 
                return; 
            }
            if (Vector2.Distance(Position, _target) <= Speed)
            {
                ChekSide();
                return;
            }
            if (TileCollider.Touches(level, Bounds, 1))
            {
                ChekSide();
            }
           
            Vector2 dir = _target - Position; dir.Normalize(); Position += dir * Speed;
            _facingLeft = dir.X > 0;
            int frontX;
            if (dir.X > 0)
            {
                frontX = Bounds.Right;
            }
            else
            {
                frontX = Bounds.Left - 1;
            }
            int cx = TileCollider.ToCell(frontX);
            int cy = TileCollider.ToCell(Bounds.Bottom);

            if (level.GetTile(cx, cy) == null)
            {
                ChekSide();
            }
        }


        private void ChekSide()
        {
            if (_target == _start)
            {
                _target = _end;
                _waitTimer = WaitTime;
            }
            else
            {
                _target = _start;
                _waitTimer = WaitTime;
            }
        }

        public void Draw(SpriteBatch sb, Sprite[] sprite, float time)
        {
            var dest = new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
            SpriteEffects flip = SpriteEffects.None;
            if (_facingLeft)
            {
                flip = SpriteEffects.FlipHorizontally;
            }
            if(_waitTimer > 0)
            {
                sprite[2].Draw(sb, dest, Color.White, flip);
            }
            else
            {
                int frame = (int)(time * 4) % 3;
                sprite[frame].Draw(sb, dest, Color.White, flip);
            }
        }
    }
}
