using MauiGallery.Core.Layout;
using Microsoft.Maui.Layouts;

namespace MauiGallery.DesignSystem.Layouts;

/// <summary>
/// Lays out a group of buttons that act together in equal-width columns: one row when the widest button fits its
/// column, otherwise an even grid or a stack that spans the group's width. The group's edges line up with its
/// container at every width, and it never wraps raggedly. See <see cref="ActionRowLayout"/>.
/// </summary>
public sealed class ActionRow : Layout
{
    public static readonly BindableProperty SpacingProperty =
        BindableProperty.Create(nameof(Spacing), typeof(double), typeof(ActionRow), 8d, propertyChanged: Invalidate);

    public static readonly BindableProperty MaximumColumnWidthProperty =
        BindableProperty.Create(nameof(MaximumColumnWidth), typeof(double), typeof(ActionRow), double.PositiveInfinity, propertyChanged: Invalidate);

    /// <summary>The space between buttons, across and down.</summary>
    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    /// <summary>
    /// The widest a column may grow while the buttons share one row, for groups that stand on their own rather than
    /// below a container: the group then starts at the leading edge instead of spanning the width. 0 sizes every column
    /// to the widest button. Infinity, the default, fills the width. A wrapped group always spans the width.
    /// </summary>
    public double MaximumColumnWidth
    {
        get => (double)GetValue(MaximumColumnWidthProperty);
        set => SetValue(MaximumColumnWidthProperty, value);
    }

    protected override ILayoutManager CreateLayoutManager() => new ActionRowLayoutManager(this);

    private static void Invalidate(BindableObject bindable, object oldValue, object newValue) =>
        ((ActionRow)bindable).InvalidateMeasure();

    private sealed class ActionRowLayoutManager(ActionRow row) : LayoutManager(row)
    {
        private readonly List<IView> _visible = [];
        private readonly List<double> _naturalWidths = [];

        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            var padding = row.Padding;
            var available = Math.Max(0, widthConstraint - padding.HorizontalThickness);
            MeasureNaturalWidths();
            if (_visible.Count == 0)
            {
                return new Size(0, padding.VerticalThickness);
            }

            var (columns, itemWidth) = Grid(available);
            var height = 0d;
            for (var start = 0; start < _visible.Count; start += columns)
            {
                var rowHeight = 0d;
                for (var i = start; i < Math.Min(start + columns, _visible.Count); i++)
                {
                    rowHeight = Math.Max(rowHeight, _visible[i].Measure(itemWidth, double.PositiveInfinity).Height);
                }

                height += rowHeight + (start > 0 ? row.Spacing : 0);
            }

            var width = (columns * itemWidth) + ((columns - 1) * row.Spacing);
            return new Size(width + padding.HorizontalThickness, height + padding.VerticalThickness);
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            var padding = row.Padding;
            var available = Math.Max(0, bounds.Width - padding.HorizontalThickness);
            if (_visible.Count != row.Count(c => c.Visibility != Visibility.Collapsed))
            {
                MeasureNaturalWidths();
            }

            if (_visible.Count == 0)
            {
                return bounds.Size;
            }

            var (columns, itemWidth) = Grid(available);
            var left = bounds.Left + padding.Left;
            var y = bounds.Top + padding.Top;
            for (var start = 0; start < _visible.Count; start += columns)
            {
                var end = Math.Min(start + columns, _visible.Count);
                var rowHeight = 0d;
                for (var i = start; i < end; i++)
                {
                    rowHeight = Math.Max(rowHeight, _visible[i].Measure(itemWidth, double.PositiveInfinity).Height);
                }

                for (var i = start; i < end; i++)
                {
                    var x = left + ((i - start) * (itemWidth + row.Spacing));

                    // The last column ends exactly at the row's edge, whatever the pixel rounding of the others.
                    var width = i == end - 1 && columns == end - start
                        ? left + (columns * itemWidth) + ((columns - 1) * row.Spacing) - x
                        : itemWidth;
                    _visible[i].Arrange(new Rect(x, y, width, rowHeight));
                }

                y += rowHeight + row.Spacing;
            }

            return bounds.Size;
        }

        private (int Columns, double ItemWidth) Grid(double available)
        {
            var columns = ActionRowLayout.Columns(_naturalWidths, available, row.Spacing);
            var itemWidth = ActionRowLayout.ItemWidth(available, columns, _visible.Count, row.Spacing, _naturalWidths.Max(), row.MaximumColumnWidth);
            return (columns, itemWidth);
        }

        // A button's natural width is what it asks for with unlimited room; columns are sized from the widest.
        private void MeasureNaturalWidths()
        {
            _visible.Clear();
            _naturalWidths.Clear();
            foreach (var child in row)
            {
                if (child.Visibility == Visibility.Collapsed)
                {
                    continue;
                }

                _visible.Add(child);
                _naturalWidths.Add(Math.Ceiling(child.Measure(double.PositiveInfinity, double.PositiveInfinity).Width));
            }
        }
    }
}
