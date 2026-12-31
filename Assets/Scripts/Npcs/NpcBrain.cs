using System;
using System.Collections.Generic;
using Personal.Simulation.Needs;
using UnityEngine.Assertions;

namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Drains an NPC's needs and decides which activity it spends its time on.
    /// </summary>
    public class NpcBrain
    {
        /// <summary>
        /// How often an interruptible activity is compared with the alternatives.
        /// </summary>
        public const float ReevaluationInterval = 0.5f;

        /// <summary>
        /// How long to wait before trying an activity again that couldn't start. Finding out that there is no way to
        /// something means searching the whole map, so it shouldn't be done too often.
        /// </summary>
        public const float RetryDelay = 3f;

        private static readonly Comparison<INpcActivity> HighestPriorityFirst = (a, b) => b.Priority.CompareTo(a.Priority);

        public IReadOnlyList<Need> Needs { get; }

        /// <summary>
        /// The running activity, or null if none could start.
        /// </summary>
        public INpcActivity CurrentActivity { get; private set; }

        private readonly IReadOnlyList<INpcActivity> _activities;
        private readonly List<INpcActivity> _candidates = new List<INpcActivity>();
        private readonly Dictionary<INpcActivity, double> _retryTimes = new Dictionary<INpcActivity, double>();
        private float _secondsToReevaluation = ReevaluationInterval;
        private double _time;

        public NpcBrain(IReadOnlyList<Need> needs, IReadOnlyList<INpcActivity> activities)
        {
            Assert.IsNotNull(needs, $"{nameof(NpcBrain)} requires needs.");
            Assert.IsNotNull(activities, $"{nameof(NpcBrain)} requires activities.");

            Needs = needs;
            _activities = activities;
        }

        public void Tick(float deltaTime)
        {
            _time += deltaTime;
            foreach (Need need in Needs)
            {
                need.Drain(deltaTime);
            }

            if (CurrentActivity != null && CurrentActivity.Tick(deltaTime))
            {
                Stop();
            }

            _secondsToReevaluation -= deltaTime;
            bool isReevaluationDue = _secondsToReevaluation <= 0f;
            if (isReevaluationDue)
            {
                _secondsToReevaluation = ReevaluationInterval;
            }

            if (CurrentActivity == null)
            {
                StartBestActivity(0f);
            }
            else if (isReevaluationDue && CurrentActivity.IsInterruptible)
            {
                StartBestActivity(CurrentActivity.Priority);
            }
        }

        /// <summary>
        /// Ends the current activity, so that it gives back anything it has reserved. Call this when the NPC is removed.
        /// </summary>
        public void Stop()
        {
            CurrentActivity?.Stop();
            CurrentActivity = null;
        }

        /// <summary>
        /// Switches to the activity with the highest priority above <paramref name="minPriority"/> that is able to
        /// start. Keeps the current one if there is none.
        /// </summary>
        private void StartBestActivity(float minPriority)
        {
            _candidates.Clear();
            foreach (INpcActivity activity in _activities)
            {
                if (activity != CurrentActivity && !IsWaitingToRetry(activity) && activity.Priority > minPriority)
                {
                    _candidates.Add(activity);
                }
            }
            _candidates.Sort(HighestPriorityFirst);

            foreach (INpcActivity candidate in _candidates)
            {
                if (candidate.TryStart())
                {
                    Stop();
                    CurrentActivity = candidate;
                    return;
                }

                _retryTimes[candidate] = _time + RetryDelay;
            }
        }

        private bool IsWaitingToRetry(INpcActivity activity)
        {
            return _retryTimes.TryGetValue(activity, out double retryTime) && _time < retryTime;
        }
    }
}
