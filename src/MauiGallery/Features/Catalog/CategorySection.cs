using MauiGallery.Core.Catalog;

namespace MauiGallery.Features.Catalog;

/// <summary>A category and its items, shown as one row of the All controls list.</summary>
public sealed record CategorySection(GalleryCategory Category, IReadOnlyList<GalleryItem> Items)
{
    // On Windows, CollectionView names a row for screen readers from its item's ToString().
    public override string ToString() => Category.Title;
}
