using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Media;

/// <summary>
/// The macOS (AppKit) build's HybridWebView page: the backend has no HybridWebView handler yet, so the page explains
/// that instead of showing a control that can't be created.
/// </summary>
public sealed partial class HybridWebViewPage : SamplePage
{
    public HybridWebViewPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/dotnet/maui/user-interface/controls/hybridwebview"));
}
