using AppKit;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

[Register("AppDelegate")]
public sealed class AppDelegate : MacOSMauiApplication
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

public static class Program
{
    private static void Main(string[] args)
    {
        NSApplication.Init();
        NSApplication.SharedApplication.Delegate = new AppDelegate();
        NSApplication.Main(args);
    }
}
