using System;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Data
{
    /// <summary>
    /// The terrain of every cell in the level and which cells are blocked by something built there, independent of
    /// how it is rendered.
    /// </summary>
    public class WorldGrid
    {
        public int Width { get; }
        public int Height { get; }

        /// <summary>
        /// Increases with every change, so that anything calculated from the grid can tell when it is out of date.
        /// </summary>
        public int Version { get; private set; }

        private readonly TerrainType[] _cells;
        private readonly bool[] _isBlocked;

        public WorldGrid(int width, int height)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "Width must be greater than zero.");
            }
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "Height must be greater than zero.");
            }

            Width = width;
            Height = height;
            _cells = new TerrainType[width * height];
            _isBlocked = new bool[width * height];
        }

        public bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public TerrainType Get(int x, int y)
        {
            return _cells[ToIndex(x, y)];
        }

        public void Set(int x, int y, TerrainType terrain)
        {
            _cells[ToIndex(x, y)] = terrain;
            Version++;
        }

        /// <summary>
        /// Sets whether something built in the cell, such as a wall, stops characters from entering it.
        /// </summary>
        public void SetBlocked(int x, int y, bool isBlocked)
        {
            _isBlocked[ToIndex(x, y)] = isBlocked;
            Version++;
        }

        /// <summary>
        /// True if characters can enter the cell: it is inside the map, not a mountain and not blocked. Water is
        /// walkable.
        /// </summary>
        public bool IsWalkable(int x, int y)
        {
            if (!IsInBounds(x, y))
            {
                return false;
            }

            int index = ToIndex(x, y);
            return _cells[index] != TerrainType.Mountain && !_isBlocked[index];
        }

        /// <summary>
        /// Finds the cell of the given terrain closest to <paramref name="origin"/>. On ties, the first cell in
        /// row order wins, so the result is deterministic.
        /// </summary>
        public bool TryFindNearest(TerrainType terrain, Vector2Int origin, out Vector2Int cell)
        {
            cell = default;
            int bestDistance = int.MaxValue;

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_cells[y * Width + x] != terrain)
                    {
                        continue;
                    }

                    int dx = x - origin.x;
                    int dy = y - origin.y;
                    int distance = dx * dx + dy * dy;
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        cell = new Vector2Int(x, y);
                    }
                }
            }

            return bestDistance != int.MaxValue;
        }

        private int ToIndex(int x, int y)
        {
            if (!IsInBounds(x, y))
            {
                throw new ArgumentOutOfRangeException($"Cell ({x}, {y}) is outside the {Width}x{Height} grid.");
            }
            return y * Width + x;
        }
    }
}
