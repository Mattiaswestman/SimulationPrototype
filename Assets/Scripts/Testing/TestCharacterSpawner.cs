using Personal.Simulation.Cameras;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

namespace Personal.Simulation.Testing
{
    /// <summary>
    /// Spawns a WASD-controlled test character once the level is generated, and makes the camera follow it instead
    /// of panning. Editor only: turn it on with Tools > Simulation > Spawn Test Character before entering Play Mode.
    /// </summary>
    public class TestCharacterSpawner : MonoBehaviour
    {
        public const string EnabledPrefKey = "Personal.Simulation.SpawnTestCharacter";

        [SerializeField]
        private Level _level;

        [SerializeField]
        private PlaceholderCharacter _characterPrefab;

        [SerializeField]
        private CameraPan _cameraPan;

        [SerializeField]
        private CameraFollow _cameraFollow;

        private static bool IsSpawningEnabled
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(EnabledPrefKey, false);
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(TestCharacterSpawner)} requires a {nameof(Level)}.");
            Assert.IsNotNull(_characterPrefab, $"{nameof(TestCharacterSpawner)} requires a character prefab.");
            Assert.IsNotNull(_cameraPan, $"{nameof(TestCharacterSpawner)} requires a {nameof(CameraPan)}.");
            Assert.IsNotNull(_cameraFollow, $"{nameof(TestCharacterSpawner)} requires a {nameof(CameraFollow)}.");
        }

        private void OnEnable()
        {
            _level.Generated += OnLevelGenerated;
        }

        private void OnDisable()
        {
            _level.Generated -= OnLevelGenerated;
        }

        private void OnLevelGenerated()
        {
            if (IsSpawningEnabled)
            {
                SpawnCharacter();
            }
        }

        private void SpawnCharacter()
        {
            var grid = _level.Grid;
            var centre = new Vector2Int(grid.Width / 2, grid.Height / 2);
            if (!grid.TryFindNearest(TerrainType.Grass, centre, out var spawnCell))
            {
                Debug.LogError("The level has no grass cells. Spawning the character at the map centre.");
                spawnCell = centre;
            }

            var spawnPosition = new Vector3(spawnCell.x + 0.5f, spawnCell.y + 0.5f, 0f);
            var character = Instantiate(_characterPrefab, spawnPosition, Quaternion.identity);

            // Instantiate uses the active scene, which may still be Bootstrap; keep the character in this level's scene.
            SceneManager.MoveGameObjectToScene(character.gameObject, gameObject.scene);
            character.Initialize(grid);

            _cameraPan.enabled = false;
            _cameraFollow.SetBounds(_level.Bounds);
            _cameraFollow.SetTarget(character.transform);
        }
    }
}
