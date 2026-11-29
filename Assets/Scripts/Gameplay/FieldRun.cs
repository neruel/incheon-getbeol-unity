using System;
using System.Collections.Generic;

namespace Getbeol
{
    public enum Discovery { New, Revisited, AlreadyFound }

    /// <summary>
    /// Rules of one expedition, carried over from the original web game:
    /// a 5-minute observation window that never fails the player (time-out switches to free exploration),
    /// three location hints, and stars = time-out ? 1 : hints used ≤ 1 ? 3 : 2.
    /// </summary>
    public sealed class FieldRun
    {
        public const int MaxHints = 3;
        public readonly Coast Stage;
        readonly Journal journal;
        readonly HashSet<string> found = new HashSet<string>();

        public float Elapsed { get; private set; }
        public int HintsUsed { get; private set; }
        public bool TimedOut { get; private set; }
        public int Selected { get; set; }
        public int Total => Stage.creatures.Length;
        public int FoundCount => found.Count;
        public bool Complete => found.Count >= Total;
        public float Remaining => Math.Max(0, Stage.timeLimit - Elapsed);
        public int HintsLeft => MaxHints - HintsUsed;

        public FieldRun(Coast stage, Journal journal) { Stage = stage; this.journal = journal; }

        public bool IsFound(string id) => found.Contains(id);
        public bool IsFound(int slot) => found.Contains(Stage.creatures[slot].id);

        /// <summary>Advances the clock. Returns true on the single frame the time limit is reached.</summary>
        public bool Tick(float dt)
        {
            if (Complete) return false;
            Elapsed += dt;
            if (!TimedOut && Elapsed >= Stage.timeLimit) { TimedOut = true; return true; }
            return false;
        }

        public bool UseHint()
        {
            if (HintsUsed >= MaxHints || Complete) return false;
            HintsUsed++; return true;
        }

        public Discovery Discover(int slot)
        {
            var id = Stage.creatures[slot].id;
            if (!found.Add(id)) return Discovery.AlreadyFound;
            var result = journal.Collect(id) ? Discovery.New : Discovery.Revisited;
            if (Selected == slot || IsFound(Selected)) SelectNextOpen();
            return result;
        }

        public void SelectNextOpen()
        {
            for (int k = 1; k <= Total; k++)
            {
                int i = (Selected + k) % Total;
                if (!IsFound(i)) { Selected = i; return; }
            }
        }

        public int Stars => TimedOut ? 1 : HintsUsed <= 1 ? 3 : 2;

        /// <summary>Saves the stage record. Returns true when this run set a new best time.</summary>
        public bool Finish()
        {
            var before = journal.Best(Stage.id);
            int prevSeconds = before?.seconds ?? int.MaxValue;
            journal.Finish(Stage.id, Stars, (int)Elapsed);
            return (int)Elapsed < prevSeconds;
        }
    }
}
