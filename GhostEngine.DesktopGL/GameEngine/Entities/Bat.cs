
using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Reflection.Metadata;

namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class Bat
    {
        private bool _facingLeft;
        private const int Size = 48;
        private Vector2 Position;
        public int Damage;
        private int Speed;
        private Vector2 _end;
        private Vector2 _target;
        private Vector2 _start;


        public Rectangle Bounds => new Rectangle((int)Position.X + 12, (int)Position.Y + 12, 24, 24);
        public Bat(Vector2 position,int damage,float x2, float y2,int speed)
        {
            Position = position;
            _start = position - new Vector2(8, 8);
            _end = new Vector2(x2 * 32 - 8, y2 * 32 - 8);
            _target = _end;
            Damage = damage;
            Speed = speed;
        }

        public void Update(Level level)
        {
            if(Vector2.Distance(Position, _target) <= Speed)
            {
                Position = _target;
                if (_target == _start)
                {
                    _target = _end;
                }
                else{
                    _target = _start;
                }
                return;
            }
            if(TileCollider.Touches(level, Bounds, 1))
            {
                if (_target == _start)
                {
                    _target = _end;
                }
                else
                {
                    _target = _start;
                }
                
            }
            Vector2 dir = _target - Position; dir.Normalize(); Position += dir * Speed;
            _facingLeft = dir.X > 0;
        }


        public void Draw(SpriteBatch sb, Sprite[] sprite, float time)
        {
            int frame = (int)(time * 10) % sprite.Length;
            var dest = new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
            SpriteEffects flip = SpriteEffects.None;
            if (_facingLeft)
            {
                flip = SpriteEffects.FlipHorizontally;
            }
            sprite[frame].Draw(sb, dest, Color.White, flip);
        }
    }
}
