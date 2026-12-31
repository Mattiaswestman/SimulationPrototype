using Personal.Simulation.ScriptableObjects;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// What the player has selected to build, if anything.
    /// </summary>
    public class BuildSelection
    {
        /// <summary>
        /// Null if nothing is selected.
        /// </summary>
        public BuildableDefinition Current { get; private set; }

        public bool HasSelection => Current != null;

        /// <summary>
        /// Selects the buildable, replacing any other. Deselects it if it was already selected.
        /// </summary>
        public void Toggle(BuildableDefinition definition)
        {
            Assert.IsNotNull(definition, "Cannot select a null buildable.");
            Current = Current == definition ? null : definition;
        }

        public void Clear()
        {
            Current = null;
        }
    }
}
