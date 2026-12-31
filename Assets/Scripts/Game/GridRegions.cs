using System;
using System.Collections.Generic;
using Personal.Simulation.Data;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Divides a <see cref="WorldGrid"/> into areas that are connected on foot, to tell quickly whether there is a way
    /// between two cells. The areas are found again the first time they are needed after the grid has changed.
    /// </summary>
    public class GridRegions
    {
        private const int NoRegion = 0;

        // Diagonal steps never connect areas on their own, because both cells beside them must be free too.
        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
        };

        private readonly WorldGrid _grid;
        private readonly int[] _regions;
        private readonly Stack<Vector2Int> _open = new Stack<Vector2Int>();
        private int _gridVersion = -1;

        public GridRegions(WorldGrid grid)
        {
            Assert.IsNotNull(grid, $"{nameof(GridRegions)} requires a grid.");

            _grid = grid;
            _regions = new int[grid.Width * grid.Height];
        }

        /// <summary>
        /// True if a character can walk from one cell to the other. The start may be blocked, as in
        /// <see cref="GridPathfinder.TryFindPath"/>.
        /// </summary>
        public bool CanReach(Vector2Int from, Vector2Int to)
        {
            if (from == to)
            {
                return true;
            }

            if (_gridVersion != _grid.Version)
            {
                FindRegions();
                _gridVersion = _grid.Version;
            }

            int target = GetRegion(to);
            if (target == NoRegion)
            {
                return false;
            }

            int start = GetRegion(from);
            if (start != NoRegion)
            {
                return start == target;
            }

            // The start is blocked, so the character can step out into any of the areas around it.
            foreach (Vector2Int direction in Directions)
            {
                if (GetRegion(from + direction) == target)
                {
                    return true;
                }
            }
            return false;
        }

        private void FindRegions()
        {
            Array.Clear(_regions, 0, _regions.Length);

            int region = NoRegion;
            for (int y = 0; y < _grid.Height; y++)
            {
                for (int x = 0; x < _grid.Width; x++)
                {
                    if (_regions[y * _grid.Width + x] == NoRegion && _grid.IsWalkable(x, y))
                    {
                        region++;
                        Fill(new Vector2Int(x, y), region);
                    }
                }
            }
        }

        private void Fill(Vector2Int start, int region)
        {
            _regions[start.y * _grid.Width + start.x] = region;
            _open.Push(start);

            while (_open.Count > 0)
            {
                Vector2Int cell = _open.Pop();
                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = cell + direction;
                    if (_grid.IsWalkable(next.x, next.y) && _regions[next.y * _grid.Width + next.x] == NoRegion)
                    {
                        _regions[next.y * _grid.Width + next.x] = region;
                        _open.Push(next);
                    }
                }
            }
        }

        private int GetRegion(Vector2Int cell)
        {
            return _grid.IsInBounds(cell.x, cell.y) ? _regions[cell.y * _grid.Width + cell.x] : NoRegion;
        }
    }
}
