using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Entities;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.SaveLoadData;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GhostEngine.DesktopGL.GameEngine
{
    internal class GameRunner : Game
    {
        private GraphicsDeviceManager _graphics;
        private Level _level;
        private string _levelPath;

        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;

        private Player _player;

        private int windowW, windowH, monitorH, monitorW;
        private bool isFullscreen = false;

        private const int MinWindowWidth = 800;
        private const int MinWindowHeight = 500;
        private readonly RasterizerState _scissorState = new RasterizerState { ScissorTestEnable = true };


        public GameRunner(string levelPath)
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _levelPath = levelPath;

            monitorW = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            monitorH = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            windowW = Math.Max((int)(monitorW * 0.8), MinWindowWidth);
            windowH = Math.Max((int)(monitorH * 0.8), MinWindowHeight);

            _graphics.PreferredBackBufferWidth = windowW;
            _graphics.PreferredBackBufferHeight = windowH;
            _graphics.ApplyChanges();


            Window.AllowUserResizing = true;
            Window.ClientSizeChanged += Window_ClientSizeChanged;

            Window.AllowAltF4 = true;
        }
        private void Window_ClientSizeChanged(object sender, System.EventArgs e)
        {
            if (!isFullscreen)
            {
                if (Window.ClientBounds.Width == 0 || Window.ClientBounds.Height == 0)
                {
                    return;
                }

                windowW = Math.Max(Window.ClientBounds.Width, MinWindowWidth);
                windowH = Math.Max(Window.ClientBounds.Height, MinWindowHeight);

                _graphics.PreferredBackBufferWidth = windowW;
                _graphics.PreferredBackBufferHeight = windowH;
                _graphics.ApplyChanges();

            }
        }


        protected override void Initialize()
        {
            base.Initialize();
            _level = LoadLevel.Load(_levelPath);
            _player = Player.GetPlayerData(_level);
        }
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            //Keyboard
            Player.Update(_level);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            LevelRenderer.Draw(_spriteBatch, _pixel, _level);
            _player.Draw(_spriteBatch, _pixel);
            LevelRenderer.DrawObjects(_spriteBatch, _pixel, _level);
            _spriteBatch.End();

            base.Draw(gameTime);


        }
    }
}
