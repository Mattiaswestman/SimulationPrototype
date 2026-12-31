using System;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// Tuning values for one need, edited as part of the NPC settings asset.
    /// </summary>
    [Serializable]
    public class NeedSettings
    {
        public NeedType Type => _type;
        public float SecondsToEmpty => _secondsToEmpty;
        public float SeekThreshold => _seekThreshold;
        public float MinStartValue => _minStartValue;
        public float MaxStartValue => _maxStartValue;

        [SerializeField]
        private NeedType _type;

        [Tooltip("Seconds for the need to go from full to empty.")]
        [SerializeField, Min(1f)]
        private float _secondsToEmpty = 180f;

        [Tooltip("Below this value the NPC looks for a way to satisfy the need.")]
        [SerializeField, Range(0f, 1f)]
        private float _seekThreshold = 0.3f;

        [Tooltip("New NPCs start with a random value between the minimum and the maximum, so they don't all act at once.")]
        [SerializeField, Range(0f, 1f)]
        private float _minStartValue = 0.5f;

        [SerializeField, Range(0f, 1f)]
        private float _maxStartValue = 1f;

        public NeedSettings(NeedType type, float secondsToEmpty)
        {
            _type = type;
            _secondsToEmpty = secondsToEmpty;
        }

        public void Validate()
        {
            if (_maxStartValue < _minStartValue)
            {
                _maxStartValue = _minStartValue;
            }
        }
    }
}
