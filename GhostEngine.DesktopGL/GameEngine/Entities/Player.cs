using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class Player
    {
        public static Vector2 Position;
        public static Vector2 Velocity;
        private Vector2 _spawn;

        private const int speed = 5;

        private const int jumpUp = 15;
        private static bool IsOnGround=true;

        private const float gravity = 0.5f;
        private const float maxFall = 10;

        public const int Size = 24;

        public int Hp { get; set; } = 3;
        public const int MaxHp = 3;
        public bool IsDead = false;
        private float _invincible;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
        public Player(Vector2 start) { 
            Position = start;
            _spawn = start;
        }

        public void Update(Level level,int levelHeight)
        {
            if (_invincible > 0) _invincible -= 1f / 60;

            Velocity.X = 0;
            if (InputState.JustPressed(Keys.W) && IsOnGround)
            {
                Velocity.Y = -jumpUp;
            }
            if (InputState.IsDown(Keys.D)) { 
                Velocity.X = speed;
            }
            if (InputState.IsDown(Keys.A)) { 
                Velocity.X = -speed;
            }
            Velocity.Y = Math.Min(Velocity.Y + gravity, maxFall);

            Position.X += Velocity.X;
            if (TileCollider.Hits(level, Bounds))
            {
                int dir = 0;
                if (Velocity.X > 0)
                {
                    dir = -1;
                }
                else
                {
                    dir = 1;
                }
                
                while (TileCollider.Hits(level, Bounds)) {
                    Position.X += dir;
                } 
                Velocity.X = 0;
            }
            
            IsOnGround = false;
            Position.Y += Velocity.Y;
            if (TileCollider.Hits(level, Bounds))
            {
                int dir = 0;
                if (Velocity.Y > 0)
                {
                    dir = -1;
                }
                else {
                    dir = 1;
                }
                while (TileCollider.Hits(level, Bounds)) {
                    Position.Y += dir;
                }
                
                if (Velocity.Y > 0) IsOnGround = true;
                Velocity.Y = 0;
            }
            
            if(Position.Y == levelHeight-Size)
            {
                Respawn();
                TakeDamage(1);
            }


        }

        public void Draw(SpriteBatch sb, Texture2D pixel)
        {
            sb.Draw(pixel, new Rectangle((int)Position.X, (int)Position.Y, Size, Size), Color.Red);
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || _invincible > 0) return;
            Hp -= amount;
            _invincible = 1f;
            if (Hp <= 0) { 
                Hp = 0; 
                IsDead = true; 
            }
        }
        public void Respawn()
        {
            Position = _spawn;
            Velocity = Vector2.Zero;   
            IsOnGround = false;
        }

    }
}
