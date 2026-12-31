using System;
using System.Collections.Generic;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Finds the quickest path over a <see cref="WorldGrid"/> in eight directions. Mountains, walls and the map edge
    /// block, water is slower. Costs are measured in grass cells: one straight step on grass costs 1.
    /// Buffers are reused between searches, so an instance must not be used from several threads.
    /// </summary>
    public class GridPathfinder
    {
        private const int NoCell = -1;
        private const float DiagonalLength = 1.41421356f;

        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1),
        };

        private readonly WorldGrid _grid;
        private readonly GridRegions _regions;
        private readonly float _waterCost;
        private readonly float[] _costs;
        private readonly int[] _previous;
        private readonly MinHeap _open = new MinHeap();

        public GridPathfinder(WorldGrid grid, float waterSpeedMultiplier)
        {
            Assert.IsNotNull(grid, $"{nameof(GridPathfinder)} requires a grid.");
            if (waterSpeedMultiplier <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(waterSpeedMultiplier), waterSpeedMultiplier, "Water speed multiplier must be greater than zero.");
            }

            _grid = grid;
            _regions = new GridRegions(grid);
            _waterCost = 1f / waterSpeedMultiplier;
            _costs = new float[grid.Width * grid.Height];
            _previous = new int[grid.Width * grid.Height];
        }

        /// <summary>
        /// Finds the path to the goal cell that is quickest to reach from <paramref name="start"/>. The start may be
        /// blocked, so a character can walk out of a cell where a wall was just built.
        /// </summary>
        /// <param name="isGoal">Called for cells in order of cost, until it returns true.</param>
        /// <param name="maxCost">Goals that cost more than this to reach are ignored.</param>
        /// <param name="path">Cleared, then filled with the cells to walk through. Leaves out the start and ends with
        /// the goal, so it is empty if the start is itself a goal.</param>
        public bool TryFindPath(Vector2Int start, Predicate<Vector2Int> isGoal, float maxCost, List<Vector2Int> path)
        {
            Assert.IsNotNull(isGoal, "A goal condition is required.");
            Assert.IsNotNull(path, "A list to fill with the path is required.");

            path.Clear();

            int goal = Search(start, isGoal, maxCost);
            if (goal == NoCell)
            {
                return false;
            }

            for (int index = goal; _previous[index] != NoCell; index = _previous[index])
            {
                path.Add(ToCell(index));
            }
            path.Reverse();
            return true;
        }

        /// <summary>
        /// True if there is a path between the cells. Much quicker than searching for one, above all when there is
        /// none, since that search covers everything within reach.
        /// </summary>
        public bool CanReach(Vector2Int from, Vector2Int to)
        {
            return _regions.CanReach(from, to);
        }

        /// <summary>
        /// All cells that can be walked to from <paramref name="start"/>, including the start, quickest first.
        /// </summary>
        public List<Vector2Int> GetReachableCells(Vector2Int start)
        {
            var cells = new List<Vector2Int>();
            Search(start, cell =>
            {
                cells.Add(cell);
                return false;
            }, float.PositiveInfinity);
            return cells;
        }

        /// <summary>
        /// True if a character can go straight from one cell to a neighbouring one.
        /// </summary>
        public bool CanStep(Vector2Int from, Vector2Int to)
        {
            // A diagonal step also passes the two cells beside it, so both must be free to avoid cutting corners.
            bool isDiagonal = from.x != to.x && from.y != to.y;
            return IsWalkable(to)
                && (!isDiagonal || (IsWalkable(new Vector2Int(to.x, from.y)) && IsWalkable(new Vector2Int(from.x, to.y))));
        }

        /// <summary>
        /// Dijkstra's algorithm. Returns the index of the cheapest goal, or <see cref="NoCell"/>.
        /// </summary>
        private int Search(Vector2Int start, Predicate<Vector2Int> isGoal, float maxCost)
        {
            if (!_grid.IsInBounds(start.x, start.y))
            {
                return NoCell;
            }

            Array.Fill(_costs, float.PositiveInfinity);
            _open.Clear();

            int startIndex = ToIndex(start);
            _costs[startIndex] = 0f;
            _previous[startIndex] = NoCell;
            _open.Push(startIndex, 0f);

            while (_open.Count > 0)
            {
                _open.Pop(out int index, out float cost);
                if (cost > _costs[index])
                {
                    // A cheaper way to this cell was found after this entry was added.
                    continue;
                }

                Vector2Int cell = ToCell(index);
                if (isGoal(cell))
                {
                    return index;
                }

                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = cell + direction;
                    if (!CanStep(cell, next))
                    {
                        continue;
                    }

                    float nextCost = cost + GetStepCost(cell, next);
                    int nextIndex = ToIndex(next);
                    if (nextCost <= maxCost && nextCost < _costs[nextIndex])
                    {
                        _costs[nextIndex] = nextCost;
                        _previous[nextIndex] = index;
                        _open.Push(nextIndex, nextCost);
                    }
                }
            }

            return NoCell;
        }

        private float GetStepCost(Vector2Int from, Vector2Int to)
        {
            // Half of the step is in each cell.
            float terrainCost = (GetTerrainCost(from) + GetTerrainCost(to)) * 0.5f;
            bool isDiagonal = from.x != to.x && from.y != to.y;
            return isDiagonal ? terrainCost * DiagonalLength : terrainCost;
        }

        private float GetTerrainCost(Vector2Int cell)
        {
            return _grid.Get(cell.x, cell.y) == TerrainType.Water ? _waterCost : 1f;
        }

        private bool IsWalkable(Vector2Int cell)
        {
            return _grid.IsWalkable(cell.x, cell.y);
        }

        private int ToIndex(Vector2Int cell)
        {
            return cell.y * _grid.Width + cell.x;
        }

        private Vector2Int ToCell(int index)
        {
            return new Vector2Int(index % _grid.Width, index / _grid.Width);
        }

        /// <summary>
        /// Binary heap of cell indices, cheapest first.
        /// </summary>
        private class MinHeap
        {
            public int Count => _entries.Count;

            private readonly List<(int Index, float Cost)> _entries = new List<(int Index, float Cost)>();

            public void Clear()
            {
                _entries.Clear();
            }

            public void Push(int index, float cost)
            {
                _entries.Add((index, cost));

                int child = _entries.Count - 1;
                while (child > 0)
                {
                    int parent = (child - 1) / 2;
                    if (_entries[parent].Cost <= _entries[child].Cost)
                    {
                        break;
                    }
                    Swap(parent, child);
                    child = parent;
                }
            }

            public void Pop(out int index, out float cost)
            {
                (index, cost) = _entries[0];

                int last = _entries.Count - 1;
                _entries[0] = _entries[last];
                _entries.RemoveAt(last);

                int parent = 0;
                while (true)
                {
                    int smallest = parent;
                    int left = parent * 2 + 1;
                    int right = left + 1;
                    if (left < last && _entries[left].Cost < _entries[smallest].Cost)
                    {
                        smallest = left;
                    }
                    if (right < last && _entries[right].Cost < _entries[smallest].Cost)
                    {
                        smallest = right;
                    }
                    if (smallest == parent)
                    {
                        break;
                    }
                    Swap(parent, smallest);
                    parent = smallest;
                }
            }

            private void Swap(int a, int b)
            {
                (_entries[a], _entries[b]) = (_entries[b], _entries[a]);
            }
        }
    }
}
