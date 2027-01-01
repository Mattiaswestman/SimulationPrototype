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
    /// place new blueprints. Structures that block movement also block their cell in the grid.
    /// </summary>
    public class BuildMap
    {
        public event Action<Blueprint> BlueprintAdded;
        public event Action<Blueprint> BlueprintRemoved;

        /// <summary>
        /// Raised when a blueprint is finished, after it has been removed.
        /// </summary>
        public event Action<Blueprint> BlueprintCompleted;

        // Straight neighbours first, so that NPCs don't build across a corner when they don't have to.
        private static readonly Vector2Int[] Neighbours =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1),
        };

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

        /// <summary>
        /// Frees a cell whose structure is gone, such as eaten food.
        /// </summary>
        public void RemoveStructure(Vector2Int cell)
        {
            if (!_structures.Remove(cell))
            {
                throw new InvalidOperationException($"There is no structure at {cell}.");
            }
        }

        /// <summary>
        /// True if the blueprint is still waiting to be finished, so neither completed nor cancelled.
        /// </summary>
        public bool Contains(Blueprint blueprint)
        {
            return _blueprints.TryGetValue(blueprint.Cell, out var current) && current == blueprint;
        }

        /// <summary>
        /// True if any blueprint has no builder and can be built from a cell that can be reached. Check this before
        /// searching for a path to one, to avoid searching the whole map for nothing.
        /// </summary>
        public bool HasFreeBlueprint(Predicate<Vector2Int> canReach)
        {
            foreach (Blueprint blueprint in _blueprints.Values)
            {
                if (blueprint.Reservation.IsFree && CanReachBlueprint(blueprint, canReach))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets a blueprint without a builder in one of the eight cells around <paramref name="cell"/>.
        /// </summary>
        public bool TryGetFreeBlueprintBeside(Vector2Int cell, out Blueprint blueprint)
        {
            foreach (Vector2Int offset in Neighbours)
            {
                if (_blueprints.TryGetValue(cell + offset, out blueprint) && blueprint.Reservation.IsFree)
                {
                    return true;
                }
            }

            blueprint = null;
            return false;
        }

        /// <summary>
        /// True if a builder can stand in the cell without being in the way of something that will block it.
        /// </summary>
        public bool CanBuildFrom(Vector2Int cell)
        {
            bool willBeBlocked = _blueprints.TryGetValue(cell, out var blueprint) && blueprint.Definition.BlocksMovement;
            return _grid.IsWalkable(cell.x, cell.y) && !willBeBlocked;
        }

        /// <summary>
        /// Turns the blueprint into a structure.
        /// </summary>
        public void Complete(Blueprint blueprint)
        {
            if (!Contains(blueprint))
            {
                throw new InvalidOperationException($"The blueprint at {blueprint.Cell} is not on the map.");
            }

            _blueprints.Remove(blueprint.Cell);
            AddStructure(blueprint.Cell);
            if (blueprint.Definition.BlocksMovement)
            {
                _grid.SetBlocked(blueprint.Cell.x, blueprint.Cell.y, true);
            }

            BlueprintRemoved?.Invoke(blueprint);
            BlueprintCompleted?.Invoke(blueprint);
        }

        private bool CanReachBlueprint(Blueprint blueprint, Predicate<Vector2Int> canReach)
        {
            foreach (Vector2Int offset in Neighbours)
            {
                Vector2Int cell = blueprint.Cell + offset;
                if (CanBuildFrom(cell) && canReach(cell))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsOccupied(Vector2Int cell)
        {
            return _blueprints.ContainsKey(cell) || _structures.Contains(cell);
        }
    }
}
