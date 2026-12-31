using System;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Npcs;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class WanderActivityTests
    {
        private const int Radius = 3;
        private const float DeltaTime = 0.1f;
        private const float WalkSpeed = 1f;
        private const float RunSpeed = 3f;

        [Test]
        public void Tick_ManyWalks_StaysWithinRadiusAndNeverEntersMountain()
        {
            var grid = CreateGridWithMountains();
            var body = CreateBody(grid, new Vector2Int(10, 10));
            var activity = new WanderActivity(grid, body, Radius, new System.Random(1));
            bool hasMoved = false;

            for (int walk = 0; walk < 50; walk++)
            {
                Vector2Int start = body.Cell;
                Assert.IsTrue(activity.TryStart());

                RunUntilFinished(activity, () =>
                    Assert.AreNotEqual(TerrainType.Mountain, grid.Get(body.Cell.x, body.Cell.y), $"In a mountain at {body.Position}."));

                Assert.LessOrEqual(Mathf.Abs(body.Cell.x - start.x), Radius);
                Assert.LessOrEqual(Mathf.Abs(body.Cell.y - start.y), Radius);
                hasMoved |= body.Cell != start;
            }

            Assert.IsTrue(hasMoved);
        }

        [Test]
        public void Tick_WhileMoving_MovesAtWalkSpeed()
        {
            var grid = new WorldGrid(20, 20);
            var body = CreateBody(grid, new Vector2Int(10, 10));
            var activity = new WanderActivity(grid, body, Radius, new System.Random(1));
            activity.TryStart();
            Vector2 start = body.Position;

            activity.Tick(DeltaTime);

            Assert.AreEqual(WalkSpeed * DeltaTime, Vector2.Distance(start, body.Position), 0.0001f);
        }

        [Test]
        public void TryStart_NowhereToGo_PausesInPlace()
        {
            var grid = new WorldGrid(1, 1);
            grid.Set(0, 0, TerrainType.Water);
            var body = CreateBody(grid, Vector2Int.zero);
            var activity = new WanderActivity(grid, body, Radius, new System.Random(1));

            Assert.IsTrue(activity.TryStart());
            RunUntilFinished(activity, () => { });

            Assert.AreEqual(new Vector2(0.5f, 0.5f), body.Position);
        }

        private static void RunUntilFinished(INpcActivity activity, Action onTick)
        {
            const int maxTicks = 1000;
            for (int i = 0; i < maxTicks; i++)
            {
                bool isFinished = activity.Tick(DeltaTime);
                onTick();
                if (isFinished)
                {
                    return;
                }
            }
            Assert.Fail($"Not finished after {maxTicks} ticks.");
        }

        private static WorldGrid CreateGridWithMountains()
        {
            var grid = new WorldGrid(20, 20);
            var random = new System.Random(2);
            for (int i = 0; i < 80; i++)
            {
                grid.Set(random.Next(grid.Width), random.Next(grid.Height), TerrainType.Mountain);
            }
            grid.Set(10, 10, TerrainType.Grass);
            return grid;
        }

        private static NpcBody CreateBody(WorldGrid grid, Vector2Int cell)
        {
            return new NpcBody(grid, new GridPathfinder(grid, 0.5f), WalkSpeed, RunSpeed, 0.5f, cell);
        }
    }
}
