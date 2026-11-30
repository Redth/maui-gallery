using MauiGallery.Core.Navigation;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Chrome;
using MauiGallery.Features.Home;
using MauiGallery.Features.Samples;
using MauiGallery.Features.Search;
using MauiGallery.Features.Settings;
using MauiGallery.Services;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MauiGallery;

/// <summary>
/// The services, shell and pages every head registers (the app, and the browser and desktop heads that link its
/// code), so a new service or page is registered everywhere at once. Each head's MauiProgram adds only its own.
/// </summary>
public static class GalleryServices
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, GalleryCatalog catalog) => services
        .AddSingleton(catalog)
        .AddSingleton<IThemeService, ThemeService>()
        .AddSingleton<IFavoritesService, FavoritesService>()
        .AddSingleton<IRecentsService, RecentsService>()
        .AddSingleton<ActiveWindowTracker>()
        .AddSingleton<INavigationService, ShellNavigationService>()
        .AddSingleton<IWindowService, WindowService>()
        .AddSingleton<IDialogService, DialogService>()
        .AddSingleton<GalleryWindowFactory>()
        .AddSingleton<DeepLinkRouter>()
        .AddSingleton<SamplePageServices>()
        .AddSingleton<ItemActions>()
        // A head with pages that differ registers its own notes before this; the native platforms have none.
        .TryAddPlatformNotes();

    private static IServiceCollection TryAddPlatformNotes(this IServiceCollection services)
    {
        services.TryAddSingleton<IPlatformNotes, NoPlatformNotes>();
        return services;
    }

    public static IServiceCollection AddShell(this IServiceCollection services) => services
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

    /// <summary>Registers every gallery page with DI and Shell routing, using the catalog id as the route.</summary>
    public static IServiceCollection AddPages(this IServiceCollection services, GalleryCatalog catalog)
    {
        services.AddTransient<CategoryPage>().AddTransient<CategoryViewModel>();
        Routing.RegisterRoute(Routes.Category, typeof(CategoryPage));

        foreach (var item in catalog.Items)
        {
            services.AddTransient(item.PageType);
            Routing.RegisterRoute(item.Id, item.PageType);

            // TODO(maui-bug): some IDs can't be pushed with a relative route; those pages get a second route that can.
            var pushRoute = ItemRoutes.ForPush(item.Id);
            if (pushRoute != item.Id)
            {
                Routing.RegisterRoute(pushRoute, item.PageType);
            }
        }

        return services;
    }
}
