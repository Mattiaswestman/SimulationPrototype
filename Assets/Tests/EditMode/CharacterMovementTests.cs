using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class CharacterMovementTests
    {
        private const float Speed = 2f;
        private const float WaterMultiplier = 0.5f;
        private const float HalfSize = 0.4f;
        private const float DeltaTime = 0.5f; // Speed * DeltaTime = one cell per step on grass.
        private const float Tolerance = 0.0001f;

        private static readonly Vector2 CellCentre = new Vector2(2.5f, 2.5f);

        [Test]
        public void Step_OnGrass_MovesAtFullSpeed()
        {
            var movement = CreateMovement(new WorldGrid(5, 5));

            Vector2 result = movement.Step(CellCentre, Vector2.right, DeltaTime);

            AssertApproximately(new Vector2(3.5f, 2.5f), result);
        }

        [Test]
        public void Step_InWater_MovesAtWaterMultiplier()
        {
            var grid = new WorldGrid(5, 5);
            grid.Set(2, 2, TerrainType.Water);
            var movement = CreateMovement(grid);

            Vector2 result = movement.Step(CellCentre, Vector2.right, DeltaTime);

            AssertApproximately(new Vector2(3f, 2.5f), result);
        }

        [Test]
        public void Step_DiagonalIntoMountain_SlidesAlongOtherAxis()
        {
            var grid = new WorldGrid(5, 5);
            grid.Set(3, 2, TerrainType.Mountain);
            var movement = CreateMovement(grid);

            Vector2 result = movement.Step(CellCentre, new Vector2(1f, 1f), DeltaTime);

            float diagonalStep = Speed * DeltaTime / Mathf.Sqrt(2f);
            AssertApproximately(new Vector2(2.5f, 2.5f + diagonalStep), result);
        }

        [Test]
        public void Step_IntoMapEdge_DoesNotMove()
        {
            var movement = CreateMovement(new WorldGrid(5, 5));
            var nearEdge = new Vector2(4.5f, 2.5f);

            Vector2 result = movement.Step(nearEdge, Vector2.right, DeltaTime);

            AssertApproximately(nearEdge, result);
        }

        [Test]
        public void Step_Diagonal_IsNotFasterThanStraight()
        {
            var movement = CreateMovement(new WorldGrid(5, 5));

            Vector2 result = movement.Step(CellCentre, new Vector2(1f, 1f), DeltaTime);

            Assert.AreEqual(Speed * DeltaTime, Vector2.Distance(CellCentre, result), Tolerance);
        }

        [Test]
        public void IsBlocked_BoxOverlapsMountain_ReturnsTrue()
        {
            var grid = new WorldGrid(5, 5);
            grid.Set(3, 2, TerrainType.Mountain);
            var movement = CreateMovement(grid);

            Assert.IsTrue(movement.IsBlocked(new Vector2(2.7f, 2.5f)));
            Assert.IsFalse(movement.IsBlocked(CellCentre));
        }

        [Test]
        public void IsBlocked_BoxOverlapsBlockedCell_ReturnsTrue()
        {
            var grid = new WorldGrid(5, 5);
            grid.SetBlocked(3, 2, true);
            var movement = CreateMovement(grid);

            Assert.IsTrue(movement.IsBlocked(new Vector2(2.7f, 2.5f)));
            Assert.IsFalse(movement.IsBlocked(CellCentre));
        }

        [Test]
        public void StepTowards_TargetFarAway_MovesOneStepTowardsIt()
        {
            var movement = CreateMovement(new WorldGrid(5, 5));

            Vector2 result = movement.StepTowards(CellCentre, new Vector2(4.5f, 2.5f), DeltaTime);

            AssertApproximately(new Vector2(3.5f, 2.5f), result);
        }

        [Test]
        public void StepTowards_TargetWithinOneStep_StopsOnTarget()
        {
            var movement = CreateMovement(new WorldGrid(5, 5));
            var target = new Vector2(2.75f, 2.5f);

            Vector2 result = movement.StepTowards(CellCentre, target, DeltaTime);

            AssertApproximately(target, result);
        }

        [Test]
        public void StepTowards_InWater_MovesAtWaterMultiplier()
        {
            var grid = new WorldGrid(5, 5);
            grid.Set(2, 2, TerrainType.Water);
            var movement = CreateMovement(grid);

            Vector2 result = movement.StepTowards(CellCentre, new Vector2(4.5f, 2.5f), DeltaTime);

            AssertApproximately(new Vector2(3f, 2.5f), result);
        }

        private static CharacterMovement CreateMovement(WorldGrid grid)
        {
            return new CharacterMovement(grid, Speed, WaterMultiplier, HalfSize);
        }

        private static void AssertApproximately(Vector2 expected, Vector2 actual)
        {
            Assert.AreEqual(expected.x, actual.x, Tolerance, "x");
            Assert.AreEqual(expected.y, actual.y, Tolerance, "y");
        }
    }
}
