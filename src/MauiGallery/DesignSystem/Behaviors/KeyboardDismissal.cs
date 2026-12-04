namespace MauiGallery.DesignSystem.Behaviors;

/// <summary>
/// Puts the soft keyboard away when someone drags a scrolling list, as the search in the iOS Settings and Mail apps
/// does. Set <c>KeyboardDismissal.OnScroll="True"</c> on a <see cref="CollectionView"/> or <see cref="ScrollView"/>.
/// </summary>
/// <remarks>
/// UIKit keeps the keyboard up while a list scrolls, and in a tabbed app it covers the tab bar, so a focused search
/// box would leave people stuck on the page. Android and the desktops don't need this: Android has the system back
/// gesture to close the keyboard, and the desktops use a hardware keyboard.
/// </remarks>
// TODO(maui-gap): scrolling views have no keyboard-dismiss mode; see docs/maui-gaps.md.
public static partial class KeyboardDismissal
{
    public static readonly BindableProperty OnScrollProperty =
        BindableProperty.CreateAttached("OnScroll", typeof(bool), typeof(KeyboardDismissal), false, propertyChanged: OnOnScrollChanged);

    public static bool GetOnScroll(BindableObject view) => (bool)view.GetValue(OnScrollProperty);

    public static void SetOnScroll(BindableObject view, bool value) => view.SetValue(OnScrollProperty, value);

    private static void OnOnScrollChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not View view)
        {
            return;
        }

        // The native scroll view exists once the view is loaded, and is created again if the handler changes.
        view.Loaded -= OnLoaded;
        if ((bool)newValue)
        {
            view.Loaded += OnLoaded;
            if (view.IsLoaded)
            {
                Apply(view);
            }
        }
    }

    private static void OnLoaded(object? sender, EventArgs e)
    {
        if (sender is View view)
        {
            Apply(view);
        }
    }

    // Implemented on iOS only; elsewhere the call compiles away.
    static partial void Apply(View view);
}
