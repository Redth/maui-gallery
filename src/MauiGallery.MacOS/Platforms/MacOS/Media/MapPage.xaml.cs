using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Media;

/// <summary>
/// The macOS (AppKit) build's Map page: the backend has no handler for Microsoft.Maui.Controls.Maps yet, so the page
/// explains that instead of showing a control that can't be created.
/// </summary>
public sealed partial class MapPage : SamplePage
{
    public MapPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/dotnet/maui/user-interface/controls/map"));
}
