using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BlockBlastSolver.ViewModels;

namespace BlockBlastSolver
{
    public partial class MainWindow : Window
    {
        private bool _isPainting;
        private bool _paintValue; // true = set to 1, false = set to 0

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Board_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isPainting = true;
            _paintValue = true; // left click = paint ON
            PaintCellUnderMouse(e);
            BoardControl.CaptureMouse();
        }

        private void Board_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isPainting = true;
            _paintValue = false; // right click = erase
            PaintCellUnderMouse(e);
            BoardControl.CaptureMouse();
        }

        private void Board_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isPainting) return;
            PaintCellUnderMouse(e);
        }

        private void Board_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isPainting = false;
            BoardControl.ReleaseMouseCapture();
        }

        private void PaintCellUnderMouse(MouseEventArgs e)
        {
            var pos = e.GetPosition(BoardControl);
            var hit = VisualTreeHelper.HitTest(BoardControl, pos);
            if (hit?.VisualHit == null) return;

            // Walk up the visual tree to find the Border with a CellViewModel Tag
            var element = hit.VisualHit as DependencyObject;
            while (element != null)
            {
                if (element is System.Windows.Controls.Border border &&
                    border.Tag is CellViewModel cell)
                {
                    cell.IsOccupied = _paintValue;
                    return;
                }
                element = VisualTreeHelper.GetParent(element);
            }
        }
    }
}