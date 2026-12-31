using System;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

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

        public bool IsFree => _user == null;

        private object _user;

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

        /// <summary>
        /// Reserves the source for <paramref name="user"/>. Returns false if it is already reserved.
        /// </summary>
        public bool TryReserve(object user)
        {
            Assert.IsNotNull(user, "A source can only be reserved for a user.");

            if (!IsFree)
            {
                return false;
            }

            _user = user;
            return true;
        }

        /// <summary>
        /// Frees the source. Only the user who reserved it may do this.
        /// </summary>
        public void Release(object user)
        {
            if (user == null || !ReferenceEquals(_user, user))
            {
                throw new InvalidOperationException($"The {Type} source at {Cell} is not reserved by this user.");
            }

            _user = null;
        }
    }
}
