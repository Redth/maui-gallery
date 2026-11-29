#if MACOS
using AppKit;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery.Features.NativePower;

// The AppKit calendar: an NSDatePicker in its graphical (month calendar) style. MacOSViewHandler, the AppKit backend's
// base handler, measures the picker and positions it in the MAUI layout.
public sealed partial class NativeCalendarHandler : MacOSViewHandler<NativeCalendar, NSDatePicker>
{
    protected override NSDatePicker CreatePlatformView() => new()
    {
        DatePickerStyle = NSDatePickerStyle.ClockAndCalendar,
        DatePickerElements = NSDatePickerElementFlags.YearMonthDateDay,
        DatePickerMode = NSDatePickerMode.Single,

        // Read and write the dates in UTC, so a date never moves to the day before or after in the local time zone.
        TimeZone = NSTimeZone.FromName("UTC"),
    };

    protected override void ConnectHandler(NSDatePicker platformView)
    {
        base.ConnectHandler(platformView);
        platformView.Activated += OnActivated;
    }

    protected override void DisconnectHandler(NSDatePicker platformView)
    {
        platformView.Activated -= OnActivated;
        base.DisconnectHandler(platformView);
    }

    private static void MapSelectedDate(NativeCalendarHandler handler, NativeCalendar calendar)
    {
        // Skip the date the picker already shows, such as one the user just clicked.
        if (ToDate(handler.PlatformView.DateValue) != calendar.SelectedDate)
        {
            handler.PlatformView.DateValue = ToNSDate(calendar.SelectedDate);
        }
    }

    private static void MapDateRange(NativeCalendarHandler handler, NativeCalendar calendar)
    {
        handler.PlatformView.MinDate = ToNSDate(calendar.MinimumDate ?? EarliestDate);
        handler.PlatformView.MaxDate = ToNSDate(calendar.MaximumDate ?? LatestDate);
    }

    // NSDatePicker has no animated way to change its date: it shows the month of the new date at once.
    private static void MapAnimateTo(NativeCalendarHandler handler, NativeCalendar calendar, object? args)
    {
        if (args is DateTime date)
        {
            handler.PlatformView.DateValue = ToNSDate(date);
            calendar.SelectedDate = date;
        }
    }

    // AppKit raises Activated only for the user's clicks, not for dates set from code.
    private void OnActivated(object? sender, EventArgs e) =>
        VirtualView?.SelectedDate = ToDate(PlatformView.DateValue);

    private static NSDate ToNSDate(DateTime date) => (NSDate)DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);

    private static DateTime ToDate(NSDate date) => DateTime.SpecifyKind(((DateTime)date).Date, DateTimeKind.Unspecified);
}
#endif
