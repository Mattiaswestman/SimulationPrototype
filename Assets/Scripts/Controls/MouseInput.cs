using UnityEngine;

namespace Personal.Simulation.Controls
{
    /// <summary>
    /// Reads the mouse: the grid cell under it and the scroll wheel.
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

        /// <summary>
        /// Scroll this frame, positive away from the user. Zero if the mouse is outside the camera's view.
        /// </summary>
        public static float ReadScroll(Camera camera)
        {
            return camera.pixelRect.Contains(Input.mousePosition) ? Input.mouseScrollDelta.y : 0f;
        }
    }
}
