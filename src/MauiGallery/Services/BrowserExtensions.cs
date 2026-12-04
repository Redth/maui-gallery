using Microsoft.Extensions.Logging;

namespace MauiGallery.Services;

/// <summary>Opens the app's own links (docs, repository, licenses) without letting a platform failure crash the app.</summary>
public static partial class BrowserExtensions
{
    /// <summary>Opens <paramref name="uri"/> in the system browser, and logs instead of throwing when that fails.</summary>
    public static async Task OpenOrLogAsync(this IBrowser browser, Uri uri, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(browser);

        try
        {
            await browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
        }
        catch (Exception ex)
        {
            LogOpenFailed(logger, ex, uri);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Opening '{Uri}' failed")]
    private static partial void LogOpenFailed(ILogger logger, Exception exception, Uri uri);
}
