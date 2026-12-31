using System.Collections.Generic;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Places food, beds and NPCs near the middle of the map once the level is generated. The same level seed gives
    /// the same placement.
    /// </summary>
    public class ColonySpawner : MonoBehaviour
    {
        [SerializeField]
        private Level _level;

        [SerializeField]
        private NpcSettings _npcSettings;

        [Header("Prefabs")]
        [SerializeField]
        private Npc _npcPrefab;

        [SerializeField]
        private NeedSourceView _foodPrefab;

        [SerializeField]
        private NeedSourceView _bedPrefab;

        [Header("Amounts")]
        [SerializeField, Min(0)]
        private int _npcCount = 5;

        [SerializeField, Min(0)]
        private int _foodCount = 4;

        [SerializeField, Min(0)]
        private int _bedCount = 5;

        [Tooltip("How far from the middle of the colony things are placed, in cells.")]
        [SerializeField, Min(1)]
        private int _radius = 20;

        private void Awake()
        {
            Assert.IsNotNull(_level, $"{nameof(ColonySpawner)} requires a {nameof(Level)}.");
            Assert.IsNotNull(_npcSettings, $"{nameof(ColonySpawner)} requires NPC settings.");
            Assert.IsNotNull(_npcPrefab, $"{nameof(ColonySpawner)} requires an NPC prefab.");
            Assert.IsNotNull(_foodPrefab, $"{nameof(ColonySpawner)} requires a food prefab.");
            Assert.IsNotNull(_bedPrefab, $"{nameof(ColonySpawner)} requires a bed prefab.");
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
            List<Vector2Int> freeCells = GetSpawnCells(grid, pathfinder, colonyCentre);

            int wantedCells = _foodCount + _bedCount + _npcCount;
            if (freeCells.Count < wantedCells)
            {
                Debug.LogWarning($"Only {freeCells.Count} of the {wantedCells} cells needed for the colony are available around {colonyCentre}. Some things are not placed.");
            }

            // Sources first, so that they are not the ones left out if there is too little space.
            var sources = new NeedSourceRegistry();
            SpawnSources(_foodPrefab, _foodCount, freeCells, sources, random);
            SpawnSources(_bedPrefab, _bedCount, freeCells, sources, random);

            for (int i = 0; i < _npcCount && TryTakeRandomCell(freeCells, random, out var cell); i++)
            {
                Npc npc = Spawn(_npcPrefab, cell);
                npc.name = $"{_npcPrefab.name} {i + 1}";

                // Each NPC gets its own generator, so what it does doesn't depend on when the others act.
                npc.Initialize(_npcSettings, grid, pathfinder, sources, cell, new System.Random(random.Next()));
            }
        }

        /// <summary>
        /// Grass cells within the radius that can be walked to from the centre, so NPCs can reach every source.
        /// </summary>
        private List<Vector2Int> GetSpawnCells(WorldGrid grid, GridPathfinder pathfinder, Vector2Int centre)
        {
            List<Vector2Int> cells = pathfinder.GetReachableCells(centre);
            cells.RemoveAll(cell => grid.Get(cell.x, cell.y) != TerrainType.Grass
                || (cell - centre).sqrMagnitude > _radius * _radius);
            return cells;
        }

        private void SpawnSources(NeedSourceView prefab, int count, List<Vector2Int> freeCells, NeedSourceRegistry sources, System.Random random)
        {
            for (int i = 0; i < count && TryTakeRandomCell(freeCells, random, out var cell); i++)
            {
                NeedSourceView view = Spawn(prefab, cell);
                sources.Add(view.CreateSource(cell));
                _level.BuildMap.AddStructure(cell);
            }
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
