using UnityEngine;

namespace Personal.Simulation.Cameras
{
    /// <summary>
    /// Scales an orthographic size by scroll input, within limits.
    /// </summary>
    public static class CameraZoom
    {
        /// <summary>
        /// Positive scroll zooms in. Each unit of scroll takes off the <paramref name="sensitivity"/> fraction of the
        /// size, so zooming feels the same at every level. Fractional scroll gives fractional zoom.
        /// </summary>
        public static float ApplyScroll(float size, float scroll, float sensitivity, float min, float max)
        {
            return Mathf.Clamp(size * Mathf.Pow(1f - sensitivity, scroll), min, max);
        }
    }
}
