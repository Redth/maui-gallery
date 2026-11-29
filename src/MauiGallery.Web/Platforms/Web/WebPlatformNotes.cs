using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the browser version, and why. The page header shows the note above the samples, and a
/// page that can't open in the browser at all shows it in a dialog instead.
/// </summary>
internal sealed class WebPlatformNotes : IPlatformNotes
{
    // .NET MAUI's platform-neutral build of Essentials, which a browser app runs on, leaves some APIs unimplemented.
    private const string PlatformNeutral = ".NET MAUI's platform-neutral Essentials, which the browser version runs on,";

    private static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["file-picker"] = new(
            "Not available in the browser yet",
            $"{PlatformNeutral} can't create a FilePickerFileType or PickOptions, so these samples can't run here. Browser "
            + "apps pick files with an accept string instead: FilePicker.Default.PickAsync(\"image/*\") from Platform.Maui.Web.Essentials."),
        ["permissions"] = new(
            "Permission checks don't work in the browser",
            $"{PlatformNeutral} doesn't implement Permissions.CheckStatusAsync or RequestAsync, so every check on this page "
            + "fails. Browsers ask for camera, microphone and location access themselves the first time a page uses them."),
        ["preferences-and-secure-storage"] = new(
            "SecureStorage isn't available in the browser",
            "A browser has no protected place for secrets, so SecureStorage throws PlatformNotSupportedException. Preferences "
            + "work, and are kept in the browser's local storage."),
        ["flashlight"] = new(
            "No flashlight in the browser",
            "Browsers can't turn on a device's torch outside a camera stream, so IsSupportedAsync returns false and turning "
            + "it on throws FeatureNotSupportedException."),
        ["screenshot"] = new(
            "No screenshots in the browser",
            "Browsers don't let a page capture the screen without asking for screen sharing, so IsCaptureSupported is false."),
        ["haptics-and-vibration"] = new(
            "Vibration depends on the browser",
            "Only browsers on Android phones can vibrate. On computers, iPhones and iPads, IsSupported is false and these "
            + "calls do nothing or throw FeatureNotSupportedException."),
        ["sensors"] = new(
            "Sensors depend on the device and browser",
            "Computers usually have no motion sensors, and phones ask for permission first. Sensors that aren't available "
            + "report IsSupported as false."),
        ["swipe-view"] = new(
            "Swiping isn't supported in the browser yet",
            "SwipeView shows its content, but swiping it to reveal the items isn't implemented by the web backend yet."),
        ["refresh-view"] = new(
            "No pull-to-refresh in the browser",
            "The web backend doesn't implement the pull gesture yet. RefreshView shows its spinner while IsRefreshing is "
            + "true, so the refresh button works."),
        ["drag-and-drop"] = new(
            "Drag and drop isn't supported in the browser yet",
            "The web backend doesn't implement DragGestureRecognizer and DropGestureRecognizer yet."),
        ["gestures"] = new(
            "Pinch isn't supported in the browser yet",
            "Tap, pan, swipe and pointer gestures work; PinchGestureRecognizer isn't implemented by the web backend yet."),
        ["keyboard-accelerators"] = new(
            "The browser keeps some shortcuts",
            "Shortcuts run from the menu bar's items as on Windows and Mac (on a Mac, Ctrl shortcuts are pressed with ⌘). "
            + "Shortcuts the browser keeps for itself, such as new window, new tab, close tab and switching tabs, never reach the page."),
        ["title-bar"] = new(
            "No custom title bars in the browser",
            "Windows opened in the browser float inside the page with a title bar of their own; Window.TitleBar isn't shown."),
        ["multi-window"] = new(
            "Windows float inside the page",
            "The browser version runs in one tab, so windows opened with Application.OpenWindow appear as panels you can "
            + "move, resize and close. They follow Title, X, Y, Width and Height and raise the same lifecycle events."),
        ["handler-customization"] = new(
            "One customization doesn't run in the browser",
            "AppendToMapping steps run on the web, but the haptic slider's ModifyMapping of the built-in Value mapping "
            + "doesn't, so its Ticked event never fires. Browsers have no slider haptics either."),
        ["platform-specifics"] = new(
            "Platform-specifics have no effect in the browser",
            "These attached properties target iOS, Android and Windows. The browser version ignores them, as each platform "
            + "ignores the others'."),
        ["web-view"] = new(
            "Other sites are limited in the browser",
            "WebView is an <iframe>. Pages from this site work fully, but for other sites the browser hides their address "
            + "and history, and some sites refuse to be shown in a frame."),
    };

    public PlatformNote? Find(string itemId) => Notes.GetValueOrDefault(itemId);
}
