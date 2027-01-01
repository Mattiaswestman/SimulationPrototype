using Personal.Simulation.Needs;
using UnityEngine;

namespace Personal.Simulation.ScriptableObjects
{
    [CreateAssetMenu(fileName = "WorldGenerationSettings", menuName = "ScriptableObjects/Simulation/World Generation Settings", order = 0)]
    public class WorldGenerationSettings : ScriptableObject
    {
        public int Width => _width;
        public int Height => _height;
        public float NoiseScale => _noiseScale;
        public float WaterLevel => _waterLevel;
        public float MountainLevel => _mountainLevel;
        public int Seed => _seed;
        public bool UseRandomSeed => _useRandomSeed;
        public NeedSourceView FoodPrefab => _foodPrefab;
        public float FoodPer10000Cells => _foodPer10000Cells;

        [Header("Size")]
        [SerializeField, Min(1)]
        private int _width = 100;

        [SerializeField, Min(1)]
        private int _height = 100;

        [Header("Noise")]
        [Tooltip("Lower values give larger, smoother features.")]
        [SerializeField, Min(0.001f)]
        private float _noiseScale = 0.08f;

        [Tooltip("Cells with noise below this value become water.")]
        [SerializeField, Range(0f, 1f)]
        private float _waterLevel = 0.35f;

        [Tooltip("Cells with noise at or above this value become mountain.")]
        [SerializeField, Range(0f, 1f)]
        private float _mountainLevel = 0.7f;

        [Header("Food")]
        [SerializeField]
        private NeedSourceView _foodPrefab;

        [Tooltip("Food sources per 10 000 cells (a 100x100 area), so the amount grows with the size of the map.")]
        [SerializeField, Min(0f)]
        private float _foodPer10000Cells = 20f;

        [Header("Seed")]
        [SerializeField]
        private int _seed;

        [SerializeField]
        private bool _useRandomSeed = true;

        private void OnValidate()
        {
            if (_mountainLevel < _waterLevel)
            {
                _mountainLevel = _waterLevel;
            }
        }
    }
}
