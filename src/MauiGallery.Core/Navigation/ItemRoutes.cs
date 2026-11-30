namespace MauiGallery.Core.Navigation;

/// <summary>The Shell routes that push a gallery item onto the current navigation stack.</summary>
// TODO(maui-bug): the alias works around Shell's "shell" route host; remove it once relative routes can use that name.
public static class ItemRoutes
{
    /// <summary>
    /// The host name in .NET MAUI Shell's own URIs (<c>app://shell/...</c>). Shell takes the first segment of a relative
    /// route with this name for that host and throws, so <c>GoToAsync("shell")</c> never opens the page.
    /// </summary>
    public const string ShellRouteHost = "shell";

    private const string ShellItemAlias = "shell-item";

    /// <summary>
    /// Returns the relative route that pushes <paramref name="itemId"/>: the item ID, or, for an ID Shell can't use as
    /// a relative route, an alias that the page is registered under as well.
    /// </summary>
    public static string ForPush(string itemId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemId);
        return string.Equals(itemId, ShellRouteHost, StringComparison.OrdinalIgnoreCase) ? ShellItemAlias : itemId;
    }

    /// <summary>Returns the item ID for a route segment, which is the ID itself or the alias from <see cref="ForPush"/>.</summary>
    public static string ToItemId(string route) =>
        string.Equals(route, ShellItemAlias, StringComparison.OrdinalIgnoreCase) ? ShellRouteHost : route;
}
