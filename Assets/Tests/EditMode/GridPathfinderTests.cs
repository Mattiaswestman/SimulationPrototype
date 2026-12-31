using System;
using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class GridPathfinderTests
    {
        private const float WaterMultiplier = 0.5f;
        private const float NoLimit = float.PositiveInfinity;

        [Test]
        public void TryFindPath_OpenGrass_WalksStraightAndLeavesOutStart()
        {
            var path = FindPath(CreateGrid("....."), new Vector2Int(0, 0), new Vector2Int(3, 0));

            CollectionAssert.AreEqual(new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0) }, path);
        }

        [Test]
        public void TryFindPath_StartIsGoal_ReturnsEmptyPath()
        {
            var path = FindPath(CreateGrid("..."), new Vector2Int(1, 0), new Vector2Int(1, 0));

            Assert.IsEmpty(path);
        }

        [Test]
        public void TryFindPath_MountainInTheWay_WalksAroundWithoutCuttingCorners()
        {
            var grid = CreateGrid(
                "...",
                ".M.",
                ".M.");

            var path = FindPath(grid, new Vector2Int(0, 1), new Vector2Int(2, 1));

            CollectionAssert.AreEqual(
                new[] { new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 2), new Vector2Int(2, 1) },
                path);
        }

        [Test]
        public void TryFindPath_OnlyDiagonalGapBetweenMountains_ReturnsFalse()
        {
            var grid = CreateGrid(
                "M.",
                ".M");

            Assert.IsFalse(TryFindPath(grid, new Vector2Int(0, 0), new Vector2Int(1, 1), NoLimit, out _));
        }

        [Test]
        public void TryFindPath_ShortDetourAroundWater_StaysOnGrass()
        {
            var grid = CreateGrid(
                ".....",
                ".WWW.");

            var path = FindPath(grid, new Vector2Int(0, 0), new Vector2Int(4, 0));

            foreach (var cell in path)
            {
                Assert.AreEqual(TerrainType.Grass, grid.Get(cell.x, cell.y), $"Path enters water at {cell}.");
            }
        }

        [Test]
        public void TryFindPath_LongDetourAroundWater_GoesThroughWater()
        {
            var grid = CreateGrid(
                "...",
                ".W.",
                ".W.",
                ".W.",
                ".W.");

            var path = FindPath(grid, new Vector2Int(0, 0), new Vector2Int(2, 0));

            CollectionAssert.AreEqual(new[] { new Vector2Int(1, 0), new Vector2Int(2, 0) }, path);
        }

        [Test]
        public void TryFindPath_GoalBehindMountains_ReturnsFalseAndClearsPath()
        {
            var pathfinder = new GridPathfinder(CreateGrid(".M."), WaterMultiplier);
            var path = new List<Vector2Int> { new Vector2Int(9, 9) };

            bool isFound = pathfinder.TryFindPath(new Vector2Int(0, 0), cell => cell == new Vector2Int(2, 0), NoLimit, path);

            Assert.IsFalse(isFound);
            Assert.IsEmpty(path);
        }

        [Test]
        public void TryFindPath_WallInTheWay_WalksAround()
        {
            var grid = CreateGrid(
                "...",
                "...");
            grid.SetBlocked(1, 0, true);

            var path = FindPath(grid, new Vector2Int(0, 0), new Vector2Int(2, 0));

            CollectionAssert.AreEqual(
                new[] { new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(2, 0) },
                path);
        }

        [Test]
        public void TryFindPath_StartIsBlocked_WalksOut()
        {
            var grid = CreateGrid("...");
            grid.SetBlocked(0, 0, true);

            var path = FindPath(grid, new Vector2Int(0, 0), new Vector2Int(2, 0));

            CollectionAssert.AreEqual(new[] { new Vector2Int(1, 0), new Vector2Int(2, 0) }, path);
        }

        [Test]
        public void TryFindPath_StartOutsideMap_ReturnsFalse()
        {
            Assert.IsFalse(TryFindPath(CreateGrid("..."), new Vector2Int(-1, 0), new Vector2Int(2, 0), NoLimit, out _));
        }

        [Test]
        public void TryFindPath_SeveralGoals_PicksQuickestToReachNotClosest()
        {
            // The left goal is two cells away but behind a wall. The right goal is three cells away in the open.
            var grid = CreateGrid(
                ".......",
                ".M.....",
                ".M.....",
                ".M.....");
            var left = new Vector2Int(0, 0);
            var right = new Vector2Int(5, 0);
            var pathfinder = new GridPathfinder(grid, WaterMultiplier);
            var path = new List<Vector2Int>();

            Assert.IsTrue(pathfinder.TryFindPath(new Vector2Int(2, 0), cell => cell == left || cell == right, NoLimit, path));

            Assert.AreEqual(right, path[path.Count - 1]);
        }

        [Test]
        public void TryFindPath_GoalBeyondMaxCost_ReturnsFalse()
        {
            var grid = CreateGrid(".....");

            Assert.IsTrue(TryFindPath(grid, new Vector2Int(0, 0), new Vector2Int(3, 0), 3f, out _));
            Assert.IsFalse(TryFindPath(grid, new Vector2Int(0, 0), new Vector2Int(4, 0), 3f, out _));
        }

        [Test]
        public void TryFindPath_ReusedAfterAnotherSearch_IsNotAffectedByIt()
        {
            var pathfinder = new GridPathfinder(CreateGrid("....."), WaterMultiplier);
            var path = new List<Vector2Int>();
            pathfinder.TryFindPath(new Vector2Int(0, 0), cell => cell.x == 4, NoLimit, path);

            Assert.IsTrue(pathfinder.TryFindPath(new Vector2Int(4, 0), cell => cell.x == 2, NoLimit, path));

            CollectionAssert.AreEqual(new[] { new Vector2Int(3, 0), new Vector2Int(2, 0) }, path);
        }

        [Test]
        public void GetReachableCells_MapSplitByMountains_ReturnsOnlyOwnSide()
        {
            var pathfinder = new GridPathfinder(CreateGrid(".WM.."), WaterMultiplier);

            var cells = pathfinder.GetReachableCells(new Vector2Int(0, 0));

            CollectionAssert.AreEqual(new[] { new Vector2Int(0, 0), new Vector2Int(1, 0) }, cells);
        }

        [Test]
        public void Constructor_ZeroWaterMultiplier_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GridPathfinder(new WorldGrid(1, 1), 0f));
        }

        private static List<Vector2Int> FindPath(WorldGrid grid, Vector2Int start, Vector2Int goal)
        {
            Assert.IsTrue(TryFindPath(grid, start, goal, NoLimit, out var path), "Expected a path.");
            return path;
        }

        private static bool TryFindPath(WorldGrid grid, Vector2Int start, Vector2Int goal, float maxCost, out List<Vector2Int> path)
        {
            path = new List<Vector2Int>();
            return new GridPathfinder(grid, WaterMultiplier).TryFindPath(start, cell => cell == goal, maxCost, path);
        }

        /// <summary>
        /// Builds a grid from rows of '.' (grass), 'M' (mountain) and 'W' (water). The last row is y = 0.
        /// </summary>
        private static WorldGrid CreateGrid(params string[] rows)
        {
            var grid = new WorldGrid(rows[0].Length, rows.Length);
            for (int y = 0; y < grid.Height; y++)
            {
                string row = rows[rows.Length - 1 - y];
                for (int x = 0; x < grid.Width; x++)
                {
                    grid.Set(x, y, ToTerrain(row[x]));
                }
            }
            return grid;
        }

        private static TerrainType ToTerrain(char symbol)
        {
            switch (symbol)
            {
                case '.':
                    return TerrainType.Grass;
                case 'M':
                    return TerrainType.Mountain;
                case 'W':
                    return TerrainType.Water;
                default:
                    throw new ArgumentOutOfRangeException(nameof(symbol), symbol, "Unknown terrain symbol.");
            }
        }
    }
}
