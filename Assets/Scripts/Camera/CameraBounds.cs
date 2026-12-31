using UnityEngine;

namespace Personal.Simulation.Cameras
{
    /// <summary>
    /// Keeps an orthographic camera's view inside a rectangle.
    /// </summary>
    public static class CameraBounds
    {
        public static Vector3 Clamp(Camera camera, Vector3 position, Rect bounds)
        {
            float halfHeight = camera.orthographicSize;
            var halfExtents = new Vector2(halfHeight * camera.aspect, halfHeight);
            Vector2 clamped = Clamp(position, bounds, halfExtents);
            return new Vector3(clamped.x, clamped.y, position.z);
        }

        public static Vector2 Clamp(Vector2 position, Rect bounds, Vector2 halfExtents)
        {
            return new Vector2(
                ClampAxis(position.x, bounds.xMin, bounds.xMax, halfExtents.x),
                ClampAxis(position.y, bounds.yMin, bounds.yMax, halfExtents.y));
        }

        private static float ClampAxis(float value, float min, float max, float halfExtent)
        {
            // If the map is smaller than the view on this axis, keep it centred.
            if (max - min <= halfExtent * 2f)
            {
                return (min + max) * 0.5f;
            }
            return Mathf.Clamp(value, min + halfExtent, max - halfExtent);
        }
    }
}
