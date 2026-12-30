
using FontStashSharp;
using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using GhostEngine.DesktopGL.GameEngine.Settings;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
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
        public bool IsWon { get; set; }

        private float _invincible;

        //Animation 
        private bool _facingLeft;
        private float _knockTime;
        private int _knockDir;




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
            IsWon = false;
            IsDead = false;
            Respawn();
        }

        public void Update(Level level,int levelHeight, List<CrumblingPlatform> platforms,Sounds sound)
        {
            bool wasOnGround = IsOnGround;
            if (_invincible > 0) _invincible -= 1f / 60;

            Velocity.X = 0;
            if (_knockTime > 0)
            {
                _knockTime -= 1f / 60;
                Velocity.X = _knockDir * 6;
            }
            else { 
                if (InputState.JustPressed(Keys.W) && IsOnGround)
                {
                    sound.Jump.Play();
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
            int oldBottom = Bounds.Bottom;
            Position.Y += Velocity.Y;
            var feet = new Rectangle(Bounds.X, Bounds.Y + 1, Size, Size);
            IsOnGround = Velocity.Y >= 0 && TileCollider.Hits(level, feet);
            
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

            int platformTop = TileCollider.ToCell(Bounds.Bottom) * LevelRenderer.CellSize;
            var underFeet = new Rectangle(Bounds.X, Bounds.Bottom, Size, 1);
            if (Velocity.Y >= 0 && oldBottom <= platformTop && TileCollider.Touches(level, underFeet, 2))
            {
                Position.Y = platformTop - Size;
                Velocity.Y = 0;
                IsOnGround = true;
            }


            //damage
            if(Position.Y == levelHeight-Size)
            {
                Respawn();
                TakeDamage(1,sound);
            }

            if (TileCollider.Touches(level, Bounds, 3)) {
                TakeDamage(1, sound);
                if (_facingLeft) { 
                    Knockback(1); 
                } else { 
                    Knockback(-1); 
                }
            }
            
            foreach(var p in platforms)
            {
                if (p.IsGone) continue;
                var under = new Rectangle(Bounds.X, Bounds.Bottom, Size, 1);
                bool touching = Bounds.Intersects(p.Bounds) || under.Intersects(p.Bounds);

                if (Velocity.Y >= 0 && oldBottom <= p.Bounds.Top && touching) {
                    Position.Y = p.Bounds.Top - Size;
                    Velocity.Y = 0;
                    IsOnGround = true;
                }
            }
            if (!wasOnGround && IsOnGround) sound.Land.Play();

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
            var flip = _facingLeft ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            frame.Draw(sb, Bounds, Color.White, flip);   

        }

        public void TakeDamage(int amount, Sounds sound)
        {
            if (IsDead || _invincible > 0) return;
            sound.Hurt.Play();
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

        public void Knockback(int dir)
        {
            Velocity.Y = -8;
            _knockDir = dir;
            _knockTime = 0.2f;
        }
    }
}
