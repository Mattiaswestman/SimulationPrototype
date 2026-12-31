using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Something the player wants built in a cell.
    /// </summary>
    public class Blueprint
    {
        public Vector2Int Cell { get; }
        public BuildableDefinition Definition { get; }

        public Blueprint(Vector2Int cell, BuildableDefinition definition)
        {
            Assert.IsNotNull(definition, $"{nameof(Blueprint)} requires a definition.");

            Cell = cell;
            Definition = definition;
        }
    }
}
