using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Npcs;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class NpcBodyTests
    {
        private const float DeltaTime = 0.1f;

        private WorldGrid _grid;
        private NpcBody _body;

        [SetUp]
        public void SetUp()
        {
            _grid = new WorldGrid(5, 2);
            _body = new NpcBody(_grid, new GridPathfinder(_grid, 0.5f), 1f, 2f, 0.5f, Vector2Int.zero);
        }

        [Test]
        public void Move_UntilDone_EndsAtCentreOfDestination()
        {
            Assert.IsTrue(TryMoveTo(new Vector2Int(3, 0)));

            Assert.IsTrue(MoveUntilDone());

            Assert.AreEqual(new Vector2(3.5f, 0.5f), _body.Position);
        }

        [Test]
        public void Move_NextCellBecomesBlocked_StopsInFrontOfIt()
        {
            TryMoveTo(new Vector2Int(4, 0));
            _grid.SetBlocked(2, 0, true);

            Assert.IsFalse(MoveUntilDone());

            Assert.IsFalse(_body.IsMoving);
            Assert.AreEqual(new Vector2Int(1, 0), _body.Cell);
        }

        [Test]
        public void Move_OwnCellBecomesBlocked_CanWalkOut()
        {
            _grid.SetBlocked(0, 0, true);

            Assert.IsTrue(TryMoveTo(new Vector2Int(2, 0)));
            Assert.IsTrue(MoveUntilDone());

            Assert.AreEqual(new Vector2Int(2, 0), _body.Cell);
        }

        [Test]
        public void TryMoveTo_NoWay_KeepsCurrentPath()
        {
            TryMoveTo(new Vector2Int(3, 0));
            _grid.SetBlocked(4, 0, true);

            Assert.IsFalse(TryMoveTo(new Vector2Int(4, 0)));
            Assert.IsTrue(MoveUntilDone());

            Assert.AreEqual(new Vector2Int(3, 0), _body.Cell);
        }

        private bool TryMoveTo(Vector2Int target)
        {
            return _body.TryMoveTo(cell => cell == target, float.PositiveInfinity, MovePace.Walk, out _);
        }

        /// <summary>
        /// Returns false if the way became blocked.
        /// </summary>
        private bool MoveUntilDone()
        {
            const int maxTicks = 1000;
            for (int i = 0; i < maxTicks && _body.IsMoving; i++)
            {
                if (!_body.Move(DeltaTime))
                {
                    return false;
                }
            }
            Assert.IsFalse(_body.IsMoving, $"Still moving after {maxTicks} ticks.");
            return true;
        }
    }
}
