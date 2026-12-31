using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Places the real structure in the level when a blueprint is completed.
    /// </summary>
    public class StructureBuilder : MonoBehaviour
    {
        [SerializeField]
        private Level _level;

        private BuildMap _buildMap;

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(StructureBuilder)} requires a {nameof(Level)}.");
            _level.Generated += OnLevelGenerated;
        }

        private void OnDestroy()
        {
            _level.Generated -= OnLevelGenerated;
            Unsubscribe();
        }

        private void OnLevelGenerated()
        {
            Unsubscribe();
            _buildMap = _level.BuildMap;
            _buildMap.BlueprintCompleted += OnBlueprintCompleted;
        }

        private void Unsubscribe()
        {
            if (_buildMap != null)
            {
                _buildMap.BlueprintCompleted -= OnBlueprintCompleted;
                _buildMap = null;
            }
        }

        private void OnBlueprintCompleted(Blueprint blueprint)
        {
            Vector2Int cell = blueprint.Cell;
            var position = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);
            GameObject structure = Instantiate(blueprint.Definition.Prefab, position, Quaternion.identity, transform);

            if (structure.TryGetComponent(out NeedSourceView sourceView))
            {
                _level.NeedSources.Add(sourceView.CreateSource(cell));
            }
        }
    }
}
