using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the native macOS (AppKit) version, and why. The page header shows the note above the
/// samples, and a page that can't open at all shows it in a dialog instead. Most notes describe what the .NET MAUI
/// macOS backend (dotnet/maui-labs) doesn't implement yet; remove them as it does.
/// </summary>
internal sealed class MacOSPlatformNotes : IPlatformNotes
{
    private const string Backend = "The .NET MAUI macOS (AppKit) backend";

    private static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["menu-bar"] = new(
            "Page menus only, built once",
            $"{Backend} puts a page's MenuBarItems in the real macOS menu bar, with their shortcuts, next to its own app, Edit "
            + "and Window menus. It doesn't show Shell.MenuBarItems, so the gallery's File, View, Go and Help menus are missing, "
            + "and it builds each menu when the page opens: later changes to Text, IsEnabled or the items (the check marks and "
            + "the Tools menu on this page) don't reach the menu bar."),
        ["keyboard-accelerators"] = new(
            "Shortcuts are set when the page opens",
            $"{Backend} turns each menu item's first KeyboardAccelerator into a native key equivalent, so ⇧⌘D works. A shortcut "
            + "changed afterwards keeps its old keys in the menu bar, and every shortcut includes ⌘: Ctrl alone becomes ⌃⌘. "
            + "The app shortcuts below come from Shell.MenuBarItems, which this backend doesn't show in the menu bar."),
        ["context-menu"] = new(
            "Basic context menus only",
            $"{Backend} shows a ContextFlyout as a native NSMenu on right-click or Control-click. It runs an item's Command but "
            + "doesn't raise Clicked, so the first sample's items do nothing here, and it leaves out icons and submenus "
            + "(Move To in the list)."),
        ["handler-customization"] = new(
            "No tint for AppKit text fields",
            "An NSTextField has no tint color: while it's being edited, the window's shared field editor draws its caret and "
            + "selection, so NativeTint changes nothing here. PlainEntry and HapticSlider customize the AppKit backend's own "
            + "handlers (its mappers are separate from .NET MAUI's EntryHandler.Mapper and SliderHandler.Mapper); the slider's "
            + "haptic is felt on Force Touch trackpads."),
        ["web-view"] = new(
            "Bundled pages don't load yet",
            $"{Backend}'s WebView loads web addresses, but not a page from the app package such as web/index.html: it passes "
            + "the relative path to WKWebView as a URL, so that page reports Failure. Choose a web address instead."),
        ["blazor-web-view"] = new(
            "The web view stays blank",
            $"{Backend} hosts BlazorWebView and the Razor components run (DevFlow sees their DOM), but the WKWebView isn't drawn "
            + "on this page yet, so the samples look empty."),
        ["permissions"] = new(
            "Permission checks don't reach macOS",
            $"Permissions is a static .NET MAUI API with no macOS (AppKit) implementation: {Backend} provides the other "
            + "Essentials through dependency injection, but not Permissions, so every status reads Unknown and requesting shows "
            + "no prompt. macOS still asks the first time an API such as Geolocation needs access."),
        ["title-bar"] = new(
            "Not supported by this backend yet",
            $"{Backend} doesn't map Window.TitleBar, so the buttons below are turned off. Its own MacOSWindow attached "
            + "properties set the native title bar style instead."),
        ["deep-links"] = new(
            "Links open the Mac Catalyst app",
            "This version doesn't register the mauigallery: scheme, which the Mac Catalyst version of the gallery already "
            + "owns on a Mac, and the backend has no lifecycle event for opened URLs yet. The links on this page still work "
            + "inside the app."),
    };

    public PlatformNote? Find(string itemId) => Notes.GetValueOrDefault(itemId);
}
