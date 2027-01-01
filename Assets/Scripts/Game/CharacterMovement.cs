using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Movement over a <see cref="WorldGrid"/>: water slows down.
    /// </summary>
    public class CharacterMovement
    {
        private readonly WorldGrid _grid;
        private readonly float _speed;
        private readonly float _waterSpeedMultiplier;

        public CharacterMovement(WorldGrid grid, float speed, float waterSpeedMultiplier)
        {
            Assert.IsNotNull(grid, $"{nameof(CharacterMovement)} requires a grid.");

            _grid = grid;
            _speed = speed;
            _waterSpeedMultiplier = waterSpeedMultiplier;
        }

        /// <summary>
        /// Moves straight towards <paramref name="target"/> and stops exactly on it. Doesn't check for obstacles, so
        /// use it to follow a path from <see cref="GridPathfinder"/>.
        /// </summary>
        public Vector2 StepTowards(Vector2 position, Vector2 target, float deltaTime)
        {
            return Vector2.MoveTowards(position, target, _speed * GetSpeedMultiplier(position) * deltaTime);
        }

        private float GetSpeedMultiplier(Vector2 position)
        {
            int x = Mathf.FloorToInt(position.x);
            int y = Mathf.FloorToInt(position.y);
            if (_grid.IsInBounds(x, y) && _grid.Get(x, y) == TerrainType.Water)
            {
                return _waterSpeedMultiplier;
            }
            return 1f;
        }
    }
}
