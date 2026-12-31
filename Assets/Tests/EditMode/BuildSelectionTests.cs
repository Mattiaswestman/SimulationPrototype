using NUnit.Framework;
using Personal.Simulation.Construction;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class BuildSelectionTests
    {
        private BuildableDefinition _wall;
        private BuildableDefinition _bed;
        private BuildSelection _selection;

        [SetUp]
        public void SetUp()
        {
            _wall = ScriptableObject.CreateInstance<BuildableDefinition>();
            _bed = ScriptableObject.CreateInstance<BuildableDefinition>();
            _selection = new BuildSelection();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_wall);
            Object.DestroyImmediate(_bed);
        }

        [Test]
        public void Toggle_NothingSelected_Selects()
        {
            Assert.IsFalse(_selection.HasSelection);

            _selection.Toggle(_wall);

            Assert.IsTrue(_selection.HasSelection);
            Assert.AreSame(_wall, _selection.Current);
        }

        [Test]
        public void Toggle_SameAgain_Deselects()
        {
            _selection.Toggle(_wall);

            _selection.Toggle(_wall);

            Assert.IsFalse(_selection.HasSelection);
        }

        [Test]
        public void Toggle_Other_Switches()
        {
            _selection.Toggle(_wall);

            _selection.Toggle(_bed);

            Assert.AreSame(_bed, _selection.Current);
        }

        [Test]
        public void Clear_Deselects()
        {
            _selection.Toggle(_wall);

            _selection.Clear();

            Assert.IsFalse(_selection.HasSelection);
        }
    }
}
