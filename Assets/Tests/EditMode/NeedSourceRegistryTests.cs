using System;
using NUnit.Framework;
using Personal.Simulation.Enums;
using Personal.Simulation.Needs;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class NeedSourceRegistryTests
    {
        private static readonly Vector2Int Cell = new Vector2Int(2, 3);

        [Test]
        public void TryGetFree_MatchingSource_ReturnsIt()
        {
            var bed = CreateSource(NeedType.Energy);
            var registry = CreateRegistry(bed);

            Assert.IsTrue(registry.TryGetFree(Cell, NeedType.Energy, out var found));
            Assert.AreSame(bed, found);
        }

        [Test]
        public void TryGetFree_OtherTypeOrCell_ReturnsFalse()
        {
            var registry = CreateRegistry(CreateSource(NeedType.Energy));

            Assert.IsFalse(registry.TryGetFree(Cell, NeedType.Hunger, out var wrongType));
            Assert.IsNull(wrongType);
            Assert.IsFalse(registry.TryGetFree(Cell + Vector2Int.right, NeedType.Energy, out _));
        }

        [Test]
        public void ReservedSource_IsNotFreeUntilReleased()
        {
            var bed = CreateSource(NeedType.Energy);
            var registry = CreateRegistry(bed);
            var user = new object();

            Assert.IsTrue(bed.Reservation.TryReserve(user));
            Assert.IsFalse(registry.HasFree(NeedType.Energy, _ => true));
            Assert.IsFalse(registry.TryGetFree(Cell, NeedType.Energy, out _));

            bed.Reservation.Release(user);
            Assert.IsTrue(registry.HasFree(NeedType.Energy, _ => true));
            Assert.IsTrue(registry.TryGetFree(Cell, NeedType.Energy, out _));
        }

        [Test]
        public void HasFree_OnlyOtherType_ReturnsFalse()
        {
            var registry = CreateRegistry(CreateSource(NeedType.Energy));

            Assert.IsFalse(registry.HasFree(NeedType.Hunger, _ => true));
        }

        [Test]
        public void HasFree_CannotBeReached_ReturnsFalse()
        {
            var registry = CreateRegistry(CreateSource(NeedType.Energy));

            Assert.IsFalse(registry.HasFree(NeedType.Energy, cell => cell != Cell));
        }

        [Test]
        public void Add_OccupiedCell_Throws()
        {
            var registry = CreateRegistry(CreateSource(NeedType.Energy));

            Assert.Throws<InvalidOperationException>(() => registry.Add(CreateSource(NeedType.Hunger)));
        }

        [Test]
        public void TryReserve_AlreadyReserved_ReturnsFalse()
        {
            var bed = CreateSource(NeedType.Energy);
            bed.Reservation.TryReserve(new object());

            Assert.IsFalse(bed.Reservation.TryReserve(new object()));
        }

        [Test]
        public void Release_ByOtherUser_ThrowsAndKeepsReservation()
        {
            var bed = CreateSource(NeedType.Energy);
            bed.Reservation.TryReserve(new object());

            Assert.Throws<InvalidOperationException>(() => bed.Reservation.Release(new object()));
            Assert.IsFalse(bed.Reservation.IsFree);
        }

        private static NeedSource CreateSource(NeedType type)
        {
            return new NeedSource(Cell, type, 0.1f);
        }

        private static NeedSourceRegistry CreateRegistry(NeedSource source)
        {
            var registry = new NeedSourceRegistry();
            registry.Add(source);
            return registry;
        }
    }
}
