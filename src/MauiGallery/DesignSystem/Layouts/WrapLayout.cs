using Microsoft.Maui.Layouts;

namespace MauiGallery.DesignSystem.Layouts;

/// <summary>
/// Lays out children at their own size from the leading edge, wrapping to a new line when the next one doesn't fit, with
/// even gaps between them and none around the outside. For tags and chips; groups of buttons use <see cref="ActionRow"/>.
/// </summary>
public sealed class WrapLayout : Layout
{
    public static readonly BindableProperty ColumnSpacingProperty =
        BindableProperty.Create(nameof(ColumnSpacing), typeof(double), typeof(WrapLayout), 8d, propertyChanged: Invalidate);

    public static readonly BindableProperty RowSpacingProperty =
        BindableProperty.Create(nameof(RowSpacing), typeof(double), typeof(WrapLayout), 8d, propertyChanged: Invalidate);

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

    protected override ILayoutManager CreateLayoutManager() => new WrapLayoutManager(this);

    private static void Invalidate(BindableObject bindable, object oldValue, object newValue) =>
        ((WrapLayout)bindable).InvalidateMeasure();

    private sealed class WrapLayoutManager(WrapLayout layout) : LayoutManager(layout)
    {
        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            var padding = layout.Padding;
            var available = widthConstraint - padding.HorizontalThickness;
            var (width, height) = Flow(available, arrange: null);
            return new Size(width + padding.HorizontalThickness, height + padding.VerticalThickness);
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            var padding = layout.Padding;
            var origin = new Point(bounds.Left + padding.Left, bounds.Top + padding.Top);
            Flow(bounds.Width - padding.HorizontalThickness, origin);
            return bounds.Size;
        }

        // Places children line by line. Without an origin it only measures; with one, it also arranges each line,
        // centering every child vertically within its line.
        private (double Width, double Height) Flow(double available, Point? arrange)
        {
            var line = new List<(IView View, Size Size)>();
            double x = 0, y = 0, lineHeight = 0, width = 0;

            void EndLine()
            {
                if (arrange is { } origin)
                {
                    var left = 0d;
                    foreach (var (view, size) in line)
                    {
                        view.Arrange(new Rect(origin.X + left, origin.Y + y + ((lineHeight - size.Height) / 2), size.Width, size.Height));
                        left += size.Width + layout.ColumnSpacing;
                    }
                }

                line.Clear();
            }

            foreach (var child in layout)
            {
                if (child.Visibility == Visibility.Collapsed)
                {
                    continue;
                }

                var size = child.Measure(available, double.PositiveInfinity);
                size = new Size(Math.Min(size.Width, available), size.Height);
                if (line.Count > 0 && x + layout.ColumnSpacing + size.Width > available)
                {
                    EndLine();
                    y += lineHeight + layout.RowSpacing;
                    x = 0;
                    lineHeight = 0;
                }

                x += (line.Count > 0 ? layout.ColumnSpacing : 0) + size.Width;
                lineHeight = Math.Max(lineHeight, size.Height);
                width = Math.Max(width, x);
                line.Add((child, size));
            }

            if (line.Count > 0)
            {
                EndLine();
                y += lineHeight;
            }

            return (width, y);
        }
    }
}
