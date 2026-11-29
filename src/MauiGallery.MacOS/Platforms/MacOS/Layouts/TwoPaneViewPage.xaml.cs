using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Controls.Layouts;

/// <summary>
/// The macOS (AppKit) build's TwoPaneView page: on this backend the control's layout never settles and AppKit ends
/// the app, so the page explains that instead.
/// </summary>
public sealed partial class TwoPaneViewPage : SamplePage
{
    public TwoPaneViewPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/dotnet/maui/user-interface/layouts/twopaneview"));
}
