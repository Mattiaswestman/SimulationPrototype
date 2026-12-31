using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// What an NPC does when it has nothing better to do: walks to a random grass cell nearby and pauses there.
    /// Can always start, so an NPC is never without an activity.
    /// </summary>
    public class WanderActivity : INpcActivity
    {
        private const int MaxAttempts = 5;
        private const float MinPauseSeconds = 1f;
        private const float MaxPauseSeconds = 3f;

        // Allows some detour, without searching far away for a cell that is close but hard to reach.
        private const float MaxCostPerRadius = 2f;

        public string Name => "Wander";
        public float Priority => 0.1f;
        public bool IsInterruptible => true;

        private readonly WorldGrid _grid;
        private readonly NpcBody _body;
        private readonly int _radius;
        private readonly System.Random _random;
        private float _pauseSeconds;

        public WanderActivity(WorldGrid grid, NpcBody body, int radius, System.Random random)
        {
            Assert.IsNotNull(grid, $"{nameof(WanderActivity)} requires a grid.");
            Assert.IsNotNull(body, $"{nameof(WanderActivity)} requires a body.");
            Assert.IsNotNull(random, $"{nameof(WanderActivity)} requires a random number generator.");

            _grid = grid;
            _body = body;
            _radius = radius;
            _random = random;
        }

        public bool TryStart()
        {
            _pauseSeconds = Mathf.Lerp(MinPauseSeconds, MaxPauseSeconds, (float)_random.NextDouble());

            for (int i = 0; i < MaxAttempts; i++)
            {
                var offset = new Vector2Int(_random.Next(-_radius, _radius + 1), _random.Next(-_radius, _radius + 1));
                Vector2Int target = _body.Cell + offset;
                bool isGrass = _grid.IsInBounds(target.x, target.y) && _grid.Get(target.x, target.y) == TerrainType.Grass;
                if (isGrass && _body.TryMoveTo(cell => cell == target, _radius * MaxCostPerRadius, MovePace.Walk, out _))
                {
                    return true;
                }
            }

            // Nowhere to go this time, so only pause.
            _body.StopMoving();
            return true;
        }

        public bool Tick(float deltaTime)
        {
            if (_body.IsMoving)
            {
                _body.Move(deltaTime);
                return false;
            }

            _pauseSeconds -= deltaTime;
            return _pauseSeconds <= 0f;
        }

        public void Stop()
        {
        }
    }
}
