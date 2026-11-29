using CommunityToolkit.Mvvm.Messaging;
using IconFont.Maui.FluentIcons;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Chrome;
using MauiGallery.Features.Home;
using MauiGallery.Features.Media;
using MauiGallery.Features.NativePower;
using MauiGallery.Features.PlatformApis;
using MauiGallery.Features.Samples;
using MauiGallery.Features.Search;
using MauiGallery.Features.Settings;
using MauiGallery.Services;
using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Foldable;
using Microsoft.Maui.Platform.Web.Hosting;

namespace MauiGallery;

/// <summary>
/// The web head's startup: the app's MauiProgram, with UseMauiAppWeb in place of UseMauiApp, the web backends for
/// Essentials and Maps, and without BlazorWebView and DevFlow, which have no browser build.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        PageLoadTrace.BeginStartup();
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiAppWeb<App>()
            .UseWebEssentials()
            .UseMauiMapsWeb()
            .UseFoldable()
            .UseFluentIcons()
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

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    // UseWebEssentials registers the browser's Preferences, Browser, Clipboard, AppInfo and DeviceInfo, and .NET MAUI
    // connects their static facades when the app is built, so only the messenger and the browser's page notes are
    // registered here; GalleryServices registers the rest.
    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default)
        .AddSingleton<IPlatformNotes, WebPlatformNotes>();
}
