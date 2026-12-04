using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MauiGallery.Core.Catalog;
using MauiGallery.Core.Navigation;
using MauiGallery.Services;
using Microsoft.Extensions.Logging;

namespace MauiGallery.Features.Samples;

/// <summary>Header, favorite, link and related-item state shared by every sample page.</summary>
public sealed partial class SamplePageViewModel : ObservableObject, IRecipient<FavoritesChangedMessage>
{
    private readonly SamplePageServices _services;

    public SamplePageViewModel(GalleryItem item, SamplePageServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        Item = item;
        Category = services.Catalog.CategoryOf(item);
        NativeMappings = [.. item.NativeMappings.Select(NativeMappingDisplay.From)];
        Related = [.. item.RelatedIds.Select(services.Catalog.Find).OfType<GalleryItem>()];
        PlatformNote = services.Notes.Find(item.Id);
        IsFavorite = services.Favorites.IsFavorite(item.Id);
        services.Messenger.Register(this);
    }

    public GalleryItem Item { get; }

    /// <summary>What differs about this page on the platform the app runs on, if anything.</summary>
    public PlatformNote? PlatformNote { get; }

    public bool HasPlatformNote => PlatformNote is not null;

    public GalleryCategory Category { get; }

    public IReadOnlyList<NativeMappingDisplay> NativeMappings { get; }

    public bool HasNativeMappings => NativeMappings.Count > 0;

    public IReadOnlyList<GalleryItem> Related { get; }

    public bool HasRelated => Related.Count > 0;

    /// <summary>The link that opens this page directly, for example <c>mauigallery://item/button</c>.</summary>
    public string Link => DeepLink.ForItem(Item.Id).ToString();

    [ObservableProperty]
    public partial bool IsFavorite { get; set; }

    [ObservableProperty]
    public partial bool LinkCopied { get; set; }

    public void OnAppearing() => _services.Recents.Add(Item.Id);

    /// <summary>Keeps the star in sync when the item is favorited elsewhere, such as in another window.</summary>
    public void Receive(FavoritesChangedMessage message)
    {
        if (message.ItemId == Item.Id)
        {
            IsFavorite = message.IsFavorite;
        }
    }

    [RelayCommand]
    private void ToggleFavorite()
    {
        IsFavorite = _services.Favorites.Toggle(Item.Id);
        SemanticScreenReader.Announce(IsFavorite ? $"{Item.Title} added to favorites" : $"{Item.Title} removed from favorites");
    }

    [RelayCommand]
    private Task OpenLinkAsync(Uri? uri) =>
        uri is null ? Task.CompletedTask : _services.Browser.OpenOrLogAsync(uri, _services.Logger);

    [RelayCommand]
    private async Task CopyLinkAsync()
    {
        try
        {
            await _services.Clipboard.SetTextAsync(Link);
        }
        catch (Exception ex)
        {
            LogCopyLinkFailed(_services.Logger, ex);
            SemanticScreenReader.Announce("Couldn't copy the link");
            return;
        }

        LinkCopied = true;
        SemanticScreenReader.Announce("Link copied");
        await Task.Delay(TimeSpan.FromSeconds(1.5));
        LinkCopied = false;
    }

    [RelayCommand]
    private Task OpenItemAsync(GalleryItem item) => _services.Navigation.GoToItemAsync(item.Id);

    [RelayCommand(CanExecute = nameof(CanOpenInNewWindow))]
    private void OpenInNewWindow() => _services.Windows.OpenItem(Item.Id);

    private bool CanOpenInNewWindow() => _services.Windows.CanOpenWindows;

    [LoggerMessage(Level = LogLevel.Error, Message = "Copying the page link failed")]
    private static partial void LogCopyLinkFailed(ILogger logger, Exception exception);
}
