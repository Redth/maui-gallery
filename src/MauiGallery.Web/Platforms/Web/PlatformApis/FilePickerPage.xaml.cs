using MauiGallery.Features.Samples;

namespace MauiGallery.Features.PlatformApis;

/// <summary>
/// The web build's File picker page. The real page's samples create FilePickerFileType, whose type initializer .NET
/// MAUI's platform-neutral build doesn't implement, so the browser shows this page on every way in (the sidebar, a
/// search result, a link).
/// </summary>
public sealed partial class FilePickerPage : SamplePage
{
    public FilePickerPage(SamplePageServices services)
        : base(services) => InitializeComponent();
}
