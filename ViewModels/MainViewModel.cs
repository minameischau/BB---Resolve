using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using System.Windows.Media;
using BlockBlastSolver.Models;
using BlockBlastSolver.Services;

namespace BlockBlastSolver.ViewModels
{
    // ─── Board cell ───────────────────────────────────────────
    public class CellViewModel : INotifyPropertyChanged
    {
        private Brush _background = Brushes.White;
        private bool _isOccupied;

        public int Row { get; }
        public int Col { get; }

        public bool IsOccupied
        {
            get => _isOccupied;
            set { _isOccupied = value; OnPropertyChanged(); UpdateBackground(); }
        }

        public Brush Background
        {
            get => _background;
            set { _background = value; OnPropertyChanged(); }
        }

        public CellViewModel(int row, int col) { Row = row; Col = col; }

        private void UpdateBackground()
        {
            Background = _isOccupied
                ? new SolidColorBrush(Color.FromRgb(75, 85, 99))
                : Brushes.White;
        }

        public void SetHighlight(Brush brush) => Background = brush;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // ─── One cell inside a block thumbnail ────────────────────
    public class BlockThumbnailCell
    {
        public bool IsFilled { get; }
        public Brush Fill { get; }

        public BlockThumbnailCell(bool filled, Brush accent)
        {
            IsFilled = filled;
            Fill = filled ? accent : Brushes.Transparent;
        }
    }

    // ─── Catalog item VM ──────────────────────────────────────
    public class BlockItemViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;
        private int _selectionOrder;

        public BlockDefinition Definition { get; }
        public string Name => Definition.Name;
        public int ThumbnailRows => Definition.Rows;
        public int ThumbnailCols => Definition.Cols;
        public ObservableCollection<BlockThumbnailCell> ThumbnailCells { get; } = new();

        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(BorderBrush)); OnPropertyChanged(nameof(OrderLabel)); }
        }

        public int SelectionOrder
        {
            get => _selectionOrder;
            set { _selectionOrder = value; OnPropertyChanged(); OnPropertyChanged(nameof(OrderLabel)); }
        }

        public string OrderLabel => IsSelected ? SelectionOrder.ToString() : "";

        public Brush BorderBrush => IsSelected
            ? new SolidColorBrush(Color.FromRgb(59, 130, 246))
            : new SolidColorBrush(Color.FromRgb(51, 65, 85));

        public BlockItemViewModel(BlockDefinition def)
        {
            Definition = def;
            var accent = new SolidColorBrush(Color.FromRgb(148, 163, 184)); // slate-400
            for (int r = 0; r < def.Rows; r++)
                for (int c = 0; c < def.Cols; c++)
                    ThumbnailCells.Add(new BlockThumbnailCell(def.Shape[r, c] == 1, accent));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // ─── Main VM ──────────────────────────────────────────────
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly SolverService _solver = new();
        private string _resultText = "";
        private bool _isSolving;
        private bool _canApplyMove;
        private int _totalScore;
        private SolverResult? _lastResult;
        private List<BlockModel>? _lastBlocks;

        public ObservableCollection<CellViewModel> Cells { get; } = new();
        public ObservableCollection<BlockItemViewModel> CatalogBlocks { get; } = new();
        public ObservableCollection<BlockItemViewModel> SelectedBlocks { get; } = new();

        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public bool IsSolving
        {
            get => _isSolving;
            set { _isSolving = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotSolving)); }
        }

        public bool IsNotSolving => !IsSolving;

        public bool CanApplyMove
        {
            get => _canApplyMove;
            set { _canApplyMove = value; OnPropertyChanged(); }
        }

        public int TotalScore
        {
            get => _totalScore;
            set { _totalScore = value; OnPropertyChanged(); }
        }

        public ICommand ToggleCellCommand { get; }
        public ICommand SelectBlockCommand { get; }
        public ICommand ClearSelectionCommand { get; }
        public ICommand SolveCommand { get; }
        public ICommand ClearBoardCommand { get; }
        public ICommand ApplyMoveCommand { get; }

        private static readonly Brush[] PlacementColors =
        {
            new SolidColorBrush(Color.FromRgb(59, 130, 246)),
            new SolidColorBrush(Color.FromRgb(16, 185, 129)),
            new SolidColorBrush(Color.FromRgb(245, 158, 11)),
        };

        public MainViewModel()
        {
            // Board 8×8
            for (int r = 0; r < BoardModel.Size; r++)
                for (int c = 0; c < BoardModel.Size; c++)
                    Cells.Add(new CellViewModel(r, c));

            // Load catalog
            foreach (var def in BlockCatalog.GetAll())
                CatalogBlocks.Add(new BlockItemViewModel(def));

            ToggleCellCommand = new RelayCommand(ToggleCell);
            SelectBlockCommand = new RelayCommand(SelectBlock);
            ClearSelectionCommand = new RelayCommand(_ => ClearSelection());
            SolveCommand = new RelayCommand(async _ => await SolveAsync(), _ => !IsSolving);
            ClearBoardCommand = new RelayCommand(_ => ClearBoard());
            ApplyMoveCommand = new RelayCommand(_ => ApplyMove(), _ => CanApplyMove);
        }

        private void ToggleCell(object? p)
        {
            if (p is CellViewModel cell) cell.IsOccupied = !cell.IsOccupied;
        }

        private void SelectBlock(object? p)
        {
            if (p is not BlockItemViewModel item) return;

            if (item.IsSelected)
            {
                // Deselect
                item.IsSelected = false;
                SelectedBlocks.Remove(item);
                // Re-number remaining
                for (int i = 0; i < SelectedBlocks.Count; i++)
                    SelectedBlocks[i].SelectionOrder = i + 1;
            }
            else
            {
                if (SelectedBlocks.Count >= 3) return; // max 3
                item.IsSelected = true;
                item.SelectionOrder = SelectedBlocks.Count + 1;
                SelectedBlocks.Add(item);
            }
        }

        private void ClearSelection()
        {
            foreach (var item in SelectedBlocks)
                item.IsSelected = false;
            SelectedBlocks.Clear();
        }

        private void ClearBoard()
        {
            foreach (var cell in Cells) cell.IsOccupied = false;
            ResultText = "";
            CanApplyMove = false;
            TotalScore = 0;
            _lastResult = null;
            _lastBlocks = null;
        }

        private async System.Threading.Tasks.Task SolveAsync()
        {
            IsSolving = true;
            ResultText = "Solving...";

            try
            {
                // Board
                var board = new BoardModel();
                foreach (var cell in Cells)
                    board.Grid[cell.Row, cell.Col] = cell.IsOccupied ? 1 : 0;

                // Blocks from selection
                if (SelectedBlocks.Count != 3)
                {
                    ResultText = "⚠️ Please select exactly 3 blocks!";
                    return;
                }

                var blocks = SelectedBlocks.Select(b => b.Definition.ToBlockModel()).ToList();

                var result = await _solver.SolveAsync(board, blocks);

                if (result == null)
                {
                    ResultText = "❌ No valid placement found!";
                    CanApplyMove = false;
                    return;
                }

                _lastResult = result;
                _lastBlocks = blocks;

                // Reset backgrounds
                foreach (var cell in Cells)
                    cell.SetHighlight(cell.IsOccupied
                        ? new SolidColorBrush(Color.FromRgb(75, 85, 99))
                        : Brushes.White);

                // Highlight
                for (int i = 0; i < result.Placements.Count; i++)
                {
                    var p = result.Placements[i];
                    var block = blocks[p.BlockIndex];
                    var color = PlacementColors[i % PlacementColors.Length];

                    for (int dr = 0; dr < block.Height; dr++)
                        for (int dc = 0; dc < block.Width; dc++)
                            if (block.Shape[dr, dc] == 1)
                            {
                                var cell = Cells.FirstOrDefault(c => c.Row == p.Row + dr && c.Col == p.Col + dc);
                                cell?.SetHighlight(color);
                            }
                }

                // Result text
                var sb = new StringBuilder();
                sb.AppendLine($"✅ Best Score: {result.Score}");
                sb.AppendLine($"   Lines Cleared: {result.LinesCleared}");
                sb.AppendLine($"   Holes: {result.Holes}");
                sb.AppendLine($"   Fragmented Regions: {result.FragmentedRegions}");
                sb.AppendLine($"   No 3×3 Penalty: {result.No3x3Penalty}");
                sb.AppendLine();
                sb.AppendLine("Placement Order:");
                for (int i = 0; i < result.Placements.Count; i++)
                {
                    var p = result.Placements[i];
                    string colorName = i switch { 0 => "🔵 Blue", 1 => "🟢 Green", _ => "🟠 Amber" };
                    string blockName = SelectedBlocks[p.BlockIndex].Name;
                    sb.AppendLine($"  {i + 1}. {blockName} → ({p.Row}, {p.Col}) [{colorName}]");
                }
                ResultText = sb.ToString();
                CanApplyMove = true;
            }
            catch (Exception ex)
            {
                ResultText = $"Error: {ex.Message}";
                CanApplyMove = false;
            }
            finally
            {
                IsSolving = false;
            }
        }

        private void ApplyMove()
        {
            if (_lastResult == null || _lastBlocks == null) return;

            // Build board from current cells
            var board = new BoardModel();
            foreach (var cell in Cells)
                board.Grid[cell.Row, cell.Col] = cell.IsOccupied ? 1 : 0;

            // Place blocks one by one and clear lines immediately
            int linesCleared = 0;
            foreach (var p in _lastResult.Placements)
            {
                var block = _lastBlocks[p.BlockIndex];
                board.Place(block, p.Row, p.Col);
                var clearResult = board.ClearFullLines();
                linesCleared += clearResult.LinesCleared;
            }

            // Calculate score
            int moveScore = linesCleared * 100;
            TotalScore += moveScore;

            // Update UI cells from board
            foreach (var cell in Cells)
            {
                cell.IsOccupied = board.Grid[cell.Row, cell.Col] == 1;
            }

            // Result text
            var sb = new StringBuilder();
            sb.AppendLine($"✅ Move applied!");
            sb.AppendLine($"   Lines cleared: {linesCleared} (+{moveScore} pts)");
            sb.AppendLine($"   Total Score: {TotalScore}");
            sb.AppendLine();
            sb.AppendLine("Select 3 new blocks and press Solve.");
            ResultText = sb.ToString();

            // Reset selection for next round
            ClearSelection();
            CanApplyMove = false;
            _lastResult = null;
            _lastBlocks = null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
