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
        private const float DeltaTime = 0.5f; // Speed * DeltaTime = one cell per step on grass.
        private const float Tolerance = 0.0001f;

        private static readonly Vector2 CellCentre = new Vector2(2.5f, 2.5f);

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
            return new CharacterMovement(grid, Speed, WaterMultiplier);
        }

        private static void AssertApproximately(Vector2 expected, Vector2 actual)
        {
            Assert.AreEqual(expected.x, actual.x, Tolerance, "x");
            Assert.AreEqual(expected.y, actual.y, Tolerance, "y");
        }
    }
}
