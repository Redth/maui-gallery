using CommunityToolkit.Mvvm.Input;
using MauiGallery.Features.Catalog;
using MauiGallery.Services;
using Microsoft.Extensions.Logging;

namespace MauiGallery.Features.Chrome;

/// <summary>Commands behind the desktop menu bar and its keyboard shortcuts.</summary>
public sealed partial class AppShellViewModel(
    INavigationService navigation,
    IWindowService windows,
    IThemeService theme,
    IBrowser browser,
    ILogger<AppShellViewModel> logger)
{
    private const string RepositoryUrl = "https://github.com/jfversluis/maui-gallery";

    public bool CanOpenWindows => windows.CanOpenWindows;

    [RelayCommand]
    private void NewWindow() => windows.OpenNew();

    [RelayCommand]
    private Task GoToAsync(string route) => navigation.GoToAsync(route);

    [RelayCommand]
    private void SetTheme(ThemePreference preference) => theme.Preference = preference;

    [RelayCommand]
    private Task OpenDocsAsync() => browser.OpenOrLogAsync(new Uri("https://learn.microsoft.com/dotnet/maui/"), logger);

    [RelayCommand]
    private Task OpenRepositoryAsync() => browser.OpenOrLogAsync(new Uri(RepositoryUrl), logger);

    [RelayCommand]
    private Task ReportIssueAsync() => browser.OpenOrLogAsync(new Uri($"{RepositoryUrl}/issues/new"), logger);

    public static string HomeRoute => Routes.Home;

    public static string AllControlsRoute => Routes.AllControls;

    public static string SettingsRoute => Routes.Settings;
}
