using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BlockBlastSolver.Models;

namespace BlockBlastSolver.Services
{
    public class SolverService
    {
        private SolverResult? _bestResult;
        private long _statesExplored;
        private long _validPlacements;
        private long _solutionsFound;

        /// <summary>
        /// Giải 3 blocks bằng DFS sử dụng Stack-based mutation thay vì clone board.
        /// Thử tất cả 6 hoán vị của 3 blocks.
        /// </summary>
        public Task<SolverResult?> SolveAsync(BoardModel board, List<BlockModel> blocks)
        {
            return Task.Run(() => Solve(board, blocks));
        }

        public SolverResult? Solve(BoardModel board, List<BlockModel> blocks)
        {
            if (blocks.Count != 3)
                throw new ArgumentException("Exactly 3 blocks are required.");

            _bestResult = null;
            _statesExplored = 0;
            _validPlacements = 0;
            _solutionsFound = 0;

            var permutations = GetPermutations(new[] { 0, 1, 2 });

            foreach (var perm in permutations)
            {
                var orderedBlocks = new List<BlockModel>
                {
                    blocks[perm[0]],
                    blocks[perm[1]],
                    blocks[perm[2]]
                };
                
                var placements = new List<BlockPlacement>();
                var boardClone = board.Clone(); // Copy 1 lần duy nhất cho mỗi permutation path
                
                DFS(boardClone, orderedBlocks, perm, 0, placements, 0);
            }

            // Gắn counter vào result để UI/Debug có thể xem
            if (_bestResult != null)
            {
                _bestResult.StatesExplored = _statesExplored;
                _bestResult.ValidPlacements = _validPlacements;
                _bestResult.SolutionsFound = _solutionsFound;
            }

            Debug.WriteLine($"[Solver] States explored: {_statesExplored}");
            Debug.WriteLine($"[Solver] Valid placements (depth sum): {_validPlacements}");
            Debug.WriteLine($"[Solver] Solutions found: {_solutionsFound}");
            Debug.WriteLine($"[Solver] Best result score: {_bestResult?.Score}");

            return _bestResult;
        }

        private void DFS(BoardModel board, List<BlockModel> orderedBlocks, int[] perm,
                         int depth, List<BlockPlacement> placements, int totalLinesCleared)
        {
            _statesExplored++;

            if (depth == 3)
            {
                // Đã đặt thành công cả 3 khối => ghi nhận 1 valid solution
                _solutionsFound++;

                int holes = board.CountHoles();
                int fragmented = board.CountFragmentedRegions();
                int no3x3 = board.No3x3SpacePenalty();

                int score = 100 * totalLinesCleared
                          - 10 * holes
                          - 5 * fragmented
                          - 20 * no3x3;

                bool isBetter = false;

                if (_bestResult == null)
                {
                    isBetter = true; // Giải pháp đầu tiên luôn được nhận
                }
                else
                {
                    // Ưu tiên cao nhất: Lời giải có ăn điểm (Clear >= 1 line) so với Không ăn điểm (0 line)
                    if (totalLinesCleared > 0 && _bestResult.LinesCleared == 0)
                    {
                        isBetter = true;
                    }
                    else if (totalLinesCleared == 0 && _bestResult.LinesCleared > 0)
                    {
                        isBetter = false;
                    }
                    else
                    {
                        // Cùng break lines (hoặc cùng = 0) thì đọ score
                        isBetter = score > _bestResult.Score;
                    }
                }

                if (isBetter)
                {
                    _bestResult = new SolverResult
                    {
                        Score = score,
                        LinesCleared = totalLinesCleared,
                        Holes = holes,
                        FragmentedRegions = fragmented,
                        No3x3Penalty = no3x3,
                        FinalBoard = (int[,])board.Grid.Clone(), // Chỉ clone khi tìm ra best
                        Placements = new List<BlockPlacement>(placements)
                    };
                }
                return; // Backtrack
            }

            var block = orderedBlocks[depth];
            int maxRow = BoardModel.Size - block.Height;
            int maxCol = BoardModel.Size - block.Width;

            for (int r = 0; r <= maxRow; r++)
            {
                for (int c = 0; c <= maxCol; c++)
                {
                    if (board.CanPlace(block, r, c))
                    {
                        _validPlacements++;

                        // 1. STACK-BASED MUTATION: Place
                        var placedCells = board.Place(block, r, c);
                        
                        // 2. SIMULATE CLEAR LINE NGAY SAU KHI PLACE
                        var clearResult = board.ClearFullLines();

                        placements.Add(new BlockPlacement
                        {
                            BlockIndex = perm[depth],
                            Row = r,
                            Col = c
                        });

                        // 3. DFS TẦNG TIẾP THEO
                        DFS(board, orderedBlocks, perm, depth + 1, 
                            placements, totalLinesCleared + clearResult.LinesCleared);

                        // 4. UNDO CHÍNH XÁC (ngược thứ tự: Undo Clear -> Undo Place -> Bỏ placement)
                        placements.RemoveAt(placements.Count - 1);
                        board.UndoClear(clearResult);
                        board.UndoPlace(placedCells);
                    }
                }
            }
        }

        private static List<int[]> GetPermutations(int[] items)
        {
            var result = new List<int[]>();
            Permute(items, 0, result);
            return result;
        }

        private static void Permute(int[] arr, int start, List<int[]> result)
        {
            if (start == arr.Length)
            {
                result.Add((int[])arr.Clone());
                return;
            }
            for (int i = start; i < arr.Length; i++)
            {
                (arr[start], arr[i]) = (arr[i], arr[start]);
                Permute(arr, start + 1, result);
                (arr[start], arr[i]) = (arr[i], arr[start]);
            }
        }
    }
}
