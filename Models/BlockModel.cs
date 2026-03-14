using System;
using System.Text.Json;

namespace BlockBlastSolver.Models
{
    public class BlockModel
    {
        public int[,] Shape { get; }
        public int Height => Shape.GetLength(0);
        public int Width => Shape.GetLength(1);

        public BlockModel(int[,] shape)
        {
            Shape = shape ?? throw new ArgumentNullException(nameof(shape));
        }

        /// <summary>
        /// Parse a block from JSON string, e.g. "[[1,1],[1,0]]".
        /// </summary>
        public static BlockModel FromJson(string json)
        {
            var jagged = JsonSerializer.Deserialize<int[][]>(json);
            if (jagged == null || jagged.Length == 0)
                throw new ArgumentException("Invalid block JSON.");

            int rows = jagged.Length;
            int cols = jagged[0].Length;
            var shape = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                if (jagged[r].Length != cols)
                    throw new ArgumentException("All rows in a block must have the same length.");
                for (int c = 0; c < cols; c++)
                {
                    shape[r, c] = jagged[r][c] != 0 ? 1 : 0;
                }
            }

            return new BlockModel(shape);
        }
    }
}
