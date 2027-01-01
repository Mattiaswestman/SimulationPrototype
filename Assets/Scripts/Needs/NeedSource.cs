using System;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// Something in the world that satisfies a need, such as food or a bed. It serves one user at a time, who
    /// reserves it before walking there. Some, such as food, are gone after being used.
    /// </summary>
    public class NeedSource
    {
        public Vector2Int Cell { get; }
        public NeedType Type { get; }

        /// <summary>
        /// How much of the need is restored per second of use, where 1 is a full need.
        /// </summary>
        public float RestorePerSecond { get; }

        /// <summary>
        /// True if the source is removed from the level once it has filled a need.
        /// </summary>
        public bool IsConsumedOnUse { get; }

        public Reservation Reservation { get; } = new Reservation();

        public NeedSource(Vector2Int cell, NeedType type, float restorePerSecond, bool isConsumedOnUse = false)
        {
            if (restorePerSecond <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(restorePerSecond), restorePerSecond, "Restore rate must be greater than zero.");
            }

            Cell = cell;
            Type = type;
            RestorePerSecond = restorePerSecond;
            IsConsumedOnUse = isConsumedOnUse;
        }
    }
}
