using Personal.Simulation.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    /// <summary>
    /// Creates buildable definitions for tests. Destroy them when the test is done.
    /// </summary>
    public static class TestBuildables
    {
        public static BuildableDefinition Create(float secondsToBuild, bool blocksMovement)
        {
            var definition = ScriptableObject.CreateInstance<BuildableDefinition>();
            var serialized = new SerializedObject(definition);
            serialized.FindProperty("_secondsToBuild").floatValue = secondsToBuild;
            serialized.FindProperty("_blocksMovement").boolValue = blocksMovement;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }
    }
}
