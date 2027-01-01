using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using Personal.Simulation.Npcs;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class SatisfyNeedActivityTests
    {
        private const float DeltaTime = 0.1f;
        private const float SeekThreshold = 0.3f;
        private const float WalkSpeed = 1f;
        private const float RunSpeed = 3f;

        private WorldGrid _grid;
        private GridPathfinder _pathfinder;
        private NeedSourceRegistry _sources;

        [SetUp]
        public void SetUp()
        {
            _grid = new WorldGrid(10, 3);
            _pathfinder = new GridPathfinder(_grid, 0.5f);
            _sources = new NeedSourceRegistry();
        }

        [TestCase(1f, 0f)]
        [TestCase(0.3f, 0f)]
        [TestCase(0.15f, 1.5f)]
        [TestCase(0f, 2f)]
        public void Priority_RisesAsNeedEmpties(float value, float expected)
        {
            AddSource(6);
            var activity = CreateActivity(CreateNeed(value), CreateBody(0));

            Assert.AreEqual(expected, activity.Priority, 0.0001f);
        }

        [Test]
        public void Priority_NoFreeSource_IsZeroUntilOneIsFree()
        {
            var source = AddSource(6);
            var user = new object();
            source.Reservation.TryReserve(user);
            var activity = CreateActivity(CreateNeed(0f), CreateBody(0));
            Assert.AreEqual(0f, activity.Priority);

            source.Reservation.Release(user);

            Assert.AreEqual(2f, activity.Priority);
        }

        [Test]
        public void Tick_WayBecomesBlocked_EndsWithoutRestoringNeed()
        {
            AddSource(6);
            var need = CreateNeed(0.1f);
            var body = CreateBody(0);
            var activity = CreateActivity(need, body);
            activity.TryStart();
            for (int y = 0; y < _grid.Height; y++)
            {
                _grid.SetBlocked(3, y, true);
            }

            RunUntilFinished(activity);

            Assert.AreEqual(0.1f, need.Value);
            Assert.AreEqual(2, body.Cell.x);
        }

        [Test]
        public void Tick_UntilFinished_WalksToSourceAndFillsNeed()
        {
            AddSource(6);
            var need = CreateNeed(0.1f);
            var body = CreateBody(0);
            var activity = CreateActivity(need, body);

            Assert.IsTrue(activity.TryStart());
            RunUntilFinished(activity);

            Assert.IsTrue(need.IsFull);
            Assert.AreEqual(new Vector2(6.5f, 1.5f), body.Position);
        }

        [Test]
        public void Tick_OnTheWay_MovesAtRunSpeed()
        {
            AddSource(6);
            var body = CreateBody(0);
            var activity = CreateActivity(CreateNeed(0.1f), body);
            activity.TryStart();
            Vector2 start = body.Position;

            activity.Tick(DeltaTime);

            Assert.AreEqual(RunSpeed * DeltaTime, Vector2.Distance(start, body.Position), 0.0001f);
        }

        [Test]
        public void Tick_OnTheWay_DoesNotRestoreNeed()
        {
            AddSource(6);
            var need = CreateNeed(0.1f);
            var activity = CreateActivity(need, CreateBody(0));
            activity.TryStart();

            activity.Tick(DeltaTime);

            Assert.AreEqual(0.1f, need.Value);
        }

        [Test]
        public void TryStart_NoSource_ReturnsFalse()
        {
            Assert.IsFalse(CreateActivity(CreateNeed(0.1f), CreateBody(0)).TryStart());
        }

        [Test]
        public void TryStart_SourceBehindMountains_ReturnsFalseAndDoesNotReserve()
        {
            var source = AddSource(6);
            for (int y = 0; y < _grid.Height; y++)
            {
                _grid.Set(3, y, TerrainType.Mountain);
            }

            Assert.AreEqual(0f, CreateActivity(CreateNeed(0.1f), CreateBody(0)).Priority);
            Assert.IsFalse(CreateActivity(CreateNeed(0.1f), CreateBody(0)).TryStart());
            Assert.IsTrue(source.Reservation.IsFree);
        }

        [Test]
        public void TryStart_OnlySourceIsReserved_ReturnsFalse()
        {
            AddSource(6);
            CreateActivity(CreateNeed(0.1f), CreateBody(0)).TryStart();

            Assert.IsFalse(CreateActivity(CreateNeed(0.1f), CreateBody(5)).TryStart());
        }

        [Test]
        public void TryStart_NearestSourceIsReserved_UsesNextOne()
        {
            var near = AddSource(2);
            var far = AddSource(8);
            near.Reservation.TryReserve(new object());

            Assert.IsTrue(CreateActivity(CreateNeed(0.1f), CreateBody(0)).TryStart());

            Assert.IsFalse(far.Reservation.IsFree);
        }

        [Test]
        public void Stop_OnTheWay_ReleasesSource()
        {
            var source = AddSource(6);
            var activity = CreateActivity(CreateNeed(0.1f), CreateBody(0));
            activity.TryStart();
            activity.Tick(DeltaTime);
            Assert.IsFalse(source.Reservation.IsFree);

            activity.Stop();

            Assert.IsTrue(source.Reservation.IsFree);
        }

        [Test]
        public void Tick_ConsumableSource_IsRemovedOnlyFromItsCellAfterUse()
        {
            AddSource(6, isConsumedOnUse: true);
            AddSource(9, isConsumedOnUse: true);
            var activity = CreateActivity(CreateNeed(0.1f), CreateBody(0));
            activity.TryStart();

            RunUntilFinished(activity);
            activity.Stop();

            Assert.IsFalse(_sources.TryGetFree(new Vector2Int(6, 1), NeedType.Hunger, out _));
            Assert.IsTrue(_sources.TryGetFree(new Vector2Int(9, 1), NeedType.Hunger, out _));
        }

        [Test]
        public void Tick_LastingSource_RemainsAfterUse()
        {
            AddSource(6);
            var activity = CreateActivity(CreateNeed(0.1f), CreateBody(0));
            activity.TryStart();

            RunUntilFinished(activity);
            activity.Stop();

            Assert.IsTrue(_sources.TryGetFree(new Vector2Int(6, 1), NeedType.Hunger, out _));
        }

        [Test]
        public void Stop_BeforeFinished_KeepsConsumableSource()
        {
            AddSource(6, isConsumedOnUse: true);
            var activity = CreateActivity(CreateNeed(0.1f), CreateBody(0));
            activity.TryStart();
            activity.Tick(DeltaTime);

            activity.Stop();

            Assert.IsTrue(_sources.TryGetFree(new Vector2Int(6, 1), NeedType.Hunger, out _));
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

        private NeedSource AddSource(int x, bool isConsumedOnUse = false)
        {
            var source = new NeedSource(new Vector2Int(x, 1), NeedType.Hunger, 0.2f, isConsumedOnUse);
            _sources.Add(source);
            return source;
        }

        private NpcBody CreateBody(int x)
        {
            return new NpcBody(_grid, _pathfinder, WalkSpeed, RunSpeed, 0.5f, new Vector2Int(x, 1));
        }

        private SatisfyNeedActivity CreateActivity(Need need, NpcBody body)
        {
            return new SatisfyNeedActivity(need, _sources, body);
        }

        private static Need CreateNeed(float value)
        {
            return new Need(NeedType.Hunger, 180f, SeekThreshold, value);
        }
    }
}
