using System.Collections.Generic;

namespace BlockBlastSolver.Models
{
    public class BlockPlacement
    {
        public int BlockIndex { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
    }

    public class SolverResult
    {
        public List<BlockPlacement> Placements { get; set; } = new();
        public int Score { get; set; }
        public int[,]? FinalBoard { get; set; }
        public int LinesCleared { get; set; }
        public int Holes { get; set; }
        public int FragmentedRegions { get; set; }
        public int No3x3Penalty { get; set; }

        // Debug stats
        public long StatesExplored { get; set; }
        public long ValidPlacements { get; set; }
        public long SolutionsFound { get; set; }
    }
}
