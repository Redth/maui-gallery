namespace MauiGallery.DesignSystem.Components;

/// <summary>
/// An <see cref="Entry"/> without its platform border or underline, for chrome that draws its own frame (such as
/// the search box). Only this subclass is affected; regular entries keep their native look.
/// </summary>
// TODO(maui-gap): Entry has no property to hide its platform border; see docs/maui-gaps.md.
public sealed class BorderlessEntry : Entry
{
    private static bool s_registered;

    /// <summary>Registers the handler customization. Safe to call more than once.</summary>
    public static void Register()
    {
        if (s_registered)
        {
            return;
        }

        s_registered = true;
#if MACOS
        // The AppKit backend's handlers have mappers of their own, which customizations of .NET MAUI's
        // EntryHandler.Mapper don't reach.
        Microsoft.Maui.Platforms.MacOS.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
#else
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
#endif
        {
            if (view is not BorderlessEntry)
            {
                return;
            }

#if IOS || MACCATALYST
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif ANDROID
            handler.PlatformView.Background = null;
#elif WINDOWS
            // The TextBox template swaps in its own border, underline and background on hover and focus, so override
            // those theme resources too, and drop the side padding the surrounding frame already provides.
            var textBox = handler.PlatformView;
            textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
            textBox.Background = null;
            textBox.Padding = new Microsoft.UI.Xaml.Thickness(0, 5, 0, 6);
            var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            textBox.Resources["TextControlBorderThemeThicknessFocused"] = new Microsoft.UI.Xaml.Thickness(0);
            textBox.Resources["TextControlBackgroundPointerOver"] = transparent;
            textBox.Resources["TextControlBackgroundFocused"] = transparent;

            // WinUI focuses the first tab stop when a window opens, which put a caret in the search box at launch.
            // Leave the tab order until the box has loaded and that initial focus has been given out.
            textBox.IsTabStop = false;
            textBox.Loaded += OnLoaded;

            static void OnLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
            {
                var loadedTextBox = (Microsoft.UI.Xaml.Controls.TextBox)sender;
                loadedTextBox.Loaded -= OnLoaded;
                loadedTextBox.DispatcherQueue.TryEnqueue(
                    Microsoft.UI.Dispatching.DispatcherQueuePriority.Low,
                    () => loadedTextBox.IsTabStop = true);
            }
#elif WEB
            // The <input>'s own border and background; the surrounding frame draws the chrome. The backend's focus ring
            // stays, so keyboard focus is still visible.
            if (handler.PlatformView is Microsoft.Maui.Platform.Web.WebElement input)
            {
                input.SetStyle("border", "none");
                // The backend paints an <input> with var(--maui-bg); its Background mapping clears inline backgrounds.
                input.SetStyle("--maui-bg", "transparent");
                input.SetStyle("padding-inline", "0");
            }
#elif MACOS
            // The text field's bezel, background and focus ring; the surrounding frame draws the chrome.
            handler.PlatformView.Bordered = false;
            handler.PlatformView.Bezeled = false;
            handler.PlatformView.DrawsBackground = false;
            handler.PlatformView.FocusRingType = AppKit.NSFocusRingType.None;
#endif
        });
    }
}
