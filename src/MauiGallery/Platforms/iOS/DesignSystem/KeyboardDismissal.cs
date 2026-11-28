using UIKit;

namespace MauiGallery.DesignSystem.Behaviors;

public static partial class KeyboardDismissal
{
    static partial void Apply(View view)
    {
        // A CollectionView's platform view is a container around its UICollectionView, so look inside it.
        if (view.Handler?.PlatformView is UIView platformView && FindScrollView(platformView) is { } scrollView)
        {
            scrollView.KeyboardDismissMode = UIScrollViewKeyboardDismissMode.OnDrag;
        }
    }

    private static UIScrollView? FindScrollView(UIView view)
    {
        if (view is UIScrollView scrollView)
        {
            return scrollView;
        }

        foreach (var subview in view.Subviews)
        {
            if (FindScrollView(subview) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
