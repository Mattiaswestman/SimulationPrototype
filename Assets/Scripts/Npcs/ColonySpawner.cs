using System.Collections.Generic;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Places NPCs near the middle of the map once the level is generated. The same level seed gives
    /// the same placement.
    /// </summary>
    public class ColonySpawner : MonoBehaviour
    {
        [SerializeField]
        private Level _level;

        [SerializeField]
        private NpcSettings _npcSettings;

        [SerializeField]
        private Npc _npcPrefab;

        [SerializeField, Min(0)]
        private int _npcCount = 5;

        [Tooltip("How far from the middle of the colony NPCs are placed, in cells.")]
        [SerializeField, Min(1)]
        private int _radius = 20;

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(ColonySpawner)} requires a {nameof(Level)}.");
            Assert.IsNotNull(_npcSettings, $"{nameof(ColonySpawner)} requires NPC settings.");
            Assert.IsNotNull(_npcPrefab, $"{nameof(ColonySpawner)} requires an NPC prefab.");
        }

        private void OnEnable()
        {
            _level.Generated += OnLevelGenerated;
        }

        private void OnDisable()
        {
            _level.Generated -= OnLevelGenerated;
        }

        private void OnLevelGenerated()
        {
            WorldGrid grid = _level.Grid;
            var mapCentre = new Vector2Int(grid.Width / 2, grid.Height / 2);
            if (!grid.TryFindNearest(TerrainType.Grass, mapCentre, out var colonyCentre))
            {
                Debug.LogError("The level has no grass cells, so no colony was spawned.");
                return;
            }

            var pathfinder = new GridPathfinder(grid, _npcSettings.WaterSpeedMultiplier);
            var random = new System.Random(_level.Seed);
            List<Vector2Int> freeCells = GetSpawnCells(pathfinder, colonyCentre);

            if (freeCells.Count < _npcCount)
            {
                Debug.LogWarning($"Only {freeCells.Count} of the {_npcCount} cells needed for the colony are available around {colonyCentre}. Some NPCs are not placed.");
            }

            for (int i = 0; i < _npcCount && TryTakeRandomCell(freeCells, random, out var cell); i++)
            {
                Npc npc = Spawn(_npcPrefab, cell);
                npc.name = $"{_npcPrefab.name} {i + 1}";

                // Each NPC gets its own generator, so what it does doesn't depend on when the others act.
                npc.Initialize(_npcSettings, _level, pathfinder, cell, new System.Random(random.Next()));
            }
        }

        /// <summary>
        /// Free grass cells within the radius that can be walked to from the centre.
        /// </summary>
        private List<Vector2Int> GetSpawnCells(GridPathfinder pathfinder, Vector2Int centre)
        {
            List<Vector2Int> cells = pathfinder.GetReachableCells(centre);
            cells.RemoveAll(cell => !_level.BuildMap.CanPlace(cell)
                || (cell - centre).sqrMagnitude > _radius * _radius);
            return cells;
        }

        private T Spawn<T>(T prefab, Vector2Int cell) where T : Component
        {
            // As children of this object, they end up in the level's scene even if another scene is active.
            return Instantiate(prefab, new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f), Quaternion.identity, transform);
        }

        private static bool TryTakeRandomCell(List<Vector2Int> cells, System.Random random, out Vector2Int cell)
        {
            if (cells.Count == 0)
            {
                cell = default;
                return false;
            }

            int index = random.Next(cells.Count);
            cell = cells[index];
            cells.RemoveAt(index);
            return true;
        }
    }
}
