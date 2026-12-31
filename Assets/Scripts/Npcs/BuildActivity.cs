using System;
using Personal.Simulation.Construction;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Runs to the nearest free blueprint and works on it from a cell beside it until it is finished. Can be
    /// interrupted by a need; the progress stays on the blueprint.
    /// </summary>
    public class BuildActivity : INpcActivity
    {
        // More important than wandering, but less than any need that is below its threshold.
        private const float WorkPriority = 0.5f;

        public string Name => "Build";
        public float Priority => _blueprint != null || _buildMap.HasFreeBlueprint(_canReach) ? WorkPriority : 0f;
        public bool IsInterruptible => true;

        private readonly BuildMap _buildMap;
        private readonly NpcBody _body;
        private readonly Predicate<Vector2Int> _canReach;
        private Blueprint _blueprint;

        public BuildActivity(BuildMap buildMap, NpcBody body)
        {
            Assert.IsNotNull(buildMap, $"{nameof(BuildActivity)} requires a build map.");
            Assert.IsNotNull(body, $"{nameof(BuildActivity)} requires a body.");

            _buildMap = buildMap;
            _body = body;
            _canReach = body.CanReach;
        }

        public bool TryStart()
        {
            if (!_body.TryMoveTo(
                cell => _buildMap.CanBuildFrom(cell) && _buildMap.TryGetFreeBlueprintBeside(cell, out _),
                float.PositiveInfinity,
                MovePace.Run,
                out var destination))
            {
                return false;
            }

            _buildMap.TryGetFreeBlueprintBeside(destination, out _blueprint);
            _blueprint.Reservation.TryReserve(this);
            return true;
        }

        public bool Tick(float deltaTime)
        {
            if (!_buildMap.Contains(_blueprint))
            {
                // Cancelled by the player.
                return true;
            }

            if (_body.IsMoving)
            {
                return !_body.Move(deltaTime);
            }

            _blueprint.AddWork(deltaTime);
            if (!_blueprint.IsFinished)
            {
                return false;
            }

            _buildMap.Complete(_blueprint);
            return true;
        }

        public void Stop()
        {
            _blueprint.Reservation.Release(this);
            _blueprint = null;
        }
    }
}
