using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MauiGallery.Services;
using Microsoft.Extensions.Logging;

namespace MauiGallery.Features.Settings;

public sealed partial class SettingsViewModel : ObservableObject, IRecipient<ThemePreferenceChangedMessage>
{
    private const string RepositoryUrl = "https://github.com/jfversluis/maui-gallery";

    private readonly IThemeService _themeService;
    private readonly IBrowser _browser;
    private readonly ILogger<SettingsViewModel> _logger;

    public SettingsViewModel(
        IThemeService themeService,
        IBrowser browser,
        IAppInfo appInfo,
        IDeviceInfo deviceInfo,
        IMessenger messenger,
        ILogger<SettingsViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(themeService);
        ArgumentNullException.ThrowIfNull(appInfo);
        ArgumentNullException.ThrowIfNull(deviceInfo);
        ArgumentNullException.ThrowIfNull(messenger);

        _themeService = themeService;
        _browser = browser;
        _logger = logger;
        Theme = themeService.Preference;
        AppVersion = $"{appInfo.VersionString} ({appInfo.BuildString})";
        DotNetVersion = Environment.Version.ToString();
        MauiVersion = InformationalVersion(typeof(MauiApp).Assembly);
        PlatformDescription = $"{deviceInfo.Platform} {deviceInfo.VersionString} · {deviceInfo.Idiom}";
        messenger.Register(this);
    }

    public static IReadOnlyList<ThemePreference> ThemeOptions { get; } = Enum.GetValues<ThemePreference>();

    [ObservableProperty]
    public partial ThemePreference Theme { get; set; }

    public string AppVersion { get; }

    public string DotNetVersion { get; }

    public string MauiVersion { get; }

    public string PlatformDescription { get; }

    public IReadOnlyList<LicenseNotice> Notices { get; } =
    [
        new("Inter", "SIL Open Font License 1.1", new("https://github.com/rsms/inter/blob/master/LICENSE.txt")),
        new("Cascadia Code", "SIL Open Font License 1.1", new("https://github.com/microsoft/cascadia-code/blob/main/LICENSE")),
        new("Fluent UI System Icons", "MIT License", new("https://github.com/microsoft/fluentui-system-icons/blob/main/LICENSE")),
        new("IconFont.Maui.FluentIcons", "MIT License", new("https://github.com/jfversluis/IconFont.Maui.FluentIcons")),
        new("CommunityToolkit.Mvvm", "MIT License", new("https://github.com/CommunityToolkit/dotnet/blob/main/License.md")),
#if WEB
        // The browser build runs on the Platform.Maui.Web backend, whose Map handler draws with Leaflet.
        new("Platform.Maui.Web", "MIT License", new("https://github.com/shinyorg/mauiplatforms/blob/main/LICENSE")),
        new("Leaflet", "BSD 2-Clause License", new("https://github.com/Leaflet/Leaflet/blob/main/LICENSE")),
        new("Leaflet.markercluster", "MIT License", new("https://github.com/Leaflet/Leaflet.markercluster/blob/main/MIT-LICENCE.txt")),
#endif
    ];

    /// <summary>Keeps the radio buttons in sync when the theme changes from the menu bar or another window.</summary>
    public void Receive(ThemePreferenceChangedMessage message) => Theme = message.Preference;

    partial void OnThemeChanged(ThemePreference value) => _themeService.Preference = value;

    [RelayCommand]
    private Task OpenRepositoryAsync() => OpenAsync(RepositoryUrl);

    [RelayCommand]
    private Task ReportIssueAsync() => OpenAsync($"{RepositoryUrl}/issues/new");

    [RelayCommand]
    private Task OpenPrivacyPolicyAsync() => OpenAsync($"{RepositoryUrl}/blob/main/docs/privacy.md");

    [RelayCommand]
    private Task OpenNoticeAsync(LicenseNotice notice) => _browser.OpenOrLogAsync(notice.Url, _logger);

    private Task OpenAsync(string url) => _browser.OpenOrLogAsync(new Uri(url), _logger);

    private static string InformationalVersion(Assembly assembly)
    {
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? assembly.GetName().Version?.ToString()
            ?? "unknown";
        var metadataStart = version.IndexOf('+', StringComparison.Ordinal);
        return metadataStart > 0 ? version[..metadataStart] : version;
    }
}
