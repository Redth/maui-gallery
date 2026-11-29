using MauiGallery.Features.Samples;

namespace MauiGallery.Features.PlatformApis;

/// <summary>
/// The Linux build's Permissions page. The real page checks every permission when it appears, and the GTK4 backend's
/// Permissions throw (ending the app), so Linux shows this page on every way in (the sidebar, a search result, a link).
/// </summary>
public sealed partial class PermissionsPage : SamplePage
{
    public PermissionsPage(SamplePageServices services)
        : base(services) => InitializeComponent();
}
