using CommunityToolkit.Mvvm.Messaging;
using IconFont.Maui.FluentIcons;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Media;
using MauiGallery.Features.NativePower;
using MauiGallery.Features.PlatformApis;
using MauiGallery.Services;
using Microsoft.Maui.Foldable;
using Microsoft.Maui.Platforms.Linux.Gtk4.Essentials.Hosting;
using Microsoft.Maui.Platforms.Linux.Gtk4.Hosting;
#if DEBUG
using Microsoft.Extensions.Logging;
using Microsoft.Maui.DevFlow.Agent.Gtk;
using Microsoft.Maui.DevFlow.Blazor.Gtk;
#endif

namespace MauiGallery;

/// <summary>
/// The Linux head's startup: the app's MauiProgram, with UseMauiAppLinuxGtk4 in place of UseMauiApp and the GTK4
/// backend's Essentials, and without Maps, which the backend has no handler for.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        PageLoadTrace.BeginStartup();
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiAppLinuxGtk4<App>()
            .AddLinuxGtk4Essentials()
            .UseFluentIcons()
            .UseFoldable()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter-Regular.ttf", "Inter");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("Inter-Bold.ttf", "InterBold");
                fonts.AddFont("CascadiaCode-Regular.ttf", "CascadiaCode");
            })
            .ConfigureMauiHandlers(_ => BorderlessEntry.Register())
            .UseNativePowerSamples()
            .UsePlatformApisCoreSamples()
            .UsePlatformApisDeviceSamples()
            .UseMediaSamples();

        var catalog = new GalleryCatalog();
        builder.Services
            .AddPlatformServices()
            .AddAppServices(catalog)
            .AddShell()
            .AddPages(catalog);

#if DEBUG
        builder.Logging.AddDebug();
        builder.AddMauiDevFlowAgent();
        builder.AddMauiBlazorDevFlowTools();
#endif

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    // AddLinuxGtk4Essentials registers the Essentials services (IPreferences, IBrowser, IClipboard, IAppInfo,
    // IDeviceInfo and the rest), and .NET MAUI points the static Default instances at them when the app is built. So
    // only the messenger and the Linux page notes are registered here; GalleryServices registers the rest.
    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default)
        .AddSingleton<IPlatformNotes, LinuxPlatformNotes>();
}
