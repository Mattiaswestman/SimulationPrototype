using Personal.Simulation.Cameras;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Generates and renders the level when the scene starts, spawns the placeholder character, and keeps the
    /// grid for other systems.
    /// </summary>
    public class Level : MonoBehaviour
    {
        public WorldGrid Grid { get; private set; }
        public int Seed { get; private set; }

        [SerializeField]
        private WorldGenerationSettings _generationSettings;

        [SerializeField]
        private WorldRenderer _worldRenderer;

        [SerializeField]
        private PlaceholderCharacter _characterPrefab;

        [SerializeField]
        private CameraFollow _cameraFollow;

        private void Awake()
        {
            Assert.IsNotNull(_generationSettings, $"{nameof(Level)} requires world generation settings.");
            Assert.IsNotNull(_worldRenderer, $"{nameof(Level)} requires a {nameof(WorldRenderer)}.");
            Assert.IsNotNull(_characterPrefab, $"{nameof(Level)} requires a character prefab.");
            Assert.IsNotNull(_cameraFollow, $"{nameof(Level)} requires a {nameof(CameraFollow)}.");
        }

        private void Start()
        {
            Seed = _generationSettings.UseRandomSeed ? new System.Random().Next() : _generationSettings.Seed;
            Debug.Log($"Generating {_generationSettings.Width}x{_generationSettings.Height} level with seed {Seed}.");

            Grid = WorldGenerator.Generate(_generationSettings, Seed);
            _worldRenderer.Render(Grid);

            SpawnCharacter();
        }

        private void SpawnCharacter()
        {
            var centre = new Vector2Int(Grid.Width / 2, Grid.Height / 2);
            if (!Grid.TryFindNearest(TerrainType.Grass, centre, out var spawnCell))
            {
                Debug.LogError("The level has no grass cells. Spawning the character at the map centre.");
                spawnCell = centre;
            }

            var spawnPosition = new Vector3(spawnCell.x + 0.5f, spawnCell.y + 0.5f, 0f);
            var character = Instantiate(_characterPrefab, spawnPosition, Quaternion.identity);

            // Instantiate uses the active scene, which may still be Bootstrap; keep the character in this level's scene.
            SceneManager.MoveGameObjectToScene(character.gameObject, gameObject.scene);
            character.Initialize(Grid);

            _cameraFollow.SetBounds(new Rect(0f, 0f, Grid.Width, Grid.Height));
            _cameraFollow.SetTarget(character.transform);
        }
    }
}
