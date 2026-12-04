using CommunityToolkit.Mvvm.Messaging;
using IconFont.Maui.FluentIcons;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Media;
using MauiGallery.Features.NativePower;
using MauiGallery.Features.PlatformApis;
using MauiGallery.Services;
using Microsoft.Maui.Foldable;
#if BROWSER
using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Platform.Web.Hosting;
#endif
#if DEBUG && !BROWSER
using Microsoft.Extensions.Logging;
using Microsoft.Maui.DevFlow.Agent;
using Microsoft.Maui.DevFlow.Blazor;
#endif

namespace MauiGallery;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        PageLoadTrace.BeginStartup();
        var builder = MauiApp.CreateBuilder();
        builder
#if BROWSER
            // The browser (Platform.Maui.Web): its app host, the browser's Essentials, and Maps drawn by Leaflet.
            .UseMauiAppWeb<App>()
            .UseWebEssentials()
            .UseMauiMapsWeb()
#else
            .UseMauiApp<App>()
            .UseMauiMaps()
#endif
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
            .ConfigureDeepLinks()
            .ConfigureWindowChrome()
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

#if DEBUG && !BROWSER
        // DevFlow and BlazorWebView have no browser build.
        builder.Logging.AddDebug();
        builder.AddMauiDevFlowAgent();
        builder.AddMauiBlazorDevFlowTools();
#endif

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

#if BROWSER
    // UseWebEssentials registers the browser's Preferences, Browser, Clipboard, AppInfo and DeviceInfo, and .NET MAUI
    // connects their static facades when the app is built, so only the messenger and the browser's page notes are
    // registered here.
    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default)
        .AddSingleton<IPlatformNotes, WebPlatformNotes>();
#else
    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton(Preferences.Default)
        .AddSingleton(Browser.Default)
        .AddSingleton(Clipboard.Default)
        .AddSingleton(AppInfo.Current)
        .AddSingleton(DeviceInfo.Current)
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
#endif
}
