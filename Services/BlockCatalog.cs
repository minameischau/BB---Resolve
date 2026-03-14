using System.Collections.Generic;
using BlockBlastSolver.Models;

namespace BlockBlastSolver.Services
{
    /// <summary>
    /// Catalog of all ~25 standard Block Blast shapes.
    /// </summary>
    public static class BlockCatalog
    {
        public static List<BlockDefinition> GetAll()
        {
            return new List<BlockDefinition>
            {
                // === 1x1 ===
                new("1×1", new int[,] { { 1 } }),

                new("X-2-Slash", new int[,]
                {
                    { 0, 1 },
                    { 1, 0 }
                }),
                new("X-2-Backslash", new int[,]
                {
                    { 1, 0 },
                    { 0, 1 }
                }),
                new("X-3-Slash", new int[,]
                {
                    { 0, 0, 1 },
                    { 0, 1, 0 },
                    { 1, 0, 0 }
                }),
                new("X-3-Backslash", new int[,]
                {
                    { 1, 0, 0 },
                    { 0, 1, 0 },
                    { 0, 0, 1 }
                }),

                // === 1xN / Nx1 bars ===
                new("1×2", new int[,] { { 1, 1 } }),
                new("1×3", new int[,] { { 1, 1, 1 } }),
                new("1×4", new int[,] { { 1, 1, 1, 1 } }),
                new("1×5", new int[,] { { 1, 1, 1, 1, 1 } }),
                new("2×1", new int[,] { { 1 }, { 1 } }),
                new("3×1", new int[,] { { 1 }, { 1 }, { 1 } }),
                new("4×1", new int[,] { { 1 }, { 1 }, { 1 }, { 1 } }),
                new("5×1", new int[,] { { 1 }, { 1 }, { 1 }, { 1 }, { 1 } }),

                // === 2×2 square ===
                new("2×2", new int[,] { { 1, 1 }, { 1, 1 } }),

                new("2×3", new int[,] 
                {
                    { 1, 1, 1 },
                    { 1, 1, 1 }
                }),
                new("3×2", new int[,] 
                {
                    { 1, 1 },
                    { 1, 1 },
                    { 1, 1 }
                }),

                // === 3×3 square ===
                new("3×3", new int[,] { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } }),

                // === L-shapes ===
                new("L", new int[,] { { 1, 0 }, { 1, 0 }, { 1, 1 } }),
                new("L-Rev", new int[,] { { 0, 1 }, { 0, 1 }, { 1, 1 } }),
                new("L-Up", new int[,] { { 1, 1 }, { 1, 0 }, { 1, 0 } }),
                new("L-Up-Rev", new int[,] { { 1, 1 }, { 0, 1 }, { 0, 1 } }),

                // === L-shapes (horizontal long foot) ===
                new("L-Down-Left", new int[,] 
                {
                    { 1, 0, 0 },
                    { 1, 1, 1 }
                }),

                new("L-Down-Right", new int[,] 
                {
                    { 0, 0, 1 },
                    { 1, 1, 1 }
                }),
                new("L-Up-Left-Long", new int[,]
                {
                    { 1, 1, 1 },
                    { 1, 0, 0 }
                }),

                new("L-Up-Right-Long", new int[,]
                {
                    { 1, 1, 1 },
                    { 0, 0, 1 }
                }),

                // === Small L (2×2) ===
                new("SmL-1", new int[,] { { 1, 0 }, { 1, 1 } }),
                new("SmL-2", new int[,] { { 0, 1 }, { 1, 1 } }),
                new("SmL-3", new int[,] { { 1, 1 }, { 1, 0 } }),
                new("SmL-4", new int[,] { { 1, 1 }, { 0, 1 } }),

                // === T-shapes ===
                new("T-Down", new int[,] { { 1, 1, 1 }, { 0, 1, 0 } }),
                new("T-Up", new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }),
                new("T-Right", new int[,] { { 1, 0 }, { 1, 1 }, { 1, 0 } }),
                new("T-Left", new int[,] { { 0, 1 }, { 1, 1 }, { 0, 1 } }),

                // === S / Z shapes ===
                new("S", new int[,] { { 0, 1, 1 }, { 1, 1, 0 } }),
                new("Z", new int[,] { { 1, 1, 0 }, { 0, 1, 1 } }),
                new("S-Vertical", new int[,]
                {
                    { 1, 0 },
                    { 1, 1 },
                    { 0, 1 }
                }),
                new("Z-Vertical", new int[,] 
                {
                    { 0, 1 },
                    { 1, 1 },
                    { 1, 0 }
                }),

                // === Big L (3×3 corner) ===
                new("BigL-1", new int[,] { { 1, 0, 0 }, { 1, 0, 0 }, { 1, 1, 1 } }),
                new("BigL-2", new int[,] { { 0, 0, 1 }, { 0, 0, 1 }, { 1, 1, 1 } }),
                new("BigL-3", new int[,] { { 1, 1, 1 }, { 1, 0, 0 }, { 1, 0, 0 } }),
                new("BigL-4", new int[,] { { 1, 1, 1 }, { 0, 0, 1 }, { 0, 0, 1 } }),
            };
        }
    }

    public class BlockDefinition
    {
        public string Name { get; }
        public int[,] Shape { get; }
        public int Rows => Shape.GetLength(0);
        public int Cols => Shape.GetLength(1);

        public BlockDefinition(string name, int[,] shape)
        {
            Name = name;
            Shape = shape;
        }

        public BlockModel ToBlockModel() => new BlockModel(Shape);
    }
}
