using System;
using System.Collections.Generic;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Where an NPC is and the path it is following. Shared by all of the NPC's activities.
    /// </summary>
    public class NpcBody
    {
        public Vector2 Position { get; private set; }
        public Vector2Int Cell => Vector2Int.FloorToInt(Position);
        public bool IsMoving => _nextIndex < _path.Count;

        private readonly GridPathfinder _pathfinder;
        private readonly CharacterMovement _walk;
        private readonly CharacterMovement _run;
        private List<Vector2Int> _path = new List<Vector2Int>();
        private List<Vector2Int> _searchPath = new List<Vector2Int>();
        private int _nextIndex;
        private MovePace _pace;

        /// <param name="pathfinder">Can be shared between NPCs.</param>
        public NpcBody(WorldGrid grid, GridPathfinder pathfinder, float walkSpeed, float runSpeed, float waterSpeedMultiplier, Vector2Int startCell)
        {
            Assert.IsNotNull(pathfinder, $"{nameof(NpcBody)} requires a pathfinder.");

            _pathfinder = pathfinder;
            // Paths never lead into obstacles, so the size used for collision checks doesn't matter.
            _walk = new CharacterMovement(grid, walkSpeed, waterSpeedMultiplier, 0f);
            _run = new CharacterMovement(grid, runSpeed, waterSpeedMultiplier, 0f);
            Position = GetCentre(startCell);
        }

        /// <summary>
        /// Starts moving to the centre of the goal cell that is quickest to reach. Returns false and keeps the
        /// current path and pace if there is none.
        /// </summary>
        public bool TryMoveTo(Predicate<Vector2Int> isGoal, float maxCost, MovePace pace, out Vector2Int destination)
        {
            if (!_pathfinder.TryFindPath(Cell, isGoal, maxCost, _searchPath))
            {
                destination = default;
                return false;
            }

            if (_searchPath.Count == 0)
            {
                // Already in the goal cell, but maybe not at its centre.
                _searchPath.Add(Cell);
            }

            (_path, _searchPath) = (_searchPath, _path);
            _nextIndex = 0;
            _pace = pace;
            destination = _path[_path.Count - 1];
            return true;
        }

        /// <summary>
        /// True if there is a way from where the NPC is now to the cell.
        /// </summary>
        public bool CanReach(Vector2Int cell)
        {
            return _pathfinder.CanReach(Cell, cell);
        }

        public void StopMoving()
        {
            _path.Clear();
            _nextIndex = 0;
        }

        /// <summary>
        /// Continues along the path. Returns false and stops moving if the way has become blocked since the path was
        /// found.
        /// </summary>
        public bool Move(float deltaTime)
        {
            if (!IsMoving)
            {
                return true;
            }

            Vector2Int nextCell = _path[_nextIndex];
            if (Cell != nextCell && !_pathfinder.CanStep(Cell, nextCell))
            {
                StopMoving();
                return false;
            }

            Vector2 target = GetCentre(nextCell);
            CharacterMovement movement = _pace == MovePace.Run ? _run : _walk;
            Position = movement.StepTowards(Position, target, deltaTime);
            if (Position == target)
            {
                // Vector2 equality is approximate, so remove the last bit of difference.
                Position = target;
                _nextIndex++;
            }
            return true;
        }

        private static Vector2 GetCentre(Vector2Int cell)
        {
            return new Vector2(cell.x + 0.5f, cell.y + 0.5f);
        }
    }
}
