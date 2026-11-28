using Microsoft.AspNetCore.Components.WebView.Maui;
using GtkBlazorWebViewHandler = Microsoft.Maui.Platforms.Linux.Gtk4.BlazorWebView.BlazorWebViewHandler;

namespace MauiGallery.Features.Media;

public static partial class MediaSamples
{
    // .NET MAUI has no BlazorWebView handler of its own on Linux: the GTK4 backend's draws it with WebKitGTK.
    static partial void ConfigureBlazorWebView(IMauiBlazorWebViewBuilder builder) =>
        builder.UsePlatformHandler<GtkBlazorWebViewHandler>();
}
