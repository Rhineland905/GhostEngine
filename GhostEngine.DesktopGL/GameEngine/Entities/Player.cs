using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine.Entities
{
    internal class Player
    {
        public static Vector2 Position;
        public static Vector2 Velocity;

        private const int speed = 5;

        private const int jumpUp = 10;


        public static bool IsOnGround = false;
        public const int Size = 24;


        private static Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
        public Player(Vector2 start) { 
            Position = start;
        }

        public static void Update(Level level)
        {
            int s = LevelRenderer.CellSize;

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
            if (TileCollider.Hits(level,Bounds))
            {
                Position.Y -= 1;
                Velocity.Y = 0;
                IsOnGround = true;
            }
            else {
                IsOnGround = false;
            }
           


            if (!IsOnGround)
            {
                Velocity.Y += 0.5f;
                Velocity.Y = Math.Min(Velocity.Y, 10);
            }

            
            
            Position += Velocity;
            Velocity.X = 0;

        }

        public void Draw(SpriteBatch sb, Texture2D pixel)
        {
            sb.Draw(pixel, new Rectangle((int)Position.X, (int)Position.Y, Size, Size), Color.Red);
        }

        public static Player GetPlayerData(Level level)
        {
            foreach (var i in level.Objects)
            {
                if (i.Definition.Id == 1)
                {
                    return new Player(new Vector2(i.Cell.X * LevelRenderer.CellSize, i.Cell.Y * LevelRenderer.CellSize));
                }
            }
            return new Player(Vector2.Zero);
        }

    }
}
