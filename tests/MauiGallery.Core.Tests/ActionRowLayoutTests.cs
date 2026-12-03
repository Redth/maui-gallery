using MauiGallery.Core.Layout;

namespace MauiGallery.Core.Tests;

public sealed class ActionRowLayoutTests
{
    [Theory]
    [InlineData(new[] { 160d, 150d, 140d }, 720, 8, 3)]          // Settings on a desktop: one row
    [InlineData(new[] { 160d, 150d, 140d }, 343, 8, 1)]          // On a phone: stacked, not two and one left over
    [InlineData(new[] { 100d, 100d, 100d, 100d }, 343, 8, 2)]    // Four as two rows of two
    [InlineData(new[] { 200d, 60d, 60d, 60d }, 450, 8, 2)]       // The widest button decides, not the total
    [InlineData(new[] { 160d, 150d }, 300, 8, 1)]
    [InlineData(new[] { 400d }, 100, 8, 1)]
    [InlineData(new double[0], 100, 8, 1)]
    [InlineData(new[] { 160d, 150d }, double.PositiveInfinity, 8, 2)]
    public void ChoosesColumnsThatFillEveryRow(double[] widths, double available, double spacing, int expected) =>
        Assert.Equal(expected, ActionRowLayout.Columns(widths, available, spacing));

    [Theory]
    [InlineData(720, 3, 3, 8, 160, double.PositiveInfinity, 234.666667)] // Equal columns fill the row
    [InlineData(900, 2, 2, 12, 150, 200, 200)]                            // Capped on a wide window
    [InlineData(900, 3, 3, 8, 130, 0, 130)]                               // A cap of 0 hugs the widest button
    [InlineData(900, 2, 2, 12, 260, 200, 260)]                            // The cap never squeezes a button
    [InlineData(343, 1, 3, 8, 160, 0, 343)]                               // Wrapped: spans the width, cap or not
    [InlineData(343, 2, 4, 8, 100, 0, 167.5)]
    [InlineData(double.PositiveInfinity, 2, 2, 8, 150, 200, 150)]
    public void SizesButtons(double available, int columns, int count, double spacing, double widest, double cap, double expected) =>
        Assert.Equal(expected, ActionRowLayout.ItemWidth(available, columns, count, spacing, widest, cap), 4);
}
