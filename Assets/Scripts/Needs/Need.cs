using System;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// How satisfied one need of a character is, from 1 (fully satisfied) to 0 (empty). It drains over time.
    /// </summary>
    public class Need
    {
        public NeedType Type { get; }
        public float Value { get; private set; }
        public float SeekThreshold { get; }

        /// <summary>
        /// True when the need is low enough that the character should look for a way to satisfy it.
        /// </summary>
        public bool IsBelowThreshold => Value < SeekThreshold;

        public bool IsFull => Value >= 1f;

        private readonly float _drainPerSecond;

        public Need(NeedType type, float secondsToEmpty, float seekThreshold, float startValue)
        {
            if (secondsToEmpty <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(secondsToEmpty), secondsToEmpty, "Seconds to empty must be greater than zero.");
            }

            Type = type;
            SeekThreshold = seekThreshold;
            Value = Mathf.Clamp01(startValue);
            _drainPerSecond = 1f / secondsToEmpty;
        }

        public void Drain(float deltaTime)
        {
            Value = Mathf.Clamp01(Value - _drainPerSecond * deltaTime);
        }

        public void Restore(float amount)
        {
            Value = Mathf.Clamp01(Value + amount);
        }
    }
}
