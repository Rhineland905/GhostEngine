
using GhostEngine.DesktopGL.GameEngine.Canvas;
using GhostEngine.DesktopGL.GameEngine.Entities;
using GhostEngine.DesktopGL.GameEngine.Input;
using GhostEngine.DesktopGL.GameEngine.Model;
using GhostEngine.DesktopGL.GameEngine.Model.Objects;
using GhostEngine.DesktopGL.GameEngine.SaveLoadData;
using GhostEngine.DesktopGL.GameEngine.Settings;
using GhostEngine.DesktopGL.GameEngine.Triggers;
using GhostEngine.DesktopGL.GameEngine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using static System.Net.Mime.MediaTypeNames;



namespace GhostEngine.DesktopGL.GameEngine
{
    internal class GameRunner : Game
    {
        //Basic
        private bool _endSoundPlayed=true;

        private GraphicsDeviceManager _graphics;
        private Level _level;
        private string _levelPath;
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;

        //Window 
        private int windowW, windowH, monitorH, monitorW;
        private bool isFullscreen = false;
        private const int MinWindowWidth = 800;
        private const int MinWindowHeight = 500;
        private readonly RasterizerState _scissorState = new RasterizerState { ScissorTestEnable = true };

        //Entities
        private Player _player;
        private List<Coin> _coins = new List<Coin>();
        private List<Bat> _bats = new List<Bat>();
        private List<Slime> _slime = new List<Slime>();
        private List<CrumblingPlatform> _crumblingPlatforms = new List<CrumblingPlatform>();

        //Others
        private int _score;
        private Hud _hud = new Hud();
        private Assets _assets = new Assets();
        private Sounds _sounds = new Sounds();
        private Exit _exit;

        private DeathScreen _deathScreen = new DeathScreen();
        private WinScreen _winScreen = new WinScreen();

        //SetingsClass
        private DeathScreenSettings _deathSettings = new DeathScreenSettings();
        private PlayerSetting _playerSettings = new PlayerSetting();
        private WinScreenSettings _winScreenSettings = new WinScreenSettings();
        private BasicSettings _basicSettings = new BasicSettings();

        //Camera
        private Camera _camera = new Camera();
        public static string projectFolder { get; set; }
        public GameRunner(string levelPath)
        {
            _graphics = new GraphicsDeviceManager(this);
            _levelPath = levelPath;
            projectFolder = Path.GetDirectoryName(Path.GetDirectoryName(_levelPath));
            Content.RootDirectory = projectFolder + "\\Content";
            IsMouseVisible = true;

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
            _player = new Player(Vector2.Zero, _playerSettings);
            Restart();
            _deathSettings = GameSettings.Load(projectFolder).DeathScreen;
            _winScreenSettings = GameSettings.Load(projectFolder).WinScreen;
            _basicSettings = GameSettings.Load(projectFolder).BasicSettings;
            Window.Title = _basicSettings.Title;
            SetIcon(_basicSettings.IconBmp);

        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SDL_RWFromFile([MarshalAs(UnmanagedType.LPUTF8Str)] string file, string mode);
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SDL_LoadBMP_RW(IntPtr src, int freesrc);
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SDL_SetWindowIcon(IntPtr window, IntPtr icon);
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SDL_FreeSurface(IntPtr surface);

        private void SetIcon(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            string path = Path.Combine(projectFolder, "Content", fileName);
            if (!File.Exists(path)) return;

            IntPtr icon = SDL_LoadBMP_RW(SDL_RWFromFile(path, "rb"), 1);
            if (icon == IntPtr.Zero) return;
            SDL_SetWindowIcon(Window.Handle, icon);
            SDL_FreeSurface(icon);
        }
        protected override void LoadContent()
        {
            _assets.Load(GraphicsDevice);
            _sounds.Load();
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _hud.Load(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            InputState.Update();
            if (_player.IsDead)
            {
                if (_endSoundPlayed)
                {
                    _endSoundPlayed = false;
                    _sounds.Death.Play();
                }
                if (InputState.JustPressed(Keys.Enter))
                {
                    _player.IsDead = !_player.IsDead;
                    _endSoundPlayed = true;
                    if (!_deathSettings.RestarFirstLevel || String.IsNullOrEmpty(_basicSettings.FirstLevelPath))
                    {
                        _player.Respawn();
                        _player.Hp = _player.MaxHp;
                        Restart();
                    }else
                    {
                        _score = 0;
                        _coins.Clear();
                        GoToNextLevel(_basicSettings.FirstLevelPath);
                        
                    }
                    
                }
                return;
            }
            else if (_player.IsWon) {
                if (_endSoundPlayed)
                {
                    _endSoundPlayed = false;
                    _sounds.Win.Play();
                }
                if (InputState.JustPressed(Keys.Enter))
                {
                    _endSoundPlayed = true;
                    if (!_winScreenSettings.RestarFirstLevel || String.IsNullOrEmpty(_basicSettings.FirstLevelPath))
                    {
                        this.Exit();
                    }
                    else {
                        _score = 0;
                        _coins.Clear();
                        GoToNextLevel(_basicSettings.FirstLevelPath);
                    }


                }
                return;
            }

            //Keyboard
            _player.Update(_level, _level.Height * LevelRenderer.CellSize, _crumblingPlatforms,_sounds);
            _camera.Follow(_player.Bounds, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height, _level.Width * LevelRenderer.CellSize, _level.Height * LevelRenderer.CellSize);

            //Coins
            int got = _coins.RemoveAll(c => c.Bounds.Intersects(_player.Bounds));
            if (got > 0) _sounds.Coin?.Play();
            _score += got;

            //Exit
            if (_exit != null && _exit.Bounds.Intersects(_player.Bounds) && !_exit.LastLevel) {
                _sounds.Exit.Play();
                GoToNextLevel(_exit.NextLevel);
            }else if (_exit.Bounds.Intersects(_player.Bounds) && _exit.LastLevel)
            {
                _sounds.Exit.Play();
                _player.IsWon = true;
            }

            //Crumbling Platforms
            foreach (var p in _crumblingPlatforms)
            {
                if (p.Update(_player.Bounds)) _sounds.Crumble?.Play();
            }

            //Bats
            foreach (var b in _bats)
            {
                b.Update(_level);
                if (b.Bounds.Intersects(_player.Bounds)) _player.TakeDamage(b.Damage, _sounds);
            }

            //Slime
            foreach (var s in _slime)
            {
                s.Update(_level);
                if (s.Bounds.Intersects(_player.Bounds))
                {
                    _player.TakeDamage(s.Damage, _sounds);
                    int dir = 1;
                    if (s.Bounds.Center.X > _player.Bounds.Center.X)
                    {
                        dir = -1;
                    }
                    _player.Knockback(dir);
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            float t = (float)gameTime.TotalGameTime.TotalSeconds;
            GraphicsDevice.Clear(new Color(_basicSettings.Red, _basicSettings.Green, _basicSettings.Blue));

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.Transform, blendState: BlendState.NonPremultiplied);
            _exit?.Draw(_spriteBatch, _assets.Exit);
            LevelRenderer.Draw(_spriteBatch, _assets, _pixel, _level);
            _player.Draw(_spriteBatch, _pixel,_assets,t);

            //Draw Coins
            foreach (var item in _coins)
            {
                item.Draw(_spriteBatch, _assets.Coin, t);
            }

            //Draw Crumbling Platforms
            foreach (var item in _crumblingPlatforms)
            {
                item.Draw(_spriteBatch, _assets.CrumblingPlatform);
            }

            //Draw Bats
            foreach (var item in _bats)
            {
                item.Draw(_spriteBatch, _assets.Bat,t);
            }

            //Draw Slime
            foreach(var item in _slime)
            {
                item.Draw(_spriteBatch, _assets.Slime,t);
            }

            _spriteBatch.End();

            _spriteBatch.Begin();
            _hud.Draw(_spriteBatch, _pixel, _score);
            _hud.DrawHeart(_spriteBatch,_player.Hp, _player.MaxHp, GraphicsDevice.Viewport.Width,_assets.Heart);

            if (_player.IsDead)
            {
              
                _deathScreen.Draw(_spriteBatch, _pixel, _hud._font, _deathSettings, _score,
                                  GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            }else if (_player.IsWon) {

                _winScreen.Draw(_spriteBatch, _pixel, _hud._font, _winScreenSettings, _score,
                                  GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            }


            _spriteBatch.End();

            base.Draw(gameTime);
        }
        
        private void Restart()
        {
            _crumblingPlatforms.Clear();
            _bats.Clear();
            _slime.Clear();
            bool n = false;
            _exit = null;
            int s = LevelRenderer.CellSize;
            foreach (var item in _level.Objects)
            {
                var pos = new Vector2(item.Cell.X * s, item.Cell.Y * s);
                if (item.Definition.Id == 1)
                {
                    //int
                    _playerSettings.MaxHp = GetPrInt(item, "MaxHP", 3);
                    _playerSettings.Speed = GetPrInt(item, "speed", 5);
                    _playerSettings.JumpUp = GetPrInt(item, "jumpUp", 15);

                    //float
                    _playerSettings.Gravity = GetPrFloat(item, "gravity", 0.5f);
                    _playerSettings.MaxFall = GetPrFloat(item, "maxFall", 10);

                    _player = new Player(pos, _playerSettings);
                }
                else if (item.Definition.Id == 4 && _coins.Count == 0 || item.Definition.Id == 4 && n)
                {
                    _coins.Add(new Coin(pos));
                    n = true;
                }
                else if (item.Definition.Id == 5)
                {
                    item.Properties.TryGetValue("NextLevel", out string next);
                    item.Properties.TryGetValue("lastLevel", out string lastLevel);
                    _exit = new Exit(pos, next, Convert.ToBoolean(lastLevel));
                }
                else if (item.Definition.Id == 6)
                {

                    float time = GetPrFloat(item, "Time", 30);
                    float ResetTime = GetPrFloat(item, "ResetTime", 30);

                    _crumblingPlatforms.Add(new CrumblingPlatform(time, pos, ResetTime));
                }
                else if (item.Definition.Id == 3)
                {
                    int Damage = GetPrInt(item, "Damage", 1);
                    int Speed = GetPrInt(item, "Speed", 2);
                    float X2 = GetPrFloat(item, "X2", pos.X);
                    float Y2 = GetPrFloat(item, "Y2", pos.Y);

                    _bats.Add(new Bat(pos, Damage, X2, Y2, Speed));
                }
                else if (item.Definition.Id == 2) {
                    int Damage = GetPrInt(item, "Damage", 1);
                    int Speed = GetPrInt(item, "Speed", 2);
                    float X2 = GetPrFloat(item, "X2", pos.X);
                    float Y2 = GetPrFloat(item, "Y2", pos.Y);

                    _slime.Add(new Slime(pos, Damage, X2, Y2, Speed));

                }

            }
        }

        private int GetPrInt(GameObject item,string key, int defaultValue)
        {
            if (item.Properties.TryGetValue(key, out var v) && int.TryParse(v, out int n))
            {
                return n;
            }
            return defaultValue;
        }
        private float GetPrFloat(GameObject item, string key, float defaultValue)
        {
            if (item.Properties.TryGetValue(key, out var v) && float.TryParse(v, out float n))
            {
                return n;
            }
            return defaultValue;
        }

        private void GoToNextLevel(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            string path = Path.Combine(Path.GetDirectoryName(_levelPath), fileName);
            Level next = LoadLevel.Load(path);
            if (next == null) return;

            _level = next;
            _levelPath = path;
            Restart();
        }
    }
}
