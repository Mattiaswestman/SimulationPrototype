using Personal.Simulation.Enums;
using Personal.Simulation.Needs;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Runs to the nearest free source of a need, such as food or a bed, and uses it until the need is full.
    /// </summary>
    public class SatisfyNeedActivity : INpcActivity
    {
        private const float BasePriority = 1f;

        public string Name => $"Satisfy {_need.Type}";

        /// <summary>
        /// 0 until the need drops below its threshold, then from 1 up to 2 when it is empty.
        /// </summary>
        public float Priority => _need.IsBelowThreshold ? BasePriority + 1f - _need.Value / _need.SeekThreshold : 0f;

        public bool IsInterruptible => false;

        private readonly Need _need;
        private readonly NeedSourceRegistry _sources;
        private readonly NpcBody _body;
        private NeedSource _source;

        public SatisfyNeedActivity(Need need, NeedSourceRegistry sources, NpcBody body)
        {
            Assert.IsNotNull(need, $"{nameof(SatisfyNeedActivity)} requires a need.");
            Assert.IsNotNull(sources, $"{nameof(SatisfyNeedActivity)} requires a source registry.");
            Assert.IsNotNull(body, $"{nameof(SatisfyNeedActivity)} requires a body.");

            _need = need;
            _sources = sources;
            _body = body;
        }

        public bool TryStart()
        {
            // Checked first because a search without any goal would cover the whole map.
            if (!_sources.HasFree(_need.Type))
            {
                return false;
            }

            if (!_body.TryMoveTo(cell => _sources.TryGetFree(cell, _need.Type, out _), float.PositiveInfinity, MovePace.Run, out var destination))
            {
                return false;
            }

            _sources.TryGetFree(destination, _need.Type, out _source);
            _source.TryReserve(this);
            return true;
        }

        public bool Tick(float deltaTime)
        {
            if (_body.IsMoving)
            {
                _body.Move(deltaTime);
                return false;
            }

            _need.Restore(_source.RestorePerSecond * deltaTime);
            return _need.IsFull;
        }

        public void Stop()
        {
            _source.Release(this);
            _source = null;
        }
    }
}
