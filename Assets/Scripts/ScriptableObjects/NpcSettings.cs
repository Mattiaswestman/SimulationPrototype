using System.Collections.Generic;
using Personal.Simulation.Enums;
using Personal.Simulation.Needs;
using UnityEngine;
using UnityEngine.Serialization;

namespace Personal.Simulation.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NpcSettings", menuName = "ScriptableObjects/Simulation/NPC Settings", order = 1)]
    public class NpcSettings : ScriptableObject
    {
        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float WaterSpeedMultiplier => _waterSpeedMultiplier;
        public int WanderRadius => _wanderRadius;
        public IReadOnlyList<NeedSettings> Needs => _needs;

        [Header("Movement")]
        [Tooltip("Speed on grass while wandering, in cells per second.")]
        [FormerlySerializedAs("_moveSpeed")]
        [SerializeField, Min(0.1f)]
        private float _walkSpeed = 1f;

        [Tooltip("Speed on grass on the way to satisfy a need, in cells per second.")]
        [SerializeField, Min(0.1f)]
        private float _runSpeed = 3f;

        // Above zero, because pathfinding can't put a cost on water that stops the NPC completely.
        [SerializeField, Range(0.1f, 1f)]
        private float _waterSpeedMultiplier = 0.5f;

        [Tooltip("How far an NPC wanders at a time, in cells.")]
        [SerializeField, Min(1)]
        private int _wanderRadius = 8;

        [Header("Needs")]
        [Tooltip("One entry per need type.")]
        [SerializeField]
        private List<NeedSettings> _needs = new List<NeedSettings>
        {
            new NeedSettings(NeedType.Hunger, 180f),
            new NeedSettings(NeedType.Energy, 300f),
        };

        private void OnValidate()
        {
            var types = new HashSet<NeedType>();
            foreach (NeedSettings need in _needs)
            {
                need.Validate();
                if (!types.Add(need.Type))
                {
                    Debug.LogWarning($"{name}: There is more than one entry for the need '{need.Type}'.", this);
                }
            }
        }
    }
}
