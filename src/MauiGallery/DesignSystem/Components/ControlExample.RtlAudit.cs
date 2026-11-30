#if DEVFLOW
namespace MauiGallery.DesignSystem.Components;

/// <summary>Support for the Debug-only <c>audit-rtl</c> DevFlow action (see <see cref="Services.RtlAuditActions"/>).</summary>
public partial class ControlExample
{
    internal bool IsRealized => _isRealized;

    /// <summary>
    /// Captures the stage left-to-right twice (to catch animated or still-loading samples), then right-to-left, through
    /// the same code as the RTL toggle, and restores the stage's direction. Writes the images to <paramref name="folder"/>.
    /// </summary>
    internal async Task<RtlAuditResult> AuditRtlAsync(string folder, string name, TimeSpan settle)
    {
        var original = StageHost.FlowDirection;
        var ltrPath = Path.Combine(folder, name + "-ltr.png");
        var rtlPath = Path.Combine(folder, name + "-rtl.png");
        File.Delete(ltrPath);
        File.Delete(rtlPath);

        // Platforms such as Android capture what's on screen, so the stage must be in view and drawn.
        if (FindParentScrollView() is { } scrollView)
        {
            await scrollView.ScrollToAsync(StageHost, ScrollToPosition.Start, animated: false).WaitAsync(TimeSpan.FromSeconds(5));
            await Task.Delay(settle);
        }

        byte[]? ltr, ltrAgain, rtl;
        try
        {
            await SetStageRtlAsync(false, settle);
            ltr = await CaptureStageAsync();
            await Task.Delay(settle);
            ltrAgain = await CaptureStageAsync();
            await SetStageRtlAsync(true, settle);
            rtl = await CaptureStageAsync();
        }
        finally
        {
            // Back through the toggle, so its label matches, then to the inherited direction it started with.
            await SetStageRtlAsync(original == FlowDirection.RightToLeft, settle);
            StageHost.FlowDirection = original;
        }

        var captured = ltr is not null && ltrAgain is not null && rtl is not null;
        if (captured)
        {
            await File.WriteAllBytesAsync(ltrPath, ltr!);
            await File.WriteAllBytesAsync(rtlPath, rtl!);
        }

        return new RtlAuditResult(
            name,
            Title,
            ShowRtlToggle,
            captured,
            Stable: captured && ltr.AsSpan().SequenceEqual(ltrAgain),
            Identical: captured && ltr.AsSpan().SequenceEqual(rtl));
    }

    // Goes through the RTL toggle's own code. The stage starts out inheriting its direction (MatchParent), which the
    // toggle treats as left-to-right, so compare against the explicit values.
    private async Task SetStageRtlAsync(bool rtl, TimeSpan settle)
    {
        var target = rtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        for (var i = 0; i < 2 && StageHost.FlowDirection != target; i++)
        {
            OnRtlClicked(this, EventArgs.Empty);
            await Task.Delay(settle);
        }
    }

    private ScrollView? FindParentScrollView()
    {
        for (var parent = Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is ScrollView scrollView)
            {
                return scrollView;
            }
        }

        return null;
    }

    private async Task<byte[]?> CaptureStageAsync()
    {
        if (await StageHost.CaptureAsync() is not { } screenshot)
        {
            return null;
        }

        await using var stream = await screenshot.OpenReadAsync(ScreenshotFormat.Png);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);
        return buffer.ToArray();
    }
}

/// <summary>
/// One example's audit. <see cref="Identical"/> means the stage looked the same in both directions; it only says
/// something when the example was <see cref="Stable"/> (the same in two left-to-right captures a moment apart), and
/// only for the current options, window size and platform.
/// </summary>
internal sealed record RtlAuditResult(string Name, string Title, bool ShowRtlToggle, bool Captured, bool Stable, bool Identical);
#endif
