using System;
using System.Windows;
using System.Windows.Controls;

namespace RecoverX.Desktop.Views
{
    /// <summary>
    /// Hosts a page inside a ScrollViewer. The child is laid out to exactly fill the visible
    /// height (so star rows stretch and the file list keeps virtualizing), but never shorter
    /// than its own minimum size: when the window is too small, the page grows and the
    /// ScrollViewer shows a scroll bar instead of clipping the controls at the bottom.
    /// </summary>
    public class ViewportFillPanel : Decorator
    {
        public static readonly DependencyProperty ViewportHeightProperty = DependencyProperty.Register(
            nameof(ViewportHeight), typeof(double), typeof(ViewportFillPanel),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public double ViewportHeight
        {
            get { return (double)GetValue(ViewportHeightProperty); }
            set { SetValue(ViewportHeightProperty, value); }
        }

        protected override Size MeasureOverride(Size constraint)
        {
            if (Child == null) return new Size();
            double height = ViewportHeight;
            if (double.IsNaN(height) || height <= 0)
                height = double.IsInfinity(constraint.Height) ? 600 : constraint.Height;
            Child.Measure(new Size(constraint.Width, height));
            // A Grid reports its minimum (Auto rows + MinHeight of star rows) even when that
            // exceeds the height it was given; use it so nothing is cut off.
            return new Size(Child.DesiredSize.Width, Math.Max(height, Child.DesiredSize.Height));
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            Child?.Arrange(new Rect(arrangeSize));
            return arrangeSize;
        }
    }
}
