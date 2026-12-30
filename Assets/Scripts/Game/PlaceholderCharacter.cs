using Personal.Simulation.Data;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// A test character moved with WASD. Call <see cref="Initialize"/> after spawning it.
    /// </summary>
    public class PlaceholderCharacter : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float _moveSpeed = 5f;

        [SerializeField, Range(0f, 1f)]
        private float _waterSpeedMultiplier = 0.5f;

        [Tooltip("Half the width of the character's collision box, in cells.")]
        [SerializeField, Range(0.05f, 0.49f)]
        private float _collisionHalfSize = 0.4f;

        private CharacterMovement _movement;

        public void Initialize(WorldGrid grid)
        {
            Assert.IsNotNull(grid, $"{nameof(PlaceholderCharacter)} requires a grid.");
            _movement = new CharacterMovement(grid, _moveSpeed, _waterSpeedMultiplier, _collisionHalfSize);
        }

        private void Update()
        {
            if (_movement == null)
            {
                return;
            }

            Vector3 current = transform.position;
            Vector2 next = _movement.Step(current, ReadInput(), Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, current.z);
        }

        private static Vector2 ReadInput()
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
