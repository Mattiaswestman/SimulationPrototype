using UnityEngine;

namespace Personal.Simulation.Controls
{
    /// <summary>
    /// Reads the WASD keys as a direction.
    /// </summary>
    public static class KeyboardInput
    {
        /// <summary>
        /// Each axis is -1, 0 or 1, so diagonals are longer than 1. Normalize before using it as a direction.
        /// </summary>
        public static Vector2 ReadDirection()
        {
            var input = Vector2.zero;
            if (Input.GetKey(KeyCode.W))
            {
                input.y += 1f;
            }
            if (Input.GetKey(KeyCode.S))
            {
                input.y -= 1f;
            }
            if (Input.GetKey(KeyCode.D))
            {
                input.x += 1f;
            }
            if (Input.GetKey(KeyCode.A))
            {
                input.x -= 1f;
            }
            return input;
        }
    }
}
