using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Construction;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using Personal.Simulation.Npcs;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class BuildActivityTests
    {
        private const float DeltaTime = 0.1f;
        private const float SecondsToBuild = 2f;

        private WorldGrid _grid;
        private GridPathfinder _pathfinder;
        private BuildMap _map;
        private BuildableDefinition _wall;
        private List<Blueprint> _blueprints;

        [SetUp]
        public void SetUp()
        {
            _grid = new WorldGrid(12, 5);
            _pathfinder = new GridPathfinder(_grid, 0.5f);
            _map = new BuildMap(_grid);
            _wall = TestBuildables.Create(SecondsToBuild, true);
            _blueprints = new List<Blueprint>();
            _map.BlueprintAdded += _blueprints.Add;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_wall);
        }

        [Test]
        public void Priority_IsZeroWithoutFreeBlueprint()
        {
            var activity = CreateActivity(0, 0);
            Assert.AreEqual(0f, activity.Priority);

            _map.TryPlace(new Vector2Int(5, 2), _wall);
            Assert.AreEqual(0.5f, activity.Priority);

            // The builder's own blueprint is reserved, but it still wants to finish it.
            activity.TryStart();
            Assert.AreEqual(0.5f, activity.Priority);
            Assert.AreEqual(0f, CreateActivity(0, 0).Priority);
        }

        [Test]
        public void Tick_UntilFinished_BuildsFromCellBeside()
        {
            var cell = new Vector2Int(5, 2);
            _map.TryPlace(cell, _wall);
            var body = CreateBody(0, 2);
            var activity = new BuildActivity(_map, body);

            Assert.IsTrue(activity.TryStart());
            RunUntilFinished(activity);
            activity.Stop();

            Assert.IsFalse(_grid.IsWalkable(5, 2));
            Assert.AreEqual(new Vector2Int(4, 2), body.Cell);
        }

        [Test]
        public void TryStart_StandingOnPlannedWall_StepsAside()
        {
            _map.TryPlace(new Vector2Int(5, 2), _wall);
            var body = CreateBody(5, 2);
            var activity = new BuildActivity(_map, body);

            activity.TryStart();
            RunUntilFinished(activity);

            Assert.AreNotEqual(new Vector2Int(5, 2), body.Cell);
        }

        [Test]
        public void TryStart_OneBlueprintTwoBuilders_OnlyFirstStarts()
        {
            _map.TryPlace(new Vector2Int(5, 2), _wall);

            Assert.IsTrue(CreateActivity(0, 0).TryStart());
            Assert.IsFalse(CreateActivity(6, 2).TryStart());
        }

        [Test]
        public void TryStart_Unreachable_ReturnsFalseAndDoesNotReserve()
        {
            _map.TryPlace(new Vector2Int(8, 2), _wall);
            for (int y = 0; y < _grid.Height; y++)
            {
                _grid.SetBlocked(3, y, true);
            }

            Assert.AreEqual(0f, CreateActivity(0, 0).Priority);
            Assert.IsFalse(CreateActivity(0, 0).TryStart());
            Assert.IsTrue(_blueprints[0].Reservation.IsFree);
        }

        [Test]
        public void Stop_HalfWay_KeepsProgressForNextBuilder()
        {
            _map.TryPlace(new Vector2Int(1, 0), _wall);
            var first = CreateActivity(0, 0);
            first.TryStart();
            for (int i = 0; i < 10; i++)
            {
                first.Tick(DeltaTime);
            }
            first.Stop();
            float progress = _blueprints[0].Progress;
            Assert.Greater(progress, 0f);
            Assert.Less(progress, 1f);

            var second = CreateActivity(3, 0);
            Assert.IsTrue(second.TryStart());
            Assert.AreEqual(progress, _blueprints[0].Progress);
            RunUntilFinished(second);

            Assert.IsFalse(_grid.IsWalkable(1, 0));
        }

        [Test]
        public void Tick_BlueprintCancelled_EndsWithoutBuilding()
        {
            var cell = new Vector2Int(1, 0);
            _map.TryPlace(cell, _wall);
            var activity = CreateActivity(0, 0);
            activity.TryStart();
            activity.Tick(DeltaTime);

            _map.TryCancel(cell);

            Assert.IsTrue(activity.Tick(DeltaTime));
            activity.Stop();
            Assert.IsTrue(_grid.IsWalkable(cell.x, cell.y));
        }

        [Test]
        public void Tick_CancelledAndPlacedAgain_DoesNotWorkOnNewBlueprint()
        {
            var cell = new Vector2Int(1, 0);
            _map.TryPlace(cell, _wall);
            var activity = CreateActivity(0, 0);
            activity.TryStart();
            _map.TryCancel(cell);
            _map.TryPlace(cell, _wall);

            Assert.IsTrue(activity.Tick(DeltaTime));
            Assert.AreEqual(0f, _blueprints[1].Progress);
        }

        [Test]
        public void Simulation_HungryBuilder_EatsAndThenFinishesWall()
        {
            var sources = new NeedSourceRegistry();
            var food = new Vector2Int(11, 4);
            sources.Add(new NeedSource(food, NeedType.Hunger, 0.2f));
            for (int x = 3; x < 8; x++)
            {
                _map.TryPlace(new Vector2Int(x, 2), _wall);
            }

            // Gets hungry after about four seconds, long before the wall is finished.
            var hunger = new Need(NeedType.Hunger, 100f, 0.3f, 0.34f);
            var body = CreateBody(0, 0);
            var brain = new NpcBrain(new[] { hunger }, new INpcActivity[]
            {
                new SatisfyNeedActivity(hunger, sources, body),
                new BuildActivity(_map, body),
                new WanderActivity(_grid, body, 3, new System.Random(1)),
            });

            int wallsWhenEating = -1;
            for (int tick = 0; tick < 1000; tick++)
            {
                float before = hunger.Value;
                brain.Tick(DeltaTime);
                if (wallsWhenEating < 0 && hunger.Value > before)
                {
                    wallsWhenEating = CountWalls();
                }
            }

            Assert.GreaterOrEqual(wallsWhenEating, 0, "Never ate.");
            Assert.Less(wallsWhenEating, 5, "Finished the wall before eating.");
            Assert.AreEqual(5, CountWalls());
            Assert.AreEqual("Wander", brain.CurrentActivity.Name);
        }

        private int CountWalls()
        {
            int count = 0;
            for (int x = 3; x < 8; x++)
            {
                if (!_grid.IsWalkable(x, 2))
                {
                    count++;
                }
            }
            return count;
        }

        private static void RunUntilFinished(INpcActivity activity)
        {
            const int maxTicks = 1000;
            for (int i = 0; i < maxTicks; i++)
            {
                if (activity.Tick(DeltaTime))
                {
                    return;
                }
            }
            Assert.Fail($"Not finished after {maxTicks} ticks.");
        }

        private BuildActivity CreateActivity(int x, int y)
        {
            return new BuildActivity(_map, CreateBody(x, y));
        }

        private NpcBody CreateBody(int x, int y)
        {
            return new NpcBody(_grid, _pathfinder, 1f, 2f, 0.5f, new Vector2Int(x, y));
        }
    }
}
