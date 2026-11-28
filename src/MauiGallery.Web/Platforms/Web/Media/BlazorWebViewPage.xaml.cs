using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Media;

/// <summary>The web build's BlazorWebView page: the control needs a native web view, so it explains the alternative.</summary>
public sealed partial class BlazorWebViewPage : SamplePage
{
    public BlazorWebViewPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/aspnet/core/blazor/hosting-models#blazor-webassembly"));
}
