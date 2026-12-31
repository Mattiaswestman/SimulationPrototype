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
            _wall = ScriptableObject.CreateInstance<BuildableDefinition>();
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
        public void AddStructure_OccupiedCell_Throws()
        {
            _map.TryPlace(Cell, _wall);

            Assert.Throws<InvalidOperationException>(() => _map.AddStructure(Cell));
        }
    }
}
