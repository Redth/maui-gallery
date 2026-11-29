namespace MauiGallery.Features.Media;

/// <summary>The Media samples' services on the web: no BlazorWebView, and the Map needs no key (OpenStreetMap).</summary>
public static class MediaSamples
{
    public static MauiAppBuilder UseMediaSamples(this MauiAppBuilder builder) => builder;
}
