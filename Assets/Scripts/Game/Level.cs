using System;
using System.Collections.Generic;
using Personal.Simulation.Cameras;
using Personal.Simulation.Construction;
using Personal.Simulation.Data;
using Personal.Simulation.Needs;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Generates and renders the level when the scene starts, and keeps what other systems share: the grid, the
    /// build map and the need sources. Food is generated with the level and removed once eaten.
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

        [SerializeField, FormerlySerializedAs("_cameraPan")]
        private CameraController _cameraController;

        private readonly Dictionary<Vector2Int, GameObject> _food = new Dictionary<Vector2Int, GameObject>();

        private void Awake()
        {
            Assert.IsNotNull(_generationSettings, $"{nameof(Level)} requires world generation settings.");
            Assert.IsNotNull(_worldRenderer, $"{nameof(Level)} requires a {nameof(WorldRenderer)}.");
            Assert.IsNotNull(_cameraController, $"{nameof(Level)} requires a {nameof(CameraController)}.");
            Assert.IsNotNull(_generationSettings.FoodPrefab, "World generation settings require a food prefab.");
        }

        private void Start()
        {
            Seed = _generationSettings.UseRandomSeed ? new System.Random().Next() : _generationSettings.Seed;
            Debug.Log($"Generating {_generationSettings.Width}x{_generationSettings.Height} level with seed {Seed}.");

            Grid = WorldGenerator.Generate(_generationSettings, Seed);
            BuildMap = new BuildMap(Grid);
            NeedSources = new NeedSourceRegistry();
            NeedSources.Removed += OnNeedSourceRemoved;
            _worldRenderer.Render(Grid);
            SpawnFood();

            _cameraController.Initialize(Bounds);
            Generated?.Invoke();
        }

        private void SpawnFood()
        {
            int count = WorldGenerator.GetFoodCount(Grid.Width, Grid.Height, _generationSettings.FoodPer10000Cells);
            foreach (Vector2Int cell in WorldGenerator.GenerateFoodCells(Grid, count, Seed))
            {
                var position = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);

                // As children of this object, they end up in the level's scene even if another scene is active.
                NeedSourceView view = Instantiate(_generationSettings.FoodPrefab, position, Quaternion.identity, transform);
                NeedSources.Add(view.CreateSource(cell));
                BuildMap.AddStructure(cell);
                _food.Add(cell, view.gameObject);
            }
        }

        private void OnNeedSourceRemoved(NeedSource source)
        {
            if (_food.Remove(source.Cell, out var food))
            {
                Destroy(food);
                BuildMap.RemoveStructure(source.Cell);
            }
        }
    }
}
