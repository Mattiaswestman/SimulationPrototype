namespace Personal.Simulation.Npcs
{
    /// <summary>
    /// Something an NPC can spend time on. <see cref="NpcBrain"/> runs one activity at a time.
    /// </summary>
    public interface INpcActivity
    {
        public string Name { get; }

        /// <summary>
        /// How much the NPC wants to do this right now. The highest priority wins; 0 means not at all.
        /// </summary>
        public float Priority { get; }

        /// <summary>
        /// True if an activity with a higher priority may take over before this one is finished.
        /// </summary>
        public bool IsInterruptible { get; }

        /// <summary>
        /// Prepares the activity. Another activity may still be running, so if this returns false it must not have
        /// changed anything.
        /// </summary>
        public bool TryStart();

        /// <summary>
        /// Advances the activity. Returns true when it is finished.
        /// </summary>
        public bool Tick(float deltaTime);

        /// <summary>
        /// Cleans up. Called once for every successful start, whether the activity finished or was interrupted. When
        /// interrupted, the next activity has already started, so this must not affect the NPC's movement.
        /// </summary>
        public void Stop();
    }
}
