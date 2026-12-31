using NUnit.Framework;
using Personal.Simulation.Cameras;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class CameraBoundsTests
    {
        private const float Tolerance = 0.0001f;

        private static readonly Rect Bounds = new Rect(0f, 0f, 100f, 50f);
        private static readonly Vector2 HalfExtents = new Vector2(10f, 5f);

        [TestCase(30f, 20f, 30f, 20f, TestName = "Clamp_InsideBounds_IsUnchanged")]
        [TestCase(-5f, 20f, 10f, 20f, TestName = "Clamp_PastLeftEdge_StopsAtEdge")]
        [TestCase(105f, 20f, 90f, 20f, TestName = "Clamp_PastRightEdge_StopsAtEdge")]
        [TestCase(30f, -5f, 30f, 5f, TestName = "Clamp_PastBottomEdge_StopsAtEdge")]
        [TestCase(30f, 55f, 30f, 45f, TestName = "Clamp_PastTopEdge_StopsAtEdge")]
        public void Clamp_KeepsViewInsideBounds(float x, float y, float expectedX, float expectedY)
        {
            Vector2 result = CameraBounds.Clamp(new Vector2(x, y), Bounds, HalfExtents);

            Assert.AreEqual(expectedX, result.x, Tolerance, "x");
            Assert.AreEqual(expectedY, result.y, Tolerance, "y");
        }

        [Test]
        public void Clamp_MapSmallerThanView_IsCentred()
        {
            Vector2 result = CameraBounds.Clamp(new Vector2(3f, 40f), Bounds, new Vector2(60f, 30f));

            Assert.AreEqual(50f, result.x, Tolerance, "x");
            Assert.AreEqual(25f, result.y, Tolerance, "y");
        }
    }
}
