using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Game
{
    /// <summary>
    /// Free movement over a <see cref="WorldGrid"/>: mountains and the map edge block, water slows down.
    /// The character is treated as a square box of half size <c>halfSize</c> centred on its position.
    /// </summary>
    public class CharacterMovement
    {
        private readonly WorldGrid _grid;
        private readonly float _speed;
        private readonly float _waterSpeedMultiplier;
        private readonly float _halfSize;

        public CharacterMovement(WorldGrid grid, float speed, float waterSpeedMultiplier, float halfSize)
        {
            Assert.IsNotNull(grid, $"{nameof(CharacterMovement)} requires a grid.");

            _grid = grid;
            _speed = speed;
            _waterSpeedMultiplier = waterSpeedMultiplier;
            _halfSize = halfSize;
        }

        public Vector2 Step(Vector2 position, Vector2 input, float deltaTime)
        {
            if (input == Vector2.zero)
            {
                return position;
            }

            Vector2 displacement = input.normalized * (_speed * GetSpeedMultiplier(position) * deltaTime);

            // Resolve each axis on its own so the character slides along walls instead of sticking to them.
            var movedX = new Vector2(position.x + displacement.x, position.y);
            if (!IsBlocked(movedX))
            {
                position = movedX;
            }

            var movedY = new Vector2(position.x, position.y + displacement.y);
            if (!IsBlocked(movedY))
            {
                position = movedY;
            }

            return position;
        }

        /// <summary>
        /// Moves straight towards <paramref name="target"/> and stops exactly on it. Doesn't check for obstacles, so
        /// use it to follow a path from <see cref="GridPathfinder"/>.
        /// </summary>
        public Vector2 StepTowards(Vector2 position, Vector2 target, float deltaTime)
        {
            return Vector2.MoveTowards(position, target, _speed * GetSpeedMultiplier(position) * deltaTime);
        }

        /// <summary>
        /// True if any corner of the character's box at <paramref name="position"/> is in a mountain or outside the grid.
        /// </summary>
        public bool IsBlocked(Vector2 position)
        {
            return IsCellBlocked(position.x - _halfSize, position.y - _halfSize)
                || IsCellBlocked(position.x + _halfSize, position.y - _halfSize)
                || IsCellBlocked(position.x - _halfSize, position.y + _halfSize)
                || IsCellBlocked(position.x + _halfSize, position.y + _halfSize);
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

        private bool IsCellBlocked(float worldX, float worldY)
        {
            int x = Mathf.FloorToInt(worldX);
            int y = Mathf.FloorToInt(worldY);
            return !_grid.IsInBounds(x, y) || _grid.Get(x, y) == TerrainType.Mountain;
        }
    }
}
