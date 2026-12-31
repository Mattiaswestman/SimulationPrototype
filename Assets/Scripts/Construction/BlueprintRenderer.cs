using System.Collections.Generic;
using Personal.Simulation.Game;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Draws the blueprints in the level's <see cref="BuildMap"/>.
    /// </summary>
    public class BlueprintRenderer : MonoBehaviour
    {
        [SerializeField]
        private Level _level;

        [Tooltip("How visible a blueprint is, where 1 looks the same as the finished structure.")]
        [SerializeField, Range(0.05f, 1f)]
        private float _alpha = 0.4f;

        private readonly Dictionary<Blueprint, SpriteRenderer> _visuals = new Dictionary<Blueprint, SpriteRenderer>();
        private BuildMap _buildMap;

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(BlueprintRenderer)} requires a {nameof(Level)}.");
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
            _buildMap.BlueprintAdded += OnBlueprintAdded;
            _buildMap.BlueprintRemoved += OnBlueprintRemoved;
        }

        private void Unsubscribe()
        {
            if (_buildMap == null)
            {
                return;
            }

            _buildMap.BlueprintAdded -= OnBlueprintAdded;
            _buildMap.BlueprintRemoved -= OnBlueprintRemoved;
            _buildMap = null;
        }

        private void OnBlueprintAdded(Blueprint blueprint)
        {
            SpriteRenderer visual = BlueprintVisual.Create($"Blueprint {blueprint.Definition.name}", transform);
            BlueprintVisual.Show(visual, blueprint.Definition, blueprint.Cell, _alpha);
            _visuals.Add(blueprint, visual);
        }

        private void OnBlueprintRemoved(Blueprint blueprint)
        {
            if (_visuals.Remove(blueprint, out var visual))
            {
                Destroy(visual.gameObject);
            }
        }
    }
}
