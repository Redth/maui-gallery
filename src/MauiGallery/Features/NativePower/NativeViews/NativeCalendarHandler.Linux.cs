#if LINUX
using Microsoft.Maui.Platforms.Linux.Gtk4.Handlers;

namespace MauiGallery.Features.NativePower;

// GtkCalendar, GTK's own month calendar. GtkViewHandler is the GTK4 backend's base handler, which places the widget in
// the MAUI layout.
public sealed partial class NativeCalendarHandler : GtkViewHandler<NativeCalendar, Gtk.Calendar>
{
    private bool _updating;

    protected override Gtk.Calendar CreatePlatformView() => Gtk.Calendar.New();

    protected override void ConnectHandler(Gtk.Calendar platformView)
    {
        base.ConnectHandler(platformView);
        platformView.OnDaySelected += OnDaySelected;
    }

    protected override void DisconnectHandler(Gtk.Calendar platformView)
    {
        platformView.OnDaySelected -= OnDaySelected;
        base.DisconnectHandler(platformView);
    }

    private static void MapSelectedDate(NativeCalendarHandler handler, NativeCalendar calendar) =>
        handler.Select(calendar.SelectedDate);

    // GtkCalendar has no date range. NativeCalendar keeps SelectedDate inside it, and OnDaySelected moves a day picked
    // outside it back in.
    private static void MapDateRange(NativeCalendarHandler handler, NativeCalendar calendar)
    {
    }

    // GtkCalendar doesn't animate: it shows the date's month at once.
    private static void MapAnimateTo(NativeCalendarHandler handler, NativeCalendar calendar, object? args)
    {
        if (args is DateTime date)
        {
            calendar.SelectedDate = date;
        }
    }

    private void Select(DateTime date)
    {
        _updating = true;
        try
        {
            // GtkCalendar counts months from 0. Go to the 1st first, so the day always exists in the new month.
            PlatformView.SetDay(1);
            PlatformView.SetYear(date.Year);
            PlatformView.SetMonth(date.Month - 1);
            PlatformView.SetDay(date.Day);
        }
        finally
        {
            _updating = false;
        }
    }

    private void OnDaySelected(Gtk.Calendar sender, EventArgs e)
    {
        if (_updating || VirtualView is not { } calendar)
        {
            return;
        }

        var picked = new DateTime(sender.GetYear(), sender.GetMonth() + 1, sender.GetDay());
        calendar.SelectedDate = picked;

        // Outside the range, NativeCalendar keeps the nearest date it allows: show that one.
        if (calendar.SelectedDate != picked)
        {
            Select(calendar.SelectedDate);
        }
    }
}
#endif
