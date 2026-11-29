using Microsoft.AspNetCore.Components.WebView.Maui;

namespace MauiGallery.Features.Media;

/// <summary>Registers the services that the Media and web samples use.</summary>
public static partial class MediaSamples
{
    public static MauiAppBuilder UseMediaSamples(this MauiAppBuilder builder)
    {
        // Not inlined into the call below: C# removes a call to a partial method that has no implementation, together
        // with its arguments, so wherever ConfigureBlazorWebView isn't implemented, AddMauiBlazorWebView would never run.
        var blazorWebView = builder.Services.AddMauiBlazorWebView();
        ConfigureBlazorWebView(blazorWebView);
#if DEBUG
        // Lets Safari Web Inspector and Edge DevTools attach to BlazorWebView. Never ship it in Release builds.
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Shared by the Razor component and the .NET MAUI controls of the BlazorWebView sample.
        builder.Services.AddSingleton<PackingListViewModel>();
        ConfigureMaps(builder);
        return builder;
    }

    // Implemented in Platforms/Windows only: the Map sample's Azure Maps key.
    static partial void ConfigureMaps(MauiAppBuilder builder);

    // Implemented by heads whose BlazorWebView handler comes from their backend (Platforms/Linux).
    static partial void ConfigureBlazorWebView(IMauiBlazorWebViewBuilder builder);
}
