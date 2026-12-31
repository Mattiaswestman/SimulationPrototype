using System;
using System.Collections.Generic;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Keeps track of which cells hold a blueprint or a structure, at most one per cell, and where the player may
    /// place new blueprints.
    /// </summary>
    public class BuildMap
    {
        public event Action<Blueprint> BlueprintAdded;
        public event Action<Blueprint> BlueprintRemoved;

        private readonly WorldGrid _grid;
        private readonly Dictionary<Vector2Int, Blueprint> _blueprints = new Dictionary<Vector2Int, Blueprint>();
        private readonly HashSet<Vector2Int> _structures = new HashSet<Vector2Int>();

        public BuildMap(WorldGrid grid)
        {
            Assert.IsNotNull(grid, $"{nameof(BuildMap)} requires a grid.");
            _grid = grid;
        }

        /// <summary>
        /// True if the cell is free grass.
        /// </summary>
        public bool CanPlace(Vector2Int cell)
        {
            return _grid.IsInBounds(cell.x, cell.y)
                && _grid.Get(cell.x, cell.y) == TerrainType.Grass
                && !IsOccupied(cell);
        }

        /// <summary>
        /// Adds a blueprint. Returns false if it can't be placed in the cell.
        /// </summary>
        public bool TryPlace(Vector2Int cell, BuildableDefinition definition)
        {
            if (!CanPlace(cell))
            {
                return false;
            }

            var blueprint = new Blueprint(cell, definition);
            _blueprints.Add(cell, blueprint);
            BlueprintAdded?.Invoke(blueprint);
            return true;
        }

        /// <summary>
        /// Removes the blueprint in the cell. Returns false if there is none.
        /// </summary>
        public bool TryCancel(Vector2Int cell)
        {
            if (!_blueprints.Remove(cell, out var blueprint))
            {
                return false;
            }

            BlueprintRemoved?.Invoke(blueprint);
            return true;
        }

        /// <summary>
        /// Marks the cell as holding something that is already built, such as a bed.
        /// </summary>
        public void AddStructure(Vector2Int cell)
        {
            if (IsOccupied(cell))
            {
                throw new InvalidOperationException($"There is already something at {cell}.");
            }

            _structures.Add(cell);
        }

        private bool IsOccupied(Vector2Int cell)
        {
            return _blueprints.ContainsKey(cell) || _structures.Contains(cell);
        }
    }
}
