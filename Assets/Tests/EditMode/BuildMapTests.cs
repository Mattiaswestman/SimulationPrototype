using System;
using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Construction;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class BuildMapTests
    {
        private static readonly Vector2Int Cell = new Vector2Int(1, 1);

        private WorldGrid _grid;
        private BuildMap _map;
        private BuildableDefinition _wall;

        [SetUp]
        public void SetUp()
        {
            _grid = new WorldGrid(3, 3);
            _map = new BuildMap(_grid);
            _wall = TestBuildables.Create(2f, true);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_wall);
        }

        [TestCase(TerrainType.Grass, true)]
        [TestCase(TerrainType.Water, false)]
        [TestCase(TerrainType.Mountain, false)]
        public void CanPlace_DependsOnTerrain(TerrainType terrain, bool expected)
        {
            _grid.Set(Cell.x, Cell.y, terrain);

            Assert.AreEqual(expected, _map.CanPlace(Cell));
        }

        [TestCase(-1, 0)]
        [TestCase(0, 3)]
        public void CanPlace_OutsideMap_ReturnsFalse(int x, int y)
        {
            Assert.IsFalse(_map.CanPlace(new Vector2Int(x, y)));
        }

        [Test]
        public void TryPlace_FreeCell_AddsBlueprint()
        {
            var added = new List<Blueprint>();
            _map.BlueprintAdded += added.Add;

            Assert.IsTrue(_map.TryPlace(Cell, _wall));

            Assert.AreEqual(1, added.Count);
            Assert.AreEqual(Cell, added[0].Cell);
            Assert.AreSame(_wall, added[0].Definition);
        }

        [Test]
        public void TryPlace_CellWithBlueprint_ReturnsFalseAndAddsNothing()
        {
            _map.TryPlace(Cell, _wall);
            int addedCount = 0;
            _map.BlueprintAdded += _ => addedCount++;

            Assert.IsFalse(_map.TryPlace(Cell, _wall));

            Assert.AreEqual(0, addedCount);
        }

        [Test]
        public void TryPlace_CellWithStructure_ReturnsFalse()
        {
            _map.AddStructure(Cell);

            Assert.IsFalse(_map.TryPlace(Cell, _wall));
        }

        [Test]
        public void RemoveStructure_FreesCell()
        {
            _map.AddStructure(Cell);

            _map.RemoveStructure(Cell);

            Assert.IsTrue(_map.CanPlace(Cell));
        }

        [Test]
        public void TryCancel_Blueprint_RemovesItAndFreesCell()
        {
            Blueprint added = null;
            Blueprint removed = null;
            _map.BlueprintAdded += blueprint => added = blueprint;
            _map.BlueprintRemoved += blueprint => removed = blueprint;
            _map.TryPlace(Cell, _wall);

            Assert.IsTrue(_map.TryCancel(Cell));

            Assert.IsNotNull(removed);
            Assert.AreSame(added, removed);
            Assert.IsTrue(_map.CanPlace(Cell));
        }

        [Test]
        public void TryCancel_EmptyCellOrStructure_ReturnsFalse()
        {
            Assert.IsFalse(_map.TryCancel(Cell));

            _map.AddStructure(Cell);

            Assert.IsFalse(_map.TryCancel(Cell));
            Assert.IsFalse(_map.CanPlace(Cell));
        }

        [Test]
        public void Complete_Wall_BlocksCellAndReplacesBlueprint()
        {
            var blueprint = Place(Cell);
            var events = new List<string>();
            _map.BlueprintRemoved += _ => events.Add("removed");
            _map.BlueprintCompleted += _ => events.Add("completed");

            _map.Complete(blueprint);

            CollectionAssert.AreEqual(new[] { "removed", "completed" }, events);
            Assert.IsFalse(_grid.IsWalkable(Cell.x, Cell.y));
            Assert.IsFalse(_map.Contains(blueprint));
            Assert.IsFalse(_map.CanPlace(Cell));
            Assert.IsFalse(_map.TryCancel(Cell));
        }

        [Test]
        public void Complete_NonBlocking_LeavesCellWalkable()
        {
            var bed = TestBuildables.Create(2f, false);
            Blueprint blueprint = null;
            _map.BlueprintAdded += added => blueprint = added;
            _map.TryPlace(Cell, bed);

            _map.Complete(blueprint);

            Assert.IsTrue(_grid.IsWalkable(Cell.x, Cell.y));
            Assert.IsFalse(_map.CanPlace(Cell));
            UnityEngine.Object.DestroyImmediate(bed);
        }

        [Test]
        public void Complete_CancelledBlueprint_Throws()
        {
            var blueprint = Place(Cell);
            _map.TryCancel(Cell);

            Assert.Throws<InvalidOperationException>(() => _map.Complete(blueprint));
        }

        [Test]
        public void ReservedBlueprint_IsNotFree()
        {
            var blueprint = Place(Cell);
            var beside = Cell + Vector2Int.one;
            Assert.IsTrue(_map.HasFreeBlueprint(_ => true));
            Assert.IsTrue(_map.TryGetFreeBlueprintBeside(beside, out var found));
            Assert.AreSame(blueprint, found);

            blueprint.Reservation.TryReserve(this);

            Assert.IsFalse(_map.HasFreeBlueprint(_ => true));
            Assert.IsFalse(_map.TryGetFreeBlueprintBeside(beside, out _));
        }

        [Test]
        public void HasFreeBlueprint_NoCellBesideCanBeReached_ReturnsFalse()
        {
            Place(Cell);

            Assert.IsFalse(_map.HasFreeBlueprint(cell => cell == Cell));
        }

        [Test]
        public void TryGetFreeBlueprintBeside_OwnCell_ReturnsFalse()
        {
            Place(Cell);

            Assert.IsFalse(_map.TryGetFreeBlueprintBeside(Cell, out _));
        }

        [Test]
        public void CanBuildFrom_PlannedOrFinishedWall_ReturnsFalse()
        {
            Assert.IsTrue(_map.CanBuildFrom(Cell));

            var blueprint = Place(Cell);
            Assert.IsFalse(_map.CanBuildFrom(Cell));

            _map.Complete(blueprint);
            Assert.IsFalse(_map.CanBuildFrom(Cell));
        }

        [Test]
        public void AddStructure_OccupiedCell_Throws()
        {
            _map.TryPlace(Cell, _wall);

            Assert.Throws<InvalidOperationException>(() => _map.AddStructure(Cell));
        }

        private Blueprint Place(Vector2Int cell)
        {
            Blueprint placed = null;
            Action<Blueprint> onAdded = blueprint => placed = blueprint;
            _map.BlueprintAdded += onAdded;
            _map.TryPlace(cell, _wall);
            _map.BlueprintAdded -= onAdded;
            return placed;
        }
    }
}
