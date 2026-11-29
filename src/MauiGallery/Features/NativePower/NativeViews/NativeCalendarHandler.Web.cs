#if WEB
using System.Globalization;
using Microsoft.Maui.Platform.Web;
using Microsoft.Maui.Platform.Web.Handlers;

namespace MauiGallery.Features.NativePower;

// HTML has no inline month calendar, so the browser's own date control stands in: <input type="date">, which opens
// the browser's calendar popup. WebElementHandler measures the element and positions it in the MAUI layout.
public sealed partial class NativeCalendarHandler : WebElementHandler<NativeCalendar, WebElement>
{
    private const string DateFormat = "yyyy-MM-dd";

    protected override WebElement CreatePlatformView()
    {
        var input = new WebElement("input");
        input.SetAttribute("type", "date");
        input.SetAttribute("aria-label", "Calendar");
        return input;
    }

    protected override void ConnectHandler(WebElement platformView)
    {
        base.ConnectHandler(platformView);

        // The browser raises change only for the user's edits, not for values set from code.
        Track(platformView.OnValue("change", OnValueChanged));
    }

    private static void MapSelectedDate(NativeCalendarHandler handler, NativeCalendar calendar) =>
        handler.PlatformView.SetProperty("value", Format(calendar.SelectedDate));

    private static void MapDateRange(NativeCalendarHandler handler, NativeCalendar calendar)
    {
        handler.PlatformView.SetAttribute("min", Format(calendar.MinimumDate ?? EarliestDate));
        handler.PlatformView.SetAttribute("max", Format(calendar.MaximumDate ?? LatestDate));
    }

    private static void MapAnimateTo(NativeCalendarHandler handler, NativeCalendar calendar, object? args)
    {
        if (args is DateTime date)
        {
            calendar.SelectedDate = date;
        }
    }

    private void OnValueChanged(string value)
    {
        if (VirtualView is not { } calendar)
        {
            return;
        }

        if (DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            calendar.SelectedDate = date;
        }

        // A cleared field, or a date outside the range that SelectedDate coerced back, leaves SelectedDate unchanged
        // and runs no mapping: show the selection again so the input and the calendar agree.
        PlatformView.SetProperty("value", Format(calendar.SelectedDate));
    }

    private static string Format(DateTime date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);
}
#endif
