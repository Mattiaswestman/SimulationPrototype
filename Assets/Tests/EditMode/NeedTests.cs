using System;
using NUnit.Framework;
using Personal.Simulation.Enums;
using Personal.Simulation.Needs;

namespace Personal.Simulation.Tests
{
    public class NeedTests
    {
        private const float SecondsToEmpty = 100f;
        private const float SeekThreshold = 0.3f;
        private const float Tolerance = 0.0001f;

        [Test]
        public void Drain_HalfTheTimeToEmpty_LeavesHalf()
        {
            var need = CreateNeed(1f);

            need.Drain(SecondsToEmpty * 0.5f);

            Assert.AreEqual(0.5f, need.Value, Tolerance);
        }

        [Test]
        public void Drain_LongerThanTimeToEmpty_StopsAtZero()
        {
            var need = CreateNeed(1f);

            need.Drain(SecondsToEmpty * 2f);

            Assert.AreEqual(0f, need.Value);
        }

        [Test]
        public void Restore_MoreThanMissing_StopsAtFull()
        {
            var need = CreateNeed(0.5f);
            Assert.IsFalse(need.IsFull);

            need.Restore(0.8f);

            Assert.AreEqual(1f, need.Value);
            Assert.IsTrue(need.IsFull);
        }

        [TestCase(0.29f, true)]
        [TestCase(0.3f, false)]
        [TestCase(0.31f, false)]
        public void IsBelowThreshold_ReturnsExpected(float value, bool expected)
        {
            Assert.AreEqual(expected, CreateNeed(value).IsBelowThreshold);
        }

        [Test]
        public void Constructor_ZeroSecondsToEmpty_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Need(NeedType.Hunger, 0f, SeekThreshold, 1f));
        }

        private static Need CreateNeed(float startValue)
        {
            return new Need(NeedType.Hunger, SecondsToEmpty, SeekThreshold, startValue);
        }
    }
}
