using System;
using System.Collections.Generic;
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

        // More candidates spread the food more evenly, but take longer.
        private const int FoodCandidates = 10;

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

        /// <summary>
        /// How many food sources a map of the given size should have.
        /// </summary>
        public static int GetFoodCount(int width, int height, float foodPer10000Cells)
        {
            return Mathf.RoundToInt(foodPer10000Cells * width * height / 10000f);
        }

        /// <summary>
        /// Picks grass cells for food, spread evenly over the map. Each one is the candidate farthest from the food
        /// already picked, out of a few random ones. Returns fewer than <paramref name="count"/> cells if there is not
        /// enough grass. The same grid and seed always give the same cells.
        /// </summary>
        public static List<Vector2Int> GenerateFoodCells(WorldGrid grid, int count, int seed)
        {
            Assert.IsNotNull(grid, "A grid is required.");

            var grass = new List<Vector2Int>();
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    if (grid.Get(x, y) == TerrainType.Grass)
                    {
                        grass.Add(new Vector2Int(x, y));
                    }
                }
            }

            var random = new System.Random(seed);
            var cells = new List<Vector2Int>();
            while (cells.Count < count && grass.Count > 0)
            {
                int best = 0;
                int bestDistance = -1;
                for (int i = 0; i < FoodCandidates; i++)
                {
                    int index = random.Next(grass.Count);
                    int distance = GetSquaredDistanceToNearest(grass[index], cells);
                    if (distance > bestDistance)
                    {
                        best = index;
                        bestDistance = distance;
                    }
                }

                cells.Add(grass[best]);

                // The order of the candidates doesn't matter, so move the last one here instead of shifting them all.
                grass[best] = grass[grass.Count - 1];
                grass.RemoveAt(grass.Count - 1);
            }

            return cells;
        }

        private static int GetSquaredDistanceToNearest(Vector2Int cell, List<Vector2Int> others)
        {
            int nearest = int.MaxValue;
            foreach (Vector2Int other in others)
            {
                nearest = Mathf.Min(nearest, (other - cell).sqrMagnitude);
            }
            return nearest;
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
