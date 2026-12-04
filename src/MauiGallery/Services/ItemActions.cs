using CommunityToolkit.Mvvm.Input;
using MauiGallery.Core.Catalog;
using MauiGallery.Core.Navigation;
using Microsoft.Extensions.Logging;

namespace MauiGallery.Services;

/// <summary>Actions offered in the context menu of every gallery item card.</summary>
public sealed partial class ItemActions(
    INavigationService navigation,
    IWindowService windows,
    IFavoritesService favorites,
    IClipboard clipboard,
    ILogger<ItemActions> logger)
{
    public bool CanOpenWindows => windows.CanOpenWindows;

    public bool IsFavorite(GalleryItem item) => favorites.IsFavorite(item.Id);

    [RelayCommand]
    private Task OpenAsync(GalleryItem item) => navigation.GoToItemAsync(item.Id);

    [RelayCommand]
    private void OpenInNewWindow(GalleryItem item) => windows.OpenItem(item.Id);

    [RelayCommand]
    private void ToggleFavorite(GalleryItem item) => favorites.Toggle(item.Id);

    [RelayCommand]
    private async Task CopyLinkAsync(GalleryItem item)
    {
        try
        {
            await clipboard.SetTextAsync(DeepLink.ForItem(item.Id).ToString());
        }
        catch (Exception ex)
        {
            LogCopyLinkFailed(logger, ex, item.Id);
            SemanticScreenReader.Announce($"Couldn't copy the link to {item.Title}");
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Copying the link to '{ItemId}' failed")]
    private static partial void LogCopyLinkFailed(ILogger logger, Exception exception, string itemId);
}
