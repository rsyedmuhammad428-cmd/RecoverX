using System;
using System.Windows.Controls;

namespace RecoverX.Desktop.Views
{
    public partial class ScanView : UserControl
    {
        public ScanView()
        {
            InitializeComponent();
            LayoutUpdated += (s, e) => UpdateMinContentHeight();
        }

        // The shortest the page may be before the bottom card would be cut off: the title,
        // the summary, the filters and the recovery card at their real heights, plus the file
        // list at its minimum. Below that, the page scrolls.
        private void UpdateMinContentHeight()
        {
            double min = 0;
            if (ResultsGrid.IsVisible)
            {
                min = RootGrid.RowDefinitions[0].ActualHeight;
                for (int i = 0; i < ResultsGrid.RowDefinitions.Count; i++)
                {
                    var row = ResultsGrid.RowDefinitions[i];
                    min += row.Height.IsStar ? row.MinHeight : row.ActualHeight;
                }
            }
            if (Math.Abs(PagePanel.MinContentHeight - min) > 0.5) PagePanel.MinContentHeight = min;
        }
    }
}
