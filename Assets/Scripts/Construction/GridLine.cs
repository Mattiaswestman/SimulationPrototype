using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Finds the cells on a straight line between two cells.
    /// </summary>
    public static class GridLine
    {
        /// <summary>
        /// Clears <paramref name="cells"/> and fills it with the line from <paramref name="from"/> to
        /// <paramref name="to"/>, including both. Each cell touches the previous one by a side or a corner.
        /// </summary>
        public static void GetCells(Vector2Int from, Vector2Int to, List<Vector2Int> cells)
        {
            Assert.IsNotNull(cells, "A list to fill with cells is required.");
            cells.Clear();

            // Bresenham's line algorithm.
            int distanceX = Math.Abs(to.x - from.x);
            int distanceY = Math.Abs(to.y - from.y);
            int stepX = Math.Sign(to.x - from.x);
            int stepY = Math.Sign(to.y - from.y);
            int error = distanceX - distanceY;

            Vector2Int cell = from;
            cells.Add(cell);
            while (cell != to)
            {
                int doubledError = error * 2;
                if (doubledError > -distanceY)
                {
                    error -= distanceY;
                    cell.x += stepX;
                }
                if (doubledError < distanceX)
                {
                    error += distanceX;
                    cell.y += stepY;
                }
                cells.Add(cell);
            }
        }
    }
}
