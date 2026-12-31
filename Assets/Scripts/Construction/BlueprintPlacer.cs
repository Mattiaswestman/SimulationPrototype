using System.Collections.Generic;
using Personal.Simulation.Controls;
using Personal.Simulation.Game;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Lets the player place and cancel blueprints with the number keys and the mouse.
    /// </summary>
    public class BlueprintPlacer : MonoBehaviour
    {
        private const int MaxNumberKeys = 9;
        private const int LeftButton = 0;
        private const int RightButton = 1;

        // Above everything in the level.
        private const int PreviewSortingOrder = 100;

        private static readonly Color BlockedColor = new Color(1f, 0f, 0f, 0.5f);

        [SerializeField]
        private Level _level;

        [SerializeField]
        private Camera _camera;

        [Tooltip("The first one is selected with key 1, the second with key 2, and so on.")]
        [SerializeField]
        private List<BuildableDefinition> _buildables = new List<BuildableDefinition>();

        [Tooltip("How visible the preview under the mouse is.")]
        [SerializeField, Range(0.05f, 1f)]
        private float _previewAlpha = 0.7f;

        private readonly BuildSelection _selection = new BuildSelection();
        private readonly List<Vector2Int> _dragCells = new List<Vector2Int>();
        private SpriteRenderer _preview;
        private Vector2Int? _lastDragCell;

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(BlueprintPlacer)} requires a {nameof(Level)}.");
            Assert.IsNotNull(_camera, $"{nameof(BlueprintPlacer)} requires a camera.");
            foreach (BuildableDefinition buildable in _buildables)
            {
                Assert.IsNotNull(buildable, $"{nameof(BlueprintPlacer)} has an empty entry in its buildables.");
                Assert.IsNotNull(buildable.Prefab, $"Buildable '{buildable.name}' requires a prefab.");
            }

            _preview = BlueprintVisual.Create("Blueprint Preview", transform);
            _preview.enabled = false;
        }

        // Late, so that the camera has already moved this frame and the preview stays under the mouse while panning.
        private void LateUpdate()
        {
            if (_level.BuildMap == null)
            {
                return;
            }

            Vector2Int? mouseCell = null;
            if (MouseInput.TryGetCell(_camera, out var cell))
            {
                mouseCell = cell;
            }

            ReadSelectionKeys();

            if (Input.GetMouseButtonDown(RightButton))
            {
                DeselectOrCancel(mouseCell);
            }

            Drag(Input.GetMouseButton(LeftButton) ? mouseCell : null);
            UpdatePreview(mouseCell);
        }

        private void ReadSelectionKeys()
        {
            int keyCount = Mathf.Min(_buildables.Count, MaxNumberKeys);
            for (int i = 0; i < keyCount; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                {
                    _selection.Toggle(_buildables[i]);
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _selection.Clear();
            }
        }

        private void DeselectOrCancel(Vector2Int? mouseCell)
        {
            if (_selection.HasSelection)
            {
                _selection.Clear();
            }
            else if (mouseCell.HasValue)
            {
                _level.BuildMap.TryCancel(mouseCell.Value);
            }
        }

        /// <summary>
        /// Places blueprints from the previous drag cell to this one. Pass null when the player isn't dragging.
        /// </summary>
        private void Drag(Vector2Int? cell)
        {
            if (!_selection.HasSelection || !cell.HasValue)
            {
                _lastDragCell = null;
                return;
            }

            if (cell == _lastDragCell)
            {
                return;
            }

            // The mouse can skip cells between two frames, so fill in the line between them.
            GridLine.GetCells(_lastDragCell ?? cell.Value, cell.Value, _dragCells);
            foreach (Vector2Int dragCell in _dragCells)
            {
                _level.BuildMap.TryPlace(dragCell, _selection.Current);
            }
            _lastDragCell = cell;
        }

        private void UpdatePreview(Vector2Int? mouseCell)
        {
            _preview.enabled = _selection.HasSelection && mouseCell.HasValue;
            if (!_preview.enabled)
            {
                return;
            }

            BlueprintVisual.Show(_preview, _selection.Current, mouseCell.Value, _previewAlpha);
            _preview.sortingOrder = PreviewSortingOrder;

            if (!_level.BuildMap.CanPlace(mouseCell.Value))
            {
                // Fills the whole cell, so it can't be mistaken for a buildable that is itself red.
                _preview.color = BlockedColor;
                _preview.transform.localScale = Vector3.one;
            }
        }
    }
}
