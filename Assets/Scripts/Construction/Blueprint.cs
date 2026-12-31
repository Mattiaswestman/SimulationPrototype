using Personal.Simulation.Data;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Something the player wants built in a cell, and how far the work on it has come. One builder at a time
    /// reserves it. The progress is kept if the builder leaves.
    /// </summary>
    public class Blueprint
    {
        public Vector2Int Cell { get; }
        public BuildableDefinition Definition { get; }
        public Reservation Reservation { get; } = new Reservation();

        /// <summary>
        /// From 0 (not started) to 1 (finished).
        /// </summary>
        public float Progress => Mathf.Clamp01(_workedSeconds / Definition.SecondsToBuild);

        public bool IsFinished => _workedSeconds >= Definition.SecondsToBuild;

        private float _workedSeconds;

        public Blueprint(Vector2Int cell, BuildableDefinition definition)
        {
            Assert.IsNotNull(definition, $"{nameof(Blueprint)} requires a definition.");

            Cell = cell;
            Definition = definition;
        }

        public void AddWork(float seconds)
        {
            _workedSeconds += seconds;
        }
    }
}
