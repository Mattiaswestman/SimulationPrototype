using System.Collections.Generic;
using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// A character that acts on its own needs. Call <see cref="Initialize"/> after spawning it. Select it during
    /// Play Mode to see its activity and needs in the Scene view.
    /// </summary>
    public class Npc : MonoBehaviour
    {
        private NpcBody _body;
        private NpcBrain _brain;

        public void Initialize(
            NpcSettings settings,
            Level level,
            GridPathfinder pathfinder,
            Vector2Int startCell,
            System.Random random)
        {
            Assert.IsNotNull(settings, $"{nameof(Npc)} requires settings.");
            Assert.IsNotNull(level, $"{nameof(Npc)} requires a level.");

            _body = new NpcBody(level.Grid, pathfinder, settings.WalkSpeed, settings.RunSpeed, settings.WaterSpeedMultiplier, startCell);

            var needs = new List<Need>();
            var activities = new List<INpcActivity>();
            foreach (NeedSettings needSettings in settings.Needs)
            {
                float startValue = Mathf.Lerp(needSettings.MinStartValue, needSettings.MaxStartValue, (float)random.NextDouble());
                var need = new Need(needSettings.Type, needSettings.SecondsToEmpty, needSettings.SeekThreshold, startValue);
                needs.Add(need);
                activities.Add(new SatisfyNeedActivity(need, level.NeedSources, _body));
            }
            activities.Add(new BuildActivity(level.BuildMap, _body));
            activities.Add(new WanderActivity(level.Grid, _body, settings.WanderRadius, random));

            _brain = new NpcBrain(needs, activities);
            ApplyPosition();
        }

        private void Update()
        {
            if (_brain == null)
            {
                return;
            }

            _brain.Tick(Time.deltaTime);
            ApplyPosition();
        }

        private void OnDestroy()
        {
            _brain?.Stop();
        }

        private void ApplyPosition()
        {
            transform.position = new Vector3(_body.Position.x, _body.Position.y, transform.position.z);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (_brain == null)
            {
                return;
            }

            string label = _brain.CurrentActivity?.Name ?? "Idle";
            foreach (Need need in _brain.Needs)
            {
                label += $"\n{need.Type}: {Mathf.RoundToInt(need.Value * 100f)}%";
            }
            UnityEditor.Handles.Label(transform.position + new Vector3(0.6f, 0.6f, 0f), label);
        }
#endif
    }
}
