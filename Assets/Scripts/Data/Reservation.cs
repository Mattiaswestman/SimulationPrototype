using System;
using UnityEngine.Assertions;

namespace Personal.Simulation.Data
{
    /// <summary>
    /// Makes sure that something is used by one user at a time.
    /// </summary>
    public class Reservation
    {
        public bool IsFree => _user == null;

        private object _user;

        /// <summary>
        /// Returns false if it is already reserved.
        /// </summary>
        public bool TryReserve(object user)
        {
            Assert.IsNotNull(user, "A reservation requires a user.");

            if (!IsFree)
            {
                return false;
            }

            _user = user;
            return true;
        }

        /// <summary>
        /// Ends the reservation. Only the user who made it may do this.
        /// </summary>
        public void Release(object user)
        {
            if (user == null || !ReferenceEquals(_user, user))
            {
                throw new InvalidOperationException("This is not reserved by this user.");
            }

            _user = null;
        }
    }
}
