#if IOS || MACCATALYST
using UIKit;

namespace MauiGallery.DesignSystem.Components;

public partial class ControlExample
{
    // TODO(maui-bug): a UISlider places its filled track for the current direction only when its value changes, so
    // after a direction change the thumb moves but the fill stays on the old side. Setting the same value again is
    // ignored, so step the value away and back. Setting it in code raises no ValueChanged event, so the Slider's Value
    // doesn't change.
    static partial void RedrawSliders(View stage)
    {
        if (stage.Handler?.PlatformView is UIView platformView)
        {
            Redraw(platformView);
        }
    }

    private static void Redraw(UIView view)
    {
        if (view is UISlider slider)
        {
            var value = slider.Value;
            slider.SetValue(value == slider.MaxValue ? slider.MinValue : slider.MaxValue, animated: false);
            slider.SetValue(value, animated: false);
            return;
        }

        foreach (var subview in view.Subviews)
        {
            Redraw(subview);
        }
    }
}
#endif
