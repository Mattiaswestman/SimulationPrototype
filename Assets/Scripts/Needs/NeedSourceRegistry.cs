using System;
using System.Collections.Generic;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// Keeps track of every <see cref="NeedSource"/> in the level, at most one per cell.
    /// </summary>
    public class NeedSourceRegistry
    {
        public event Action<NeedSource> Removed;

        private readonly Dictionary<Vector2Int, NeedSource> _sources = new Dictionary<Vector2Int, NeedSource>();

        public void Add(NeedSource source)
        {
            Assert.IsNotNull(source, "Cannot add a null source.");

            if (!_sources.TryAdd(source.Cell, source))
            {
                throw new InvalidOperationException($"There is already a source at {source.Cell}.");
            }
        }

        public void Remove(NeedSource source)
        {
            Assert.IsNotNull(source, "Cannot remove a null source.");

            if (!_sources.TryGetValue(source.Cell, out var current) || current != source)
            {
                throw new InvalidOperationException($"The source at {source.Cell} is not registered.");
            }

            _sources.Remove(source.Cell);
            Removed?.Invoke(source);
        }

        /// <summary>
        /// True if any source of the type is free and in a cell that can be reached. Check this before searching for a
        /// path, to avoid searching the whole map for nothing.
        /// </summary>
        public bool HasFree(NeedType type, Predicate<Vector2Int> canReach)
        {
            foreach (NeedSource source in _sources.Values)
            {
                if (source.Type == type && source.Reservation.IsFree && canReach(source.Cell))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the source at <paramref name="cell"/> if it is of the given type and free.
        /// </summary>
        public bool TryGetFree(Vector2Int cell, NeedType type, out NeedSource source)
        {
            if (_sources.TryGetValue(cell, out source) && source.Type == type && source.Reservation.IsFree)
            {
                return true;
            }

            source = null;
            return false;
        }
    }
}
