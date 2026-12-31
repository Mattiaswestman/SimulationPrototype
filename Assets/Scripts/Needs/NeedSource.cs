using System;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// Something in the world that satisfies a need, such as food or a bed. It serves one user at a time, who
    /// reserves it before walking there. It never runs out.
    /// </summary>
    public class NeedSource
    {
        public Vector2Int Cell { get; }
        public NeedType Type { get; }

        /// <summary>
        /// How much of the need is restored per second of use, where 1 is a full need.
        /// </summary>
        public float RestorePerSecond { get; }

        public Reservation Reservation { get; } = new Reservation();

        public NeedSource(Vector2Int cell, NeedType type, float restorePerSecond)
        {
            if (restorePerSecond <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(restorePerSecond), restorePerSecond, "Restore rate must be greater than zero.");
            }

            Cell = cell;
            Type = type;
            RestorePerSecond = restorePerSecond;
        }
    }
}
