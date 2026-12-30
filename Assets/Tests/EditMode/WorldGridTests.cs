using System;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;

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
    }
}
