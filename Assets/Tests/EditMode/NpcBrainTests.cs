using System;
using System.Collections.Generic;
using NUnit.Framework;
using Personal.Simulation.Data;
using Personal.Simulation.Enums;
using Personal.Simulation.Game;
using Personal.Simulation.Needs;
using Personal.Simulation.Npcs;
using UnityEngine;

namespace Personal.Simulation.Tests
{
    public class NpcBrainTests
    {
        private const float DeltaTime = 0.1f;

        [Test]
        public void Tick_NothingRunning_StartsHighestPriority()
        {
            var low = new FakeActivity { Priority = 0.1f };
            var high = new FakeActivity { Priority = 1f };
            var brain = CreateBrain(low, high);

            brain.Tick(DeltaTime);

            Assert.AreSame(high, brain.CurrentActivity);
            Assert.AreEqual(0, low.StartCount);
        }

        [Test]
        public void Tick_HighestPriorityCannotStart_StartsNext()
        {
            var low = new FakeActivity { Priority = 0.1f };
            var high = new FakeActivity { Priority = 1f, CanStart = false };
            var brain = CreateBrain(low, high);

            brain.Tick(DeltaTime);

            Assert.AreSame(low, brain.CurrentActivity);
        }

        [Test]
        public void Tick_ZeroPriority_IsNeverStarted()
        {
            var brain = CreateBrain(new FakeActivity { Priority = 0f });

            brain.Tick(DeltaTime);

            Assert.IsNull(brain.CurrentActivity);
        }

        [Test]
        public void Tick_HigherPriorityAppears_InterruptsAndStopsCurrent()
        {
            var low = new FakeActivity { Priority = 0.1f, IsInterruptible = true };
            var high = new FakeActivity { Priority = 0f };
            var brain = CreateBrain(low, high);
            brain.Tick(DeltaTime);

            high.Priority = 1f;
            brain.Tick(NpcBrain.ReevaluationInterval);

            Assert.AreSame(high, brain.CurrentActivity);
            Assert.AreEqual(1, low.StopCount);
        }

        [Test]
        public void Tick_InterrupterCannotStart_KeepsCurrent()
        {
            var low = new FakeActivity { Priority = 0.1f, IsInterruptible = true };
            var high = new FakeActivity { Priority = 1f, CanStart = false };
            var brain = CreateBrain(low, high);
            brain.Tick(DeltaTime);

            brain.Tick(NpcBrain.ReevaluationInterval);

            Assert.AreSame(low, brain.CurrentActivity);
            Assert.AreEqual(1, low.StartCount);
            Assert.AreEqual(0, low.StopCount);
        }

        [Test]
        public void Tick_ActivityCannotStart_WaitsBeforeTryingAgain()
        {
            var activity = new FakeActivity { Priority = 1f, CanStart = false };
            var brain = CreateBrain(activity);

            brain.Tick(DeltaTime);
            brain.Tick(NpcBrain.RetryDelay * 0.5f);
            Assert.AreEqual(1, activity.AttemptCount);

            activity.CanStart = true;
            brain.Tick(NpcBrain.RetryDelay);
            Assert.AreEqual(2, activity.AttemptCount);
            Assert.AreSame(activity, brain.CurrentActivity);
        }

        [Test]
        public void Tick_CurrentIsNotInterruptible_KeepsCurrent()
        {
            var low = new FakeActivity { Priority = 0.1f, IsInterruptible = false };
            var high = new FakeActivity { Priority = 0f };
            var brain = CreateBrain(low, high);
            brain.Tick(DeltaTime);

            high.Priority = 1f;
            brain.Tick(NpcBrain.ReevaluationInterval);

            Assert.AreSame(low, brain.CurrentActivity);
        }

        [Test]
        public void Tick_CurrentFinishes_StopsItAndStartsNext()
        {
            var first = new FakeActivity { Priority = 1f };
            var second = new FakeActivity { Priority = 0.1f };
            var brain = CreateBrain(first, second);
            brain.Tick(DeltaTime);

            first.IsFinished = true;
            first.Priority = 0f;
            brain.Tick(DeltaTime);

            Assert.AreEqual(1, first.StopCount);
            Assert.AreSame(second, brain.CurrentActivity);
        }

        [Test]
        public void Tick_DrainsNeeds()
        {
            var need = new Need(NeedType.Hunger, 10f, 0.3f, 1f);
            var brain = new NpcBrain(new[] { need }, Array.Empty<INpcActivity>());

            brain.Tick(1f);

            Assert.AreEqual(0.9f, need.Value, 0.0001f);
        }

        [Test]
        public void Simulation_MoreNpcsThanSources_NeedsAreSatisfiedWithoutSharing()
        {
            var grid = new WorldGrid(20, 20);
            var pathfinder = new GridPathfinder(grid, 0.5f);
            var sources = new NeedSourceRegistry();
            var food = new Vector2Int(3, 3);
            var bed = new Vector2Int(16, 16);
            sources.Add(new NeedSource(food, NeedType.Hunger, 0.2f));
            sources.Add(new NeedSource(bed, NeedType.Energy, 0.1f));

            var bodies = new List<NpcBody>();
            var brains = new List<NpcBrain>();
            var hasEaten = new bool[3];
            var hasSlept = new bool[3];
            for (int i = 0; i < 3; i++)
            {
                var body = new NpcBody(grid, pathfinder, 1f, 3f, 0.5f, new Vector2Int(8 + i, 10));
                var hunger = new Need(NeedType.Hunger, 180f, 0.3f, 0.4f);
                var energy = new Need(NeedType.Energy, 300f, 0.3f, 0.4f);
                bodies.Add(body);
                brains.Add(new NpcBrain(new[] { hunger, energy }, new INpcActivity[]
                {
                    new SatisfyNeedActivity(hunger, sources, body),
                    new SatisfyNeedActivity(energy, sources, body),
                    new WanderActivity(grid, body, 8, new System.Random(i)),
                }));
            }

            // Ten minutes of game time.
            for (int tick = 0; tick < 6000; tick++)
            {
                int eating = 0;
                int sleeping = 0;
                for (int i = 0; i < brains.Count; i++)
                {
                    float hungerBefore = brains[i].Needs[0].Value;
                    float energyBefore = brains[i].Needs[1].Value;
                    brains[i].Tick(DeltaTime);

                    if (brains[i].Needs[0].Value > hungerBefore)
                    {
                        eating++;
                        hasEaten[i] = true;
                        Assert.AreEqual(food, bodies[i].Cell);
                    }
                    if (brains[i].Needs[1].Value > energyBefore)
                    {
                        sleeping++;
                        hasSlept[i] = true;
                        Assert.AreEqual(bed, bodies[i].Cell);
                    }

                    Assert.Greater(brains[i].Needs[0].Value, 0f, $"NPC {i} starved.");
                    Assert.Greater(brains[i].Needs[1].Value, 0f, $"NPC {i} ran out of energy.");
                }
                Assert.LessOrEqual(eating, 1);
                Assert.LessOrEqual(sleeping, 1);
            }

            CollectionAssert.DoesNotContain(hasEaten, false);
            CollectionAssert.DoesNotContain(hasSlept, false);
        }

        private static NpcBrain CreateBrain(params INpcActivity[] activities)
        {
            return new NpcBrain(Array.Empty<Need>(), activities);
        }

        private class FakeActivity : INpcActivity
        {
            public string Name => "Fake";
            public float Priority { get; set; }
            public bool IsInterruptible { get; set; }
            public bool CanStart { get; set; } = true;
            public bool IsFinished { get; set; }
            public int AttemptCount { get; private set; }
            public int StartCount { get; private set; }
            public int StopCount { get; private set; }

            public bool TryStart()
            {
                AttemptCount++;
                if (CanStart)
                {
                    StartCount++;
                }
                return CanStart;
            }

            public bool Tick(float deltaTime)
            {
                return IsFinished;
            }

            public void Stop()
            {
                StopCount++;
            }
        }
    }
}
