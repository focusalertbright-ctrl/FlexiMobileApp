using System.Drawing;
using System.Windows.Forms;

namespace Manishee
{
    public class ChartCanvas : Panel
    {
        public ChartCanvas()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            UpdateStyles();

            BackColor = Color.White;

            Margin = Padding.Empty;
            Padding = Padding.Empty;
        }
    }
}