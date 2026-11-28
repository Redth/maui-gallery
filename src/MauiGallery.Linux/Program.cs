using Microsoft.Maui.Platforms.Linux.Gtk4.BlazorWebView;
using Microsoft.Maui.Platforms.Linux.Gtk4.Platform;

namespace MauiGallery;

public sealed class Program : GtkMauiApplication
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public static void Main(string[] args)
    {
        // WebKitGTK must be set up before GTK starts, for the BlazorWebView and WebView samples.
        GtkBlazorWebView.InitializeWebKit();
        new Program().Run(args);
    }
}
