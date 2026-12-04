using Microsoft.Maui.Layouts;

namespace MauiGallery.DesignSystem.Layouts;

/// <summary>
/// Lays children out in equal-width columns. The column count follows the available width, so tiles reflow
/// from one column on a phone to several on a desktop without any breakpoint code in the page.
/// </summary>
// TODO(maui-gap): no stock uniform grid whose column count follows its own width; see docs/maui-gaps.md.
public sealed class AdaptiveGrid : Layout
{
    public static readonly BindableProperty MinItemWidthProperty =
        BindableProperty.Create(nameof(MinItemWidth), typeof(double), typeof(AdaptiveGrid), 260d, propertyChanged: Invalidate);

    public static readonly BindableProperty MaxColumnsProperty =
        BindableProperty.Create(nameof(MaxColumns), typeof(int), typeof(AdaptiveGrid), 4, propertyChanged: Invalidate);

    public static readonly BindableProperty ColumnSpacingProperty =
        BindableProperty.Create(nameof(ColumnSpacing), typeof(double), typeof(AdaptiveGrid), 16d, propertyChanged: Invalidate);

    public static readonly BindableProperty RowSpacingProperty =
        BindableProperty.Create(nameof(RowSpacing), typeof(double), typeof(AdaptiveGrid), 16d, propertyChanged: Invalidate);

    public double MinItemWidth
    {
        get => (double)GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    public int MaxColumns
    {
        get => (int)GetValue(MaxColumnsProperty);
        set => SetValue(MaxColumnsProperty, value);
    }

    public double ColumnSpacing
    {
        get => (double)GetValue(ColumnSpacingProperty);
        set => SetValue(ColumnSpacingProperty, value);
    }

    public double RowSpacing
    {
        get => (double)GetValue(RowSpacingProperty);
        set => SetValue(RowSpacingProperty, value);
    }

    internal int ColumnsFor(double width, int itemCount)
    {
        if (double.IsInfinity(width) || width <= 0)
        {
            return 1;
        }

        var columns = Math.Clamp((int)((width + ColumnSpacing) / (MinItemWidth + ColumnSpacing)), 1, Math.Max(1, MaxColumns));
        if (itemCount <= columns)
        {
            return columns;
        }

        // Balance the rows: four items in three columns become two rows of two rather than three and one.
        var rows = (int)Math.Ceiling(itemCount / (double)columns);
        return (int)Math.Ceiling(itemCount / (double)rows);
    }

    protected override ILayoutManager CreateLayoutManager() => new AdaptiveGridLayoutManager(this);

    private static void Invalidate(BindableObject bindable, object oldValue, object newValue) =>
        ((AdaptiveGrid)bindable).InvalidateMeasure();

    private sealed class AdaptiveGridLayoutManager(AdaptiveGrid grid) : LayoutManager(grid)
    {
        private readonly List<IView> _visible = [];

        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            var padding = grid.Padding;
            var available = widthConstraint - padding.HorizontalThickness;
            CollectVisibleChildren();
            var columns = grid.ColumnsFor(available, _visible.Count);
            var itemWidth = ItemWidth(available, columns);

            var height = 0d;
            for (var start = 0; start < _visible.Count; start += columns)
            {
                var rowHeight = 0d;
                for (var i = start; i < Math.Min(start + columns, _visible.Count); i++)
                {
                    rowHeight = Math.Max(rowHeight, _visible[i].Measure(itemWidth, double.PositiveInfinity).Height);
                }

                height += rowHeight + (start > 0 ? grid.RowSpacing : 0);
            }

            var width = double.IsInfinity(widthConstraint) ? (itemWidth * columns) + padding.HorizontalThickness : widthConstraint;
            return new Size(width, height + padding.VerticalThickness);
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            var padding = grid.Padding;
            var available = bounds.Width - padding.HorizontalThickness;
            CollectVisibleChildren();
            var columns = grid.ColumnsFor(available, _visible.Count);
            var itemWidth = ItemWidth(available, columns);

            var y = bounds.Top + padding.Top;
            for (var start = 0; start < _visible.Count; start += columns)
            {
                var end = Math.Min(start + columns, _visible.Count);
                var rowHeight = 0d;
                for (var i = start; i < end; i++)
                {
                    rowHeight = Math.Max(rowHeight, _visible[i].DesiredSize.Height);
                }

                for (var i = start; i < end; i++)
                {
                    var x = bounds.Left + padding.Left + ((i - start) * (itemWidth + grid.ColumnSpacing));
                    _visible[i].Arrange(new Rect(x, y, itemWidth, rowHeight));
                }

                y += rowHeight + grid.RowSpacing;
            }

            return bounds.Size;
        }

        private void CollectVisibleChildren()
        {
            _visible.Clear();
            for (var i = 0; i < grid.Count; i++)
            {
                if (grid[i].Visibility != Visibility.Collapsed)
                {
                    _visible.Add(grid[i]);
                }
            }
        }

        private double ItemWidth(double available, int columns) =>
            double.IsInfinity(available)
                ? grid.MinItemWidth
                : Math.Max(0, (available - ((columns - 1) * grid.ColumnSpacing)) / columns);
    }
}
