#if DEBUG
namespace MauiGallery.DesignSystem.Components;

/// <summary>Debug-only support for the <c>audit-rtl</c> DevFlow action (see <see cref="Services.RtlAuditActions"/>).</summary>
public partial class ControlExample
{
    internal bool IsRealized => _isRealized;

    /// <summary>
    /// Captures the stage left-to-right twice (to catch animated or still-loading samples), then right-to-left through
    /// the RTL toggle, and switches back. Writes the two images to <paramref name="folder"/>.
    /// </summary>
    internal async Task<RtlAuditResult> AuditRtlAsync(string folder, string name, TimeSpan settle)
    {
        var ltr = await CaptureStageAsync();
        await Task.Delay(settle);
        var ltrAgain = await CaptureStageAsync();

        OnRtlClicked(this, EventArgs.Empty);
        await Task.Delay(settle);
        var rtl = await CaptureStageAsync();
        OnRtlClicked(this, EventArgs.Empty);
        await Task.Delay(settle);

        if (ltr is not null && rtl is not null)
        {
            await File.WriteAllBytesAsync(Path.Combine(folder, name + "-ltr.png"), ltr);
            await File.WriteAllBytesAsync(Path.Combine(folder, name + "-rtl.png"), rtl);
        }

        return new RtlAuditResult(
            name,
            Title,
            ShowRtlToggle,
            Stable: Same(ltr, ltrAgain),
            Identical: Same(ltr, rtl));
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

    private static bool Same(byte[]? a, byte[]? b) => a is not null && b is not null && a.AsSpan().SequenceEqual(b);
}

/// <summary>
/// One example's audit. <see cref="Identical"/> means the RTL toggle changed nothing on screen; it only counts when the
/// example is <see cref="Stable"/>, that is, looked the same in two captures a moment apart.
/// </summary>
internal sealed record RtlAuditResult(string Name, string Title, bool ShowRtlToggle, bool Stable, bool Identical);
#endif
