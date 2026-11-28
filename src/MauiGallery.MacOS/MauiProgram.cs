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
using Microsoft.Maui.Foldable;
using Microsoft.Maui.Platforms.MacOS.Essentials;
using Microsoft.Maui.Platforms.MacOS.Hosting;
#if DEBUG
using Microsoft.Extensions.Logging;
using Microsoft.Maui.DevFlow.Agent;
using Microsoft.Maui.DevFlow.Blazor;
#endif

namespace MauiGallery;

/// <summary>
/// The macOS (AppKit) head's startup: the app's MauiProgram, with UseMauiAppMacOS in place of UseMauiApp, and the
/// AppKit backends for Essentials and BlazorWebView.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        PageLoadTrace.BeginStartup();
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiAppMacOS<App>()
            .AddMacOSEssentials()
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
            .UseMediaSamples()
            // After UseMediaSamples: its AddMauiBlazorWebView registers .NET MAUI's own BlazorWebView handler, which
            // has no AppKit implementation, and this selects the backend's instead.
            .AddMacOSBlazorWebView();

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

    // Preferences, Browser, Clipboard, AppInfo and DeviceInfo come from AddMacOSEssentials: the static facades only
    // reach the AppKit implementations once the app is built.
    private static IServiceCollection AddPlatformServices(this IServiceCollection services) => services
        .AddSingleton<IMessenger>(WeakReferenceMessenger.Default);

    private static IServiceCollection AddAppServices(this IServiceCollection services, GalleryCatalog catalog) => services
        .AddSingleton(catalog)
        .AddSingleton<IThemeService, ThemeService>()
        .AddSingleton<IFavoritesService, FavoritesService>()
        .AddSingleton<IRecentsService, RecentsService>()
        .AddSingleton<ActiveWindowTracker>()
        .AddSingleton<INavigationService, ShellNavigationService>()
        .AddSingleton<IWindowService, WindowService>()
        .AddSingleton<IDialogService, DialogService>()
        .AddSingleton<IPlatformNotes, MacOSPlatformNotes>()
        .AddSingleton<GalleryWindowFactory>()
        .AddSingleton<DeepLinkRouter>()
        .AddSingleton<SamplePageServices>()
        .AddSingleton<ItemActions>();

    private static IServiceCollection AddShell(this IServiceCollection services) => services
        .AddTransient<AppShell>()
        .AddTransient<AppShellViewModel>()
        .AddTransient<SidebarView>()
        .AddTransient<Func<SidebarView>>(services => services.GetRequiredService<SidebarView>)
        .AddTransient<SidebarViewModel>()
        .AddTransient<HomePage>()
        .AddTransient<HomeViewModel>()
        .AddTransient<AllControlsPage>()
        .AddTransient<AllControlsViewModel>()
        .AddTransient<SearchPage>()
        .AddTransient<SearchViewModel>()
        .AddTransient<SettingsPage>()
        .AddTransient<SettingsViewModel>();

    private static IServiceCollection AddPages(this IServiceCollection services, GalleryCatalog catalog)
    {
        services.AddTransient<CategoryPage>().AddTransient<CategoryViewModel>();
        Routing.RegisterRoute(Routes.Category, typeof(CategoryPage));

        foreach (var item in catalog.Items)
        {
            services.AddTransient(item.PageType);
            Routing.RegisterRoute(item.Id, item.PageType);
        }

        return services;
    }
}
