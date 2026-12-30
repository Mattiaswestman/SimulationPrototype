using System;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;

namespace Personal.Simulation.Tests
{
    public class WorldGeneratorTests
    {
        private const int Width = 64;
        private const int Height = 48;
        private const float NoiseScale = 0.08f;
        private const float WaterLevel = 0.35f;
        private const float MountainLevel = 0.7f;

        [Test]
        public void Generate_ReturnsGridOfRequestedSize()
        {
            var grid = Generate(seed: 1);

            Assert.AreEqual(Width, grid.Width);
            Assert.AreEqual(Height, grid.Height);
        }

        [Test]
        public void Generate_SameSeed_ProducesIdenticalGrids()
        {
            var first = Generate(seed: 42);
            var second = Generate(seed: 42);

            Assert.IsTrue(AreEqual(first, second));
        }

        [Test]
        public void Generate_DifferentSeeds_ProduceDifferentGrids()
        {
            var first = Generate(seed: 1);
            var second = Generate(seed: 2);

            Assert.IsFalse(AreEqual(first, second));
        }

        [Test]
        public void Generate_DefaultThresholds_ContainsEveryTerrainType()
        {
            var grid = Generate(seed: 7);

            Assert.IsTrue(Contains(grid, TerrainType.Grass));
            Assert.IsTrue(Contains(grid, TerrainType.Mountain));
            Assert.IsTrue(Contains(grid, TerrainType.Water));
        }

        [TestCase(2f, 2f, TerrainType.Water)]
        [TestCase(-1f, 2f, TerrainType.Grass)]
        [TestCase(-1f, -1f, TerrainType.Mountain)]
        public void Generate_ThresholdsOutsideNoiseRange_FillsWithSingleTerrain(float waterLevel, float mountainLevel, TerrainType expected)
        {
            var grid = WorldGenerator.Generate(Width, Height, NoiseScale, waterLevel, mountainLevel, seed: 3);

            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    Assert.AreEqual(expected, grid.Get(x, y), $"Unexpected terrain at ({x}, {y}).");
                }
            }
        }

        [Test]
        public void Generate_MountainLevelBelowWaterLevel_Throws()
        {
            Assert.Throws<ArgumentException>(() => WorldGenerator.Generate(Width, Height, NoiseScale, 0.6f, 0.4f, seed: 1));
        }

        private static WorldGrid Generate(int seed)
        {
            return WorldGenerator.Generate(Width, Height, NoiseScale, WaterLevel, MountainLevel, seed);
        }

        private static bool AreEqual(WorldGrid first, WorldGrid second)
        {
            for (int y = 0; y < first.Height; y++)
            {
                for (int x = 0; x < first.Width; x++)
                {
                    if (first.Get(x, y) != second.Get(x, y))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool Contains(WorldGrid grid, TerrainType terrain)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    if (grid.Get(x, y) == terrain)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
