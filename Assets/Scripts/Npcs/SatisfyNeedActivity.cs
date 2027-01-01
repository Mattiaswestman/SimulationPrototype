using System;
using Personal.Simulation.Enums;
using Personal.Simulation.Needs;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Runs to the nearest free source of a need, such as food or a bed, and uses it until the need is full. A source
    /// that is consumed on use is then removed.
    /// </summary>
    public class SatisfyNeedActivity : INpcActivity
    {
        private const float BasePriority = 1f;

        public string Name => $"Satisfy {_need.Type}";

        /// <summary>
        /// 0 until the need drops below its threshold, then from 1 up to 2 when it is empty. Also 0 while there is
        /// no free source that can be reached.
        /// </summary>
        public float Priority => _need.IsBelowThreshold && _sources.HasFree(_need.Type, _canReach)
            ? BasePriority + 1f - _need.Value / _need.SeekThreshold
            : 0f;

        public bool IsInterruptible => false;

        private readonly Need _need;
        private readonly NeedSourceRegistry _sources;
        private readonly NpcBody _body;
        private readonly Predicate<Vector2Int> _canReach;
        private NeedSource _source;

        public SatisfyNeedActivity(Need need, NeedSourceRegistry sources, NpcBody body)
        {
            Assert.IsNotNull(need, $"{nameof(SatisfyNeedActivity)} requires a need.");
            Assert.IsNotNull(sources, $"{nameof(SatisfyNeedActivity)} requires a source registry.");
            Assert.IsNotNull(body, $"{nameof(SatisfyNeedActivity)} requires a body.");

            _need = need;
            _sources = sources;
            _body = body;
            _canReach = body.CanReach;
        }

        public bool TryStart()
        {
            if (!_body.TryMoveTo(cell => _sources.TryGetFree(cell, _need.Type, out _), float.PositiveInfinity, MovePace.Run, out var destination))
            {
                return false;
            }

            _sources.TryGetFree(destination, _need.Type, out _source);
            _source.Reservation.TryReserve(this);
            return true;
        }

        public bool Tick(float deltaTime)
        {
            if (_body.IsMoving)
            {
                // If the way is blocked, end here and let the brain look for another way or something else to do.
                return !_body.Move(deltaTime);
            }

            _need.Restore(_source.RestorePerSecond * deltaTime);
            if (!_need.IsFull)
            {
                return false;
            }

            if (_source.IsConsumedOnUse)
            {
                _sources.Remove(_source);
            }
            return true;
        }

        public void Stop()
        {
            _source.Reservation.Release(this);
            _source = null;
        }
    }
}
