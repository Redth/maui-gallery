using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Media;

/// <summary>The Linux build's HybridWebView page: the GTK4 backend has no handler for the control, so it says so.</summary>
public sealed partial class HybridWebViewPage : SamplePage
{
    public HybridWebViewPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/dotnet/maui/user-interface/controls/hybridwebview"));
}
