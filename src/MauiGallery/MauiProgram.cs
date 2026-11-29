using CommunityToolkit.Mvvm.Messaging;
using IconFont.Maui.FluentIcons;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Media;
using MauiGallery.Features.NativePower;
using MauiGallery.Features.PlatformApis;
using MauiGallery.Services;
using Microsoft.Maui.Foldable;
#if DEBUG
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
            .UseMauiApp<App>()
            .UseFluentIcons()
            .UseMauiMaps()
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

#if DEBUG
        builder.Logging.AddDebug();
        builder.AddMauiDevFlowAgent();
        builder.AddMauiBlazorDevFlowTools();
#endif

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton(Preferences.Default)
        .AddSingleton(Browser.Default)
        .AddSingleton(Clipboard.Default)
        .AddSingleton(AppInfo.Current)
        .AddSingleton(DeviceInfo.Current)
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
}
