using UnityEngine;

namespace Personal.Simulation.Controls
{
    /// <summary>
    /// Finds the grid cell under the mouse.
    /// </summary>
    public static class MouseInput
    {
        /// <summary>
        /// Returns false if the mouse is outside the camera's view. The cell can be outside the map.
        /// </summary>
        public static bool TryGetCell(Camera camera, out Vector2Int cell)
        {
            Vector2 mousePosition = Input.mousePosition;
            if (!camera.pixelRect.Contains(mousePosition))
            {
                cell = default;
                return false;
            }

            cell = Vector2Int.FloorToInt(camera.ScreenToWorldPoint(mousePosition));
            return true;
        }
    }
}
