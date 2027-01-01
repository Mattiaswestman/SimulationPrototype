using NUnit.Framework;
using Personal.Simulation.Cameras;

namespace Personal.Simulation.Tests
{
    public class CameraZoomTests
    {
        private const float Tolerance = 0.0001f;
        private const float Sensitivity = 0.2f;
        private const float MinSize = 5f;
        private const float MaxSize = 30f;

        [TestCase(10f, 1f, 8f, TestName = "ApplyScroll_ScrollUp_ZoomsIn")]
        [TestCase(10f, -1f, 12.5f, TestName = "ApplyScroll_ScrollDown_ZoomsOut")]
        [TestCase(10f, 0f, 10f, TestName = "ApplyScroll_NoScroll_IsUnchanged")]
        [TestCase(6f, 5f, MinSize, TestName = "ApplyScroll_PastMin_StopsAtMin")]
        [TestCase(28f, -5f, MaxSize, TestName = "ApplyScroll_PastMax_StopsAtMax")]
        [TestCase(2f, 0f, MinSize, TestName = "ApplyScroll_StartBelowMin_IsPulledInside")]
        [TestCase(50f, 0f, MaxSize, TestName = "ApplyScroll_StartAboveMax_IsPulledInside")]
        public void ApplyScroll_ScalesSizeWithinLimits(float size, float scroll, float expected)
        {
            float result = CameraZoom.ApplyScroll(size, scroll, Sensitivity, MinSize, MaxSize);

            Assert.AreEqual(expected, result, Tolerance);
        }
    }
}
