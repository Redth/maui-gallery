using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the Linux (GTK4) version, and why. The page header shows the note above the samples,
/// and a page that can't open on Linux at all shows it in a dialog instead.
/// </summary>
internal sealed class LinuxPlatformNotes : IPlatformNotes
{
    // The community GTK4 backend from dotnet/maui-labs, which the Linux version runs on.
    private const string Backend = "The GTK4 backend that the Linux version runs on";

    private static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["menu-bar"] = new(
            "Only the app's own menus show on Linux",
            $"{Backend} builds the GTK menu bar once, from the Shell's MenuBarItems. Menus a page adds don't join it, a "
            + "MenuFlyoutSubItem shows as a plain item without its submenu, shortcuts aren't shown or wired up, and changes "
            + "made at run time (new menus, Text, IsEnabled) don't reach it."),
        ["keyboard-accelerators"] = new(
            "Shortcuts don't run on Linux yet",
            $"{Backend} doesn't connect KeyboardAccelerators to GTK shortcuts, and menus a page adds don't show in the menu "
            + "bar, so the shortcuts on this page do nothing. The app's own menu items run when clicked."),
        ["context-menu"] = new(
            "Context menus are incomplete on Linux",
            $"{Backend} shows ContextFlyout as a GTK popover menu, but only the items after the last separator, and no "
            + "submenus. Right-clicking the samples on this page can close the window."),
        ["toolbar-items"] = new(
            "No toolbar on Linux yet",
            $"{Backend} shows ToolbarItems in a NavigationPage's bar only, not in a Shell's, so the items on this page "
            + "don't appear."),
        ["shell"] = new(
            "The sidebar and some navigation differ on Linux",
            $"{Backend} shows the Shell's sections as tabs and doesn't show FlyoutContent, so the gallery's sidebar is "
            + "missing. GoToAsync to a route in another tab opens the page, but the tab bar doesn't switch to it: select the tab."),
        ["carousel-view"] = new(
            "CarouselView ignores ItemTemplate on Linux",
            $"{Backend} shows each item's ToString() instead of its ItemTemplate."),
        ["indicator-view"] = new(
            "CarouselView ignores ItemTemplate on Linux",
            $"{Backend} shows each item's ToString() instead of the CarouselView's ItemTemplate. The indicators work."),
        ["collection-view"] = new(
            "CollectionView may stay empty on Linux",
            $"{Backend} doesn't show the items of this page's CollectionView yet."),
        ["swipe-view"] = new(
            "SwipeView content doesn't show on Linux",
            $"{Backend} doesn't draw this page's SwipeView content yet, so there's nothing to swipe."),
        ["radio-button"] = new(
            "Radio buttons look like check boxes on Linux",
            $"{Backend} draws RadioButton as a GTK check button without a group, so it looks square. Choosing one still "
            + "unchecks the others."),
        ["brushes"] = new(
            "Gradients don't show on Linux",
            $"{Backend} paints a Border's Background with solid colors only and a BoxView with its Color, so "
            + "LinearGradientBrush and RadialGradientBrush backgrounds don't show."),
        ["shadows"] = new(
            "Shadow opacity is ignored on Linux",
            $"{Backend} draws Shadow as a CSS box-shadow without its Opacity, so shadows look stronger than on other platforms."),
        ["handler-customization"] = new(
            "Handler customizations don't run on Linux",
            $"{Backend} has its own handler types, whose mappers don't include .NET MAUI's EntryHandler.Mapper and "
            + "SliderHandler.Mapper, so AppendToMapping and ModifyMapping on those never run here."),
        ["platform-specifics"] = new(
            "Platform-specifics have no effect on Linux",
            "These attached properties target iOS, Android and Windows. The Linux version ignores them, as each platform "
            + "ignores the others'."),
        ["native-views"] = new(
            "GtkCalendar has no date range",
            "On Linux the calendar is GTK's GtkCalendar, which can't grey out days outside MinimumDate and MaximumDate. "
            + "Picking one moves the selection back inside the range."),
        ["map"] = new(
            "No maps on Linux yet",
            $"{Backend} has no Map handler, so the map stays empty."),
        ["web-view"] = new(
            "Local pages don't load on Linux yet",
            $"WebView is WebKitGTK and loads web addresses, but {Backend} doesn't resolve a file from Resources/Raw, so "
            + "the bundled page shows an error."),
        ["hybrid-web-view"] = new(
            "Not available on Linux yet",
            $"{Backend} has no HybridWebView handler, so this page explains the control instead of showing it."),
        ["permissions"] = new(
            "Permission checks don't work on Linux",
            $"{Backend} doesn't implement Permissions.CheckStatusAsync or RequestAsync. They throw, and the backend ends "
            + "the app on an unhandled exception, so opening this page closes the gallery on Linux for now."),
        ["preferences-and-secure-storage"] = new(
            "SecureStorage needs a keyring on Linux",
            "SecureStorage stores secrets through libsecret's secret-tool in a Secret Service keyring such as GNOME Keyring "
            + "or KWallet. Without one, it throws instead of saving."),
        ["sensors"] = new(
            "No sensors on Linux",
            "Desktop Linux has no accelerometer, gyroscope, compass, barometer or orientation sensor API, so IsSupported is false."),
        ["haptics-and-vibration"] = new(
            "No haptics on Linux",
            "Desktop Linux can't vibrate or give haptic feedback, so IsSupported is false."),
        ["flashlight"] = new(
            "No flashlight on Linux",
            "Desktop Linux has no flashlight API, so IsSupportedAsync returns false and turning it on throws "
            + "PlatformNotSupportedException."),
        ["geocoding"] = new(
            "No geocoding on Linux",
            $"{Backend} has no geocoding service, so these calls throw PlatformNotSupportedException."),
    };

    public PlatformNote? Find(string itemId) => Notes.GetValueOrDefault(itemId);
}
