using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class GridRegionsTests
    {
        private static readonly Vector2Int Left = new Vector2Int(0, 0);
        private static readonly Vector2Int Middle = new Vector2Int(1, 0);
        private static readonly Vector2Int Right = new Vector2Int(2, 0);

        [Test]
        public void CanReach_WallIsBuiltAndRemoved_FollowsTheGrid()
        {
            var grid = new WorldGrid(3, 1);
            var regions = new GridRegions(grid);
            Assert.IsTrue(regions.CanReach(Left, Right));

            grid.SetBlocked(Middle.x, Middle.y, true);
            Assert.IsFalse(regions.CanReach(Left, Right));

            grid.SetBlocked(Middle.x, Middle.y, false);
            Assert.IsTrue(regions.CanReach(Left, Right));
        }

        [Test]
        public void CanReach_StartIsBlocked_ReachesBothSidesButNotTheOtherWay()
        {
            var grid = new WorldGrid(3, 1);
            grid.SetBlocked(Middle.x, Middle.y, true);
            var regions = new GridRegions(grid);

            Assert.IsTrue(regions.CanReach(Middle, Left));
            Assert.IsTrue(regions.CanReach(Middle, Right));
            Assert.IsFalse(regions.CanReach(Left, Middle));
        }

        [Test]
        public void CanReach_OutsideMap_ReturnsFalse()
        {
            Assert.IsFalse(new GridRegions(new WorldGrid(3, 1)).CanReach(Left, new Vector2Int(3, 0)));
        }

        [Test]
        public void CanReach_RandomMaps_AgreesWithPathfinder()
        {
            var random = new System.Random(3);
            var path = new List<Vector2Int>();
            for (int map = 0; map < 20; map++)
            {
                var grid = new WorldGrid(12, 12);
                for (int i = 0; i < 60; i++)
                {
                    grid.Set(random.Next(12), random.Next(12), TerrainType.Mountain);
                }
                var pathfinder = new GridPathfinder(grid, 0.5f);

                for (int i = 0; i < 50; i++)
                {
                    var from = new Vector2Int(random.Next(12), random.Next(12));
                    var to = new Vector2Int(random.Next(12), random.Next(12));
                    bool hasPath = pathfinder.TryFindPath(from, cell => cell == to, float.PositiveInfinity, path);

                    Assert.AreEqual(hasPath, pathfinder.CanReach(from, to), $"Map {map}, {from} to {to}.");
                }
            }
        }
    }
}
