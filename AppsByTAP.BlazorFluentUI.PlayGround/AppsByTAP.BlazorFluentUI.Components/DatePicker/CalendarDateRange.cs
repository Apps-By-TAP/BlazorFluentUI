using System;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>
    /// An inclusive range of days, used by <c>BlackoutDates</c> (WPF's CalendarDateRange).
    /// Times are ignored and reversed ends are swapped.
    /// </summary>
    public sealed class CalendarDateRange
    {
        public CalendarDateRange(DateTime day) : this(day, day)
        {
        }

        public CalendarDateRange(DateTime start, DateTime end)
        {
            var first = CalendarDateLogic.Normalize(start);
            var second = CalendarDateLogic.Normalize(end);

            Start = first <= second ? first : second;
            End = first <= second ? second : first;
        }

        public DateTime Start { get; }

        public DateTime End { get; }

        public bool Contains(DateTime day) => day.Date >= Start && day.Date <= End;
    }
}
