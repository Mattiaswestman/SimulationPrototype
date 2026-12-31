using UnityEngine;

namespace Personal.Simulation.ScriptableObjects
{
    /// <summary>
    /// Something the player can build, one cell in size.
    /// </summary>
    [CreateAssetMenu(fileName = "BuildableDefinition", menuName = "ScriptableObjects/Simulation/Buildable Definition", order = 2)]
    public class BuildableDefinition : ScriptableObject
    {
        public GameObject Prefab => _prefab;
        public float SecondsToBuild => _secondsToBuild;
        public bool BlocksMovement => _blocksMovement;

        [Tooltip("What is placed in the level when building is finished. Its sprite is also used for the blueprint.")]
        [SerializeField]
        private GameObject _prefab;

        [Tooltip("Seconds of work it takes one NPC to build this.")]
        [SerializeField, Min(0.1f)]
        private float _secondsToBuild = 3f;

        [Tooltip("True if characters can't walk through this once it is built.")]
        [SerializeField]
        private bool _blocksMovement;
    }
}
