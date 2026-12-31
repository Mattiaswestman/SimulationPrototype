using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Construction;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class GridLineTests
    {
        [Test]
        public void GetCells_SameCell_ReturnsItOnce()
        {
            CollectionAssert.AreEqual(new[] { new Vector2Int(2, 3) }, GetCells(new Vector2Int(2, 3), new Vector2Int(2, 3)));
        }

        [Test]
        public void GetCells_Straight_ReturnsEveryCellInOrder()
        {
            CollectionAssert.AreEqual(
                new[] { new Vector2Int(3, 1), new Vector2Int(2, 1), new Vector2Int(1, 1), new Vector2Int(0, 1) },
                GetCells(new Vector2Int(3, 1), new Vector2Int(0, 1)));
        }

        [TestCase(7, 3)]
        [TestCase(3, 7)]
        [TestCase(-7, 3)]
        [TestCase(-3, -7)]
        [TestCase(5, -5)]
        [TestCase(0, -6)]
        public void GetCells_AnyDirection_HasNoGaps(int x, int y)
        {
            var to = new Vector2Int(x, y);

            var cells = GetCells(Vector2Int.zero, to);

            Assert.AreEqual(Vector2Int.zero, cells[0]);
            Assert.AreEqual(to, cells[cells.Count - 1]);
            for (int i = 1; i < cells.Count; i++)
            {
                Vector2Int step = cells[i] - cells[i - 1];
                Assert.AreEqual(1, Mathf.Max(Mathf.Abs(step.x), Mathf.Abs(step.y)), $"Gap between {cells[i - 1]} and {cells[i]}.");
            }
        }

        [Test]
        public void GetCells_ReusedList_IsClearedFirst()
        {
            var cells = new List<Vector2Int> { new Vector2Int(9, 9) };

            GridLine.GetCells(Vector2Int.zero, Vector2Int.right, cells);

            CollectionAssert.AreEqual(new[] { Vector2Int.zero, Vector2Int.right }, cells);
        }

        private static List<Vector2Int> GetCells(Vector2Int from, Vector2Int to)
        {
            var cells = new List<Vector2Int>();
            GridLine.GetCells(from, to, cells);
            return cells;
        }
    }
}
