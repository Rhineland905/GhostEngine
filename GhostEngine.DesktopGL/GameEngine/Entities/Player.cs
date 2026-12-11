using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using GhostEngine.DesktopGL.GameEngine.Settings;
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
        private int speed = 5;
        private int jumpUp = 15;
        private float gravity = 0.5f;
        private float maxFall = 10;
        public int Size = 32;

        // state
        public Vector2 Position;
        public Vector2 Velocity;
        private Vector2 _spawn;
        private bool IsOnGround;

        // health
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public bool IsDead { get; set; }
        private float _invincible;

        //Animation 
        private bool _facingLeft;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
        public Player(Vector2 start, PlayerSetting settings)
        {
            _spawn = start;
            MaxHp = settings.MaxHp;
            Hp = MaxHp;
            speed = settings.Speed;
            jumpUp = settings.JumpUp;
            gravity = settings.Gravity;
            maxFall = settings.MaxFall;
            Respawn();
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
                _facingLeft = false;
            }
            if (InputState.IsDown(Keys.A)) { 
                Velocity.X = -speed;
                _facingLeft = true;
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

            var feet = new Rectangle(Bounds.X, Bounds.Y + 1, Size, Size);
            IsOnGround = Velocity.Y >= 0 && TileCollider.Hits(level, feet);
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

        public void Draw(SpriteBatch sb, Texture2D pixel, Assets assets, float time)
        {
            Sprite frame;
            if (!IsOnGround)
            {
                frame = assets.Player[1];
            }else if (Velocity.X != 0) { 
                frame = assets.Player[(int)(time * 8) % assets.Player.Length];
            }else{
                frame = assets.Player[0];
            }
            var flip = _facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            frame.Draw(sb, Bounds, Color.White, flip);   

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
