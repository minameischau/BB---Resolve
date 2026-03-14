using System;
using System.Collections.Generic;

namespace BlockBlastSolver.Models
{
    public class BoardModel
    {
        public const int Size = 8;
        public int[,] Grid { get; private set; }

        public BoardModel()
        {
            Grid = new int[Size, Size];
        }

        public BoardModel(int[,] grid)
        {
            if (grid.GetLength(0) != Size || grid.GetLength(1) != Size)
                throw new ArgumentException($"Board must be {Size}x{Size}.");
            Grid = (int[,])grid.Clone();
        }

        public BoardModel Clone()
        {
            return new BoardModel((int[,])Grid.Clone());
        }

        // ─────────────────────────────────────────────────────────
        // PLACEMENT
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Check if a block can be placed at (startRow, startCol).
        /// A cell of the block with Shape[r,c]==1 must map to a board cell
        /// that is in-bounds AND currently empty (Grid==0).
        /// </summary>
        public bool CanPlace(BlockModel block, int startRow, int startCol)
        {
            for (int r = 0; r < block.Height; r++)
            {
                for (int c = 0; c < block.Width; c++)
                {
                    if (block.Shape[r, c] == 1)
                    {
                        int br = startRow + r;
                        int bc = startCol + c;
                        if (br < 0 || br >= Size || bc < 0 || bc >= Size)
                            return false;
                        if (Grid[br, bc] != 0)
                            return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Place a block. Returns the list of cells that were set to 1.
        /// Used for stack-based undo.
        /// </summary>
        public List<(int row, int col)> Place(BlockModel block, int startRow, int startCol)
        {
            var placed = new List<(int, int)>();
            for (int r = 0; r < block.Height; r++)
            {
                for (int c = 0; c < block.Width; c++)
                {
                    if (block.Shape[r, c] == 1)
                    {
                        int br = startRow + r;
                        int bc = startCol + c;
                        Grid[br, bc] = 1;
                        placed.Add((br, bc));
                    }
                }
            }
            return placed;
        }

        /// <summary>
        /// Undo a set of placed cells (set them back to 0).
        /// </summary>
        public void UndoPlace(List<(int row, int col)> cells)
        {
            foreach (var (r, c) in cells)
                Grid[r, c] = 0;
        }

        // ─────────────────────────────────────────────────────────
        // LINE CLEARING with undo support
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Clear all full rows and columns.
        /// Returns a ClearResult containing:
        ///   - LinesCleared count
        ///   - List of (row, col) cells that were set to 0 (for undo)
        /// 
        /// IMPORTANT: rows and columns are identified SIMULTANEOUSLY first,
        /// then all identified cells are cleared. This matches Block Blast
        /// behavior where a cell at an intersection of a full row AND full
        /// column is only counted once.
        /// </summary>
        public ClearResult ClearFullLines()
        {
            var cellsCleared = new List<(int row, int col)>();
            bool[] fullRows = new bool[Size];
            bool[] fullCols = new bool[Size];
            int lineCount = 0;

            // Identify full rows
            for (int r = 0; r < Size; r++)
            {
                bool full = true;
                for (int c = 0; c < Size; c++)
                {
                    if (Grid[r, c] == 0) { full = false; break; }
                }
                if (full) { fullRows[r] = true; lineCount++; }
            }

            // Identify full columns
            for (int c = 0; c < Size; c++)
            {
                bool full = true;
                for (int r = 0; r < Size; r++)
                {
                    if (Grid[r, c] == 0) { full = false; break; }
                }
                if (full) { fullCols[c] = true; lineCount++; }
            }

            // Clear all identified cells, recording what was cleared for undo
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if ((fullRows[r] || fullCols[c]) && Grid[r, c] == 1)
                    {
                        Grid[r, c] = 0;
                        cellsCleared.Add((r, c));
                    }
                }
            }

            return new ClearResult { LinesCleared = lineCount, ClearedCells = cellsCleared };
        }

        /// <summary>
        /// Undo a previous ClearFullLines by restoring cleared cells to 1.
        /// </summary>
        public void UndoClear(ClearResult clearResult)
        {
            foreach (var (r, c) in clearResult.ClearedCells)
                Grid[r, c] = 1;
        }

        // ─────────────────────────────────────────────────────────
        // SCORING HELPERS
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Count holes: empty cells surrounded by >= 3 occupied/out-of-bound neighbors.
        /// </summary>
        public int CountHoles()
        {
            int holes = 0;
            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (Grid[r, c] == 0)
                    {
                        int blocked = 0;
                        for (int d = 0; d < 4; d++)
                        {
                            int nr = r + dr[d];
                            int nc = c + dc[d];
                            if (nr < 0 || nr >= Size || nc < 0 || nc >= Size || Grid[nr, nc] == 1)
                                blocked++;
                        }
                        if (blocked >= 3)
                            holes++;
                    }
                }
            }
            return holes;
        }

        /// <summary>
        /// Count fragmented (disconnected) empty regions using flood fill.
        /// </summary>
        public int CountFragmentedRegions()
        {
            bool[,] visited = new bool[Size, Size];
            int regions = 0;

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (Grid[r, c] == 0 && !visited[r, c])
                    {
                        regions++;
                        FloodFill(visited, r, c);
                    }
                }
            }
            return regions;
        }

        private void FloodFill(bool[,] visited, int r, int c)
        {
            var stack = new Stack<(int, int)>();
            stack.Push((r, c));
            visited[r, c] = true;
            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            while (stack.Count > 0)
            {
                var (cr, cc) = stack.Pop();
                for (int d = 0; d < 4; d++)
                {
                    int nr = cr + dr[d];
                    int nc = cc + dc[d];
                    if (nr >= 0 && nr < Size && nc >= 0 && nc < Size
                        && Grid[nr, nc] == 0 && !visited[nr, nc])
                    {
                        visited[nr, nc] = true;
                        stack.Push((nr, nc));
                    }
                }
            }
        }

        /// <summary>
        /// Returns 1 if there is no 3x3 empty space on board, else 0.
        /// </summary>
        public int No3x3SpacePenalty()
        {
            for (int r = 0; r <= Size - 3; r++)
            {
                for (int c = 0; c <= Size - 3; c++)
                {
                    bool allEmpty = true;
                    for (int dr = 0; dr < 3 && allEmpty; dr++)
                    {
                        for (int dc = 0; dc < 3 && allEmpty; dc++)
                        {
                            if (Grid[r + dr, c + dc] == 1)
                                allEmpty = false;
                        }
                    }
                    if (allEmpty) return 0;
                }
            }
            return 1;
        }
    }

    /// <summary>
    /// Result of a ClearFullLines operation, storing what was cleared for undo.
    /// </summary>
    public class ClearResult
    {
        public int LinesCleared { get; set; }
        public List<(int row, int col)> ClearedCells { get; set; } = new();
    }
}
