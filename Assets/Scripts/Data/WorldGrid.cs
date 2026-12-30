using System;
using Personal.Simulation.Enums;

namespace Personal.Simulation.Data
{
    /// <summary>
    /// The terrain of every cell in the level, independent of how it is rendered.
    /// </summary>
    public class WorldGrid
    {
        public int Width { get; }
        public int Height { get; }

        private readonly TerrainType[] _cells;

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
