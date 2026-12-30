using Personal.Simulation.Data;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Generates and renders the level when the scene starts, and keeps the grid for other systems.
    /// </summary>
    public class Level : MonoBehaviour
    {
        public WorldGrid Grid { get; private set; }
        public int Seed { get; private set; }

        [SerializeField]
        private WorldGenerationSettings _generationSettings;

        [SerializeField]
        private WorldRenderer _worldRenderer;

        private void Awake()
        {
            Assert.IsNotNull(_generationSettings, $"{nameof(Level)} requires world generation settings.");
            Assert.IsNotNull(_worldRenderer, $"{nameof(Level)} requires a {nameof(WorldRenderer)}.");
        }

        private void Start()
        {
            Seed = _generationSettings.UseRandomSeed ? new System.Random().Next() : _generationSettings.Seed;
            Debug.Log($"Generating {_generationSettings.Width}x{_generationSettings.Height} level with seed {Seed}.");

            Grid = WorldGenerator.Generate(_generationSettings, Seed);
            _worldRenderer.Render(Grid);
        }
    }
}
