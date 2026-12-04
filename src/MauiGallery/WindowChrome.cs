namespace MauiGallery;

/// <summary>Native window setup that has no cross-platform MAUI API.</summary>
// TODO(maui-gap): no cross-platform window backdrop or title visibility API; see docs/maui-gaps.md.
internal static class WindowChrome
{
    public static MauiAppBuilder ConfigureWindowChrome(this MauiAppBuilder builder)
    {
#if MACCATALYST
        // The sidebar already shows the app name, so hide the Mac title text in gallery windows, as other sidebar apps
        // do. MAUI shows the title again whenever it sets up the window content or title bar, so re-apply it after both
        // mappings.
        Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(IWindow.Content), HideTitle);
        Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(IWindow.TitleBar), HideTitle);
#elif WINDOWS
        // MAUI gives every window Mica Alt, the variant for apps with tabs in the title bar. Gallery windows have a
        // navigation pane, which Windows 11 pairs with standard Mica (see Platforms/Windows/AppShell.Windows.cs).
        Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(IWindow.Content), UseMica);
#endif
        return builder;
    }

#if MACCATALYST
    private static void HideTitle(Microsoft.Maui.Handlers.IWindowHandler handler, IWindow window)
    {
        // Only gallery windows have the sidebar; other windows (such as the multi-window sample's) keep their title,
        // and a custom Window.TitleBar manages the title area itself.
        if (window.Content is AppShell && window.TitleBar is null && handler.PlatformView.WindowScene?.Titlebar is { } titlebar)
        {
            titlebar.TitleVisibility = UIKit.UITitlebarTitleVisibility.Hidden;
        }
    }
#elif WINDOWS
    private static void UseMica(Microsoft.Maui.Handlers.IWindowHandler handler, IWindow window)
    {
        if (window.Content is AppShell && Microsoft.UI.Composition.SystemBackdrops.MicaController.IsSupported()
            && handler.PlatformView.SystemBackdrop is not Microsoft.UI.Xaml.Media.MicaBackdrop { Kind: Microsoft.UI.Composition.SystemBackdrops.MicaKind.Base })
        {
            handler.PlatformView.SystemBackdrop = new Microsoft.UI.Xaml.Media.MicaBackdrop { Kind = Microsoft.UI.Composition.SystemBackdrops.MicaKind.Base };
        }
    }
#endif
}
