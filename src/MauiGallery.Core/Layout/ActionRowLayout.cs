namespace MauiGallery.Core.Layout;

/// <summary>
/// The arrangement rule for a group of buttons that act together, such as the links below a card. The buttons share
/// one row of equal-width columns when the widest fits its column. Otherwise they form an even grid with no button
/// left over (four as two rows of two), or else a stack of one per row; a wrapped group always spans its full width.
/// So the group's edges line up with its container, and it never wraps raggedly or leaves one button on its own.
/// </summary>
public static class ActionRowLayout
{
    /// <summary>The number of columns for <paramref name="naturalWidths"/>.</summary>
    /// <param name="naturalWidths">The width each visible button needs.</param>
    /// <param name="available">The width the group gets.</param>
    /// <param name="spacing">The space between columns.</param>
    public static int Columns(IReadOnlyList<double> naturalWidths, double available, double spacing)
    {
        ArgumentNullException.ThrowIfNull(naturalWidths);
        var count = naturalWidths.Count;
        if (count <= 1 || double.IsInfinity(available))
        {
            return Math.Max(count, 1);
        }

        var widest = naturalWidths.Max();
        for (var columns = count; columns > 1; columns--)
        {
            // Only column counts that fill every row, so no button ends up alone on a row of its own.
            if (count % columns == 0 && widest <= ColumnWidth(available, columns, spacing))
            {
                return columns;
            }
        }

        return 1;
    }

    /// <summary>
    /// The width of each button. On one row, a column grows no wider than <paramref name="maxColumnWidth"/> (but at
    /// least as wide as the widest button), so a group that stands on its own doesn't stretch across a wide page. Once
    /// the group wraps, every row spans the full width.
    /// </summary>
    public static double ItemWidth(double available, int columns, int count, double spacing, double widest, double maxColumnWidth = double.PositiveInfinity)
    {
        if (double.IsInfinity(available))
        {
            return widest;
        }

        var width = ColumnWidth(available, columns, spacing);
        return columns < count ? width : Math.Min(width, Math.Max(maxColumnWidth, widest));
    }

    /// <summary>The width of each of <paramref name="count"/> equal columns in <paramref name="available"/>.</summary>
    public static double ColumnWidth(double available, int count, double spacing) =>
        count <= 0 ? 0 : Math.Max(0, (available - ((count - 1) * spacing)) / count);
}
