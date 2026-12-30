using System;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Fills a <see cref="WorldGrid"/> from a Perlin noise height map. The same seed always gives the same grid.
    /// </summary>
    public static class WorldGenerator
    {
        // Mathf.PerlinNoise loses precision far from the origin, so keep seed offsets moderate.
        private const int MaxNoiseOffset = 10000;

        public static WorldGrid Generate(WorldGenerationSettings settings, int seed)
        {
            Assert.IsNotNull(settings, "World generation settings are required.");

            return Generate(
                settings.Width,
                settings.Height,
                settings.NoiseScale,
                settings.WaterLevel,
                settings.MountainLevel,
                seed);
        }

        public static WorldGrid Generate(int width, int height, float noiseScale, float waterLevel, float mountainLevel, int seed)
        {
            if (mountainLevel < waterLevel)
            {
                throw new ArgumentException($"Mountain level ({mountainLevel}) must not be below water level ({waterLevel}).", nameof(mountainLevel));
            }

            var grid = new WorldGrid(width, height);

            var random = new System.Random(seed);
            float offsetX = random.Next(-MaxNoiseOffset, MaxNoiseOffset);
            float offsetY = random.Next(-MaxNoiseOffset, MaxNoiseOffset);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float noise = Mathf.PerlinNoise((x + offsetX) * noiseScale, (y + offsetY) * noiseScale);
                    grid.Set(x, y, Classify(noise, waterLevel, mountainLevel));
                }
            }

            return grid;
        }

        private static TerrainType Classify(float noise, float waterLevel, float mountainLevel)
        {
            if (noise < waterLevel)
            {
                return TerrainType.Water;
            }
            if (noise < mountainLevel)
            {
                return TerrainType.Grass;
            }
            return TerrainType.Mountain;
        }
    }
}
