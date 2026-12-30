using System;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class WorldGridTests
    {
        [TestCase(0, 10)]
        [TestCase(10, 0)]
        [TestCase(-1, 10)]
        public void Constructor_NonPositiveSize_Throws(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new WorldGrid(width, height));
        }

        [Test]
        public void Set_ThenGet_ReturnsSameTerrain()
        {
            var grid = new WorldGrid(4, 3);

            grid.Set(3, 2, TerrainType.Water);

            Assert.AreEqual(TerrainType.Water, grid.Get(3, 2));
        }

        [TestCase(0, 0, true)]
        [TestCase(3, 2, true)]
        [TestCase(4, 0, false)]
        [TestCase(0, 3, false)]
        [TestCase(-1, 0, false)]
        public void IsInBounds_ReturnsExpected(int x, int y, bool expected)
        {
            var grid = new WorldGrid(4, 3);

            Assert.AreEqual(expected, grid.IsInBounds(x, y));
        }

        [Test]
        public void Get_OutOfBounds_Throws()
        {
            var grid = new WorldGrid(4, 3);

            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Get(4, 0));
        }

        [Test]
        public void TryFindNearest_OriginMatches_ReturnsOrigin()
        {
            var grid = new WorldGrid(5, 5);

            bool found = grid.TryFindNearest(TerrainType.Grass, new Vector2Int(2, 2), out var cell);

            Assert.IsTrue(found);
            Assert.AreEqual(new Vector2Int(2, 2), cell);
        }

        [Test]
        public void TryFindNearest_SeveralMatches_ReturnsClosest()
        {
            var grid = new WorldGrid(10, 10);
            FillWith(grid, TerrainType.Water);
            grid.Set(0, 0, TerrainType.Grass);
            grid.Set(6, 5, TerrainType.Grass);
            grid.Set(9, 9, TerrainType.Grass);

            bool found = grid.TryFindNearest(TerrainType.Grass, new Vector2Int(5, 5), out var cell);

            Assert.IsTrue(found);
            Assert.AreEqual(new Vector2Int(6, 5), cell);
        }

        [Test]
        public void TryFindNearest_NoMatch_ReturnsFalse()
        {
            var grid = new WorldGrid(5, 5);
            FillWith(grid, TerrainType.Water);

            bool found = grid.TryFindNearest(TerrainType.Grass, new Vector2Int(2, 2), out _);

            Assert.IsFalse(found);
        }

        private static void FillWith(WorldGrid grid, TerrainType terrain)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    grid.Set(x, y, terrain);
                }
            }
        }
    }
}
