using System.Linq;

namespace Getbeol
{
    /// <summary>
    /// Explorer rank from collected species (1 point each) plus best stars per coast (max 9): 0–27 points.
    /// Gives returning players a visible long-term goal without changing any expedition rule.
    /// </summary>
    public static class ExplorerRank
    {
        public static readonly string[] Names = { "새내기 탐험가", "갯벌 관찰가", "갯벌 탐험가", "갯벌 연구원", "갯벌 박사" };
        public static readonly int[] Thresholds = { 0, 4, 10, 17, 24 };
        public const int MaxScore = 27;

        public static int Score(Journal j) => j.found.Count + j.records.Sum(r => r.stars);

        public static int Index(Journal j)
        {
            int s = Score(j), i = 0;
            while (i + 1 < Thresholds.Length && s >= Thresholds[i + 1]) i++;
            return i;
        }

        public static string Name(Journal j) => Names[Index(j)];

        /// <summary>Points still needed for the next rank, or 0 at the top rank.</summary>
        public static int ToNext(Journal j)
        {
            int i = Index(j);
            return i + 1 < Thresholds.Length ? Thresholds[i + 1] - Score(j) : 0;
        }

        /// <summary>Progress 0–1 inside the current rank band (1 at the top rank).</summary>
        public static float Progress(Journal j)
        {
            int i = Index(j);
            if (i + 1 >= Thresholds.Length) return 1;
            return (Score(j) - Thresholds[i]) / (float)(Thresholds[i + 1] - Thresholds[i]);
        }
    }
}
