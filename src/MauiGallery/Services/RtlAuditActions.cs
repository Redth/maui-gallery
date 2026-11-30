#if DEVFLOW
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using MauiGallery.Core.Navigation;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using Microsoft.Maui.DevFlow.Agent.Core;

namespace MauiGallery.Services;

/// <summary>
/// Debug-only DevFlow actions that check whether each example's RTL toggle changes anything: they capture every stage
/// in both directions and compare the images. See CONTRIBUTING.md.
/// </summary>
public static class RtlAuditActions
{
    [DevFlowAction("list-sample-ids", Description = "Lists the id of every gallery item, comma-separated")]
    public static string ListSampleIds() =>
        string.Join(",", IPlatformApplication.Current!.Services.GetRequiredService<GalleryCatalog>().Items.Select(i => i.Id));

    [DevFlowAction("audit-rtl", Description = "Opens a gallery item, captures each example's stage left-to-right and right-to-left, and reports which look the same")]
    public static async Task<string> AuditRtl(
        [Description("Gallery item id, for example 'button'")] string itemId,
        [Description("Milliseconds to wait for a layout to settle")] int settleMs = 600)
    {
        var folder = Path.Combine(FileSystem.AppDataDirectory, "rtl-audit");
        Directory.CreateDirectory(folder);

        var shell = Shell.Current;
        var page = await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await shell.GoToAsync($"{Routes.AllControls}/{ItemRoutes.ForPush(itemId)}", animate: false);
            return shell.CurrentPage;
        });

        var examples = await WaitForExamplesAsync(page, TimeSpan.FromSeconds(20));

        // Lets images and web content load.
        await Task.Delay(1500);

        var results = new List<RtlAuditResult>();
        for (var i = 0; i < examples.Count; i++)
        {
            if (await MainThread.InvokeOnMainThreadAsync(() => shell.CurrentPage) != page)
            {
                throw new InvalidOperationException($"The page for {itemId} closed during the audit.");
            }

            var example = examples[i];
            var name = $"{itemId}-{i}";
            results.Add(await MainThread.InvokeOnMainThreadAsync(() =>
                example.AuditRtlAsync(folder, name, TimeSpan.FromMilliseconds(settleMs))));
        }

        return JsonSerializer.Serialize(new RtlAuditReport(itemId, folder, results), RtlAuditJsonContext.Default.RtlAuditReport);
    }

    private static async Task<IReadOnlyList<ControlExample>> WaitForExamplesAsync(Page page, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var examples = await MainThread.InvokeOnMainThreadAsync(() =>
                page.GetVisualTreeDescendants().OfType<ControlExample>().ToList());
            if (examples.Count > 0 && await MainThread.InvokeOnMainThreadAsync(() => examples.All(e => e.IsRealized)))
            {
                return examples;
            }

            await Task.Delay(250);
        }

        throw new TimeoutException($"The examples on {page.GetType().Name} weren't ready after {timeout.TotalSeconds} s.");
    }
}

internal sealed record RtlAuditReport(string ItemId, string Folder, IReadOnlyList<RtlAuditResult> Results);

[JsonSerializable(typeof(RtlAuditReport))]
internal sealed partial class RtlAuditJsonContext : JsonSerializerContext;
#endif
