using System;
using Personal.Simulation.Cameras;
using Personal.Simulation.Construction;
using Personal.Simulation.Data;
using Personal.Simulation.Needs;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Generates and renders the level when the scene starts, and keeps what other systems share: the grid, the
    /// build map and the need sources.
    /// </summary>
    public class Level : MonoBehaviour
    {
        /// <summary>
        /// Raised once the grid is generated and rendered and the camera is ready.
        /// </summary>
        public event Action Generated;

        public WorldGrid Grid { get; private set; }
        public BuildMap BuildMap { get; private set; }
        public NeedSourceRegistry NeedSources { get; private set; }
        public int Seed { get; private set; }
        public Rect Bounds => new Rect(0f, 0f, Grid.Width, Grid.Height);

        [SerializeField]
        private WorldGenerationSettings _generationSettings;

        [SerializeField]
        private WorldRenderer _worldRenderer;

        [SerializeField]
        private CameraPan _cameraPan;

        private void Awake()
        {
            Assert.IsNotNull(_generationSettings, $"{nameof(Level)} requires world generation settings.");
            Assert.IsNotNull(_worldRenderer, $"{nameof(Level)} requires a {nameof(WorldRenderer)}.");
            Assert.IsNotNull(_cameraPan, $"{nameof(Level)} requires a {nameof(CameraPan)}.");
        }

        private void Start()
        {
            Seed = _generationSettings.UseRandomSeed ? new System.Random().Next() : _generationSettings.Seed;
            Debug.Log($"Generating {_generationSettings.Width}x{_generationSettings.Height} level with seed {Seed}.");

            Grid = WorldGenerator.Generate(_generationSettings, Seed);
            BuildMap = new BuildMap(Grid);
            NeedSources = new NeedSourceRegistry();
            _worldRenderer.Render(Grid);

            _cameraPan.Initialize(Bounds);
            Generated?.Invoke();
        }
    }
}
