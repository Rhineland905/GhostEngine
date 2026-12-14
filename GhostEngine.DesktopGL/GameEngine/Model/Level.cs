using System.Collections.Generic;
using GhostEngine.DesktopGL.GameEngine.Model.Objects;
using Microsoft.Xna.Framework;

namespace GhostEngine.DesktopGL.GameEngine.Model
{
    internal class Level
    {
        public bool IsDirty { get; set; }
        public int Width { get; }
        public int Height { get; }

        private readonly TileDefinition[,] _tiles;

        // Placed objects; change them through PlaceObject / RemoveObjectAt
        private readonly List<GameObject> _objects = new List<GameObject>();
        public IReadOnlyList<GameObject> Objects => _objects;

        public Level(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new TileDefinition[width, height];
        }

        public bool IsInside(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public TileDefinition GetTile(int x, int y)
        {
            return IsInside(x, y) ? _tiles[x, y] : null;
        }

        public void SetTile(int x, int y, TileDefinition tile)
        {
            
            if (IsInside(x, y))
            {
                IsDirty = true;
                _tiles[x, y] = tile;
            }
        }

        // Object standing in the cell, or null
        public GameObject GetObjectAt(int x, int y)
        {
            foreach (var gameObject in _objects)
            {
                if (gameObject.Cell.X == x && gameObject.Cell.Y == y)
                {
                    return gameObject;
                }
            }

            return null;
        }

        // One object per cell: replaces whatever stands there.
        // A unique type (player spawn) is moved instead of duplicated.
        // Returns the object in the cell, or null if nothing was placed.
        public GameObject PlaceObject(int x, int y, GameObjectDefinition definition)
        {
           
            IsDirty = true;
            if (!IsInside(x, y) || definition == null)
            {
                return null;
            }

            // Same type is already here: keep it, so its Properties are not lost
            var existing = GetObjectAt(x, y);
            if (existing != null && existing.Definition == definition)
            {
                return existing;
            }

            RemoveObjectAt(x, y);

            if (definition.IsUnique)
            {
                _objects.RemoveAll(o => o.Definition == definition);
            }

            var gameObject = new GameObject(definition, new Point(x, y));
            _objects.Add(gameObject);
            return gameObject;
        }

        // true if an object was removed
        public bool RemoveObjectAt(int x, int y)
        {
            IsDirty = true;
            var gameObject = GetObjectAt(x, y);
            return gameObject != null && _objects.Remove(gameObject);
        }
    }
}
