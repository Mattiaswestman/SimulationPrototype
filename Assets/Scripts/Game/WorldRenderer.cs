using System;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Tilemaps;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Draws a <see cref="WorldGrid"/> onto a Tilemap, one tile per terrain type.
    /// </summary>
    public class WorldRenderer : MonoBehaviour
    {
        [SerializeField]
        private Tilemap _tilemap;

        [SerializeField]
        private TileBase _grassTile;

        [SerializeField]
        private TileBase _mountainTile;

        [SerializeField]
        private TileBase _waterTile;

        private void Awake()
        {
            Assert.IsNotNull(_tilemap, $"{nameof(WorldRenderer)} requires a Tilemap.");
            Assert.IsNotNull(_grassTile, $"{nameof(WorldRenderer)} requires a grass tile.");
            Assert.IsNotNull(_mountainTile, $"{nameof(WorldRenderer)} requires a mountain tile.");
            Assert.IsNotNull(_waterTile, $"{nameof(WorldRenderer)} requires a water tile.");
        }

        public void Render(WorldGrid grid)
        {
            Assert.IsNotNull(grid, "Cannot render a null grid.");

            // SetTilesBlock expects tiles ordered x first, then y, which matches this loop.
            var tiles = new TileBase[grid.Width * grid.Height];
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    tiles[y * grid.Width + x] = GetTile(grid.Get(x, y));
                }
            }

            _tilemap.ClearAllTiles();
            _tilemap.SetTilesBlock(new BoundsInt(0, 0, 0, grid.Width, grid.Height, 1), tiles);
        }

        private TileBase GetTile(TerrainType terrain)
        {
            switch (terrain)
            {
                case TerrainType.Grass:
                    return _grassTile;
                case TerrainType.Mountain:
                    return _mountainTile;
                case TerrainType.Water:
                    return _waterTile;
                default:
                    throw new ArgumentOutOfRangeException(nameof(terrain), terrain, "No tile assigned for terrain type.");
            }
        }
    }
}
