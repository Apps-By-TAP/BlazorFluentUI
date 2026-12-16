using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>
    /// The date rules shared by Calendar and DatePicker. Nothing here touches the UI.
    /// </summary>
    internal static class CalendarDateLogic
    {
        /// <summary>Number of cells in the month view: six weeks.</summary>
        public const int MonthCellCount = 42;

        /// <summary>Drops the time and the kind.</summary>
        public static DateTime Normalize(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Unspecified);

        public static DateTime? Normalize(DateTime? value) => value.HasValue ? Normalize(value.Value) : null;

        /// <summary>The allowed range. An end before the start is treated as the start.</summary>
        public static (DateTime Min, DateTime Max) GetRange(DateTime? start, DateTime? end)
        {
            var min = Normalize(start ?? DateTime.MinValue);
            var max = Normalize(end ?? DateTime.MaxValue);

            return (min, max < min ? min : max);
        }

        public static bool IsInRange(DateTime day, DateTime? start, DateTime? end)
        {
            var (min, max) = GetRange(start, end);

            return day.Date >= min && day.Date <= max;
        }

        public static bool IsBlackedOut(DateTime day, IEnumerable<CalendarDateRange> blackoutDates) =>
            blackoutDates != null && blackoutDates.Any(range => range != null && range.Contains(day));

        public static bool IsSelectable(DateTime day, DateTime? start, DateTime? end, IEnumerable<CalendarDateRange> blackoutDates) =>
            IsInRange(day, start, end) && !IsBlackedOut(day, blackoutDates);

        public static DateTime Clamp(DateTime day, DateTime? start, DateTime? end)
        {
            var (min, max) = GetRange(start, end);
            var date = Normalize(day);

            if (date < min)
            {
                return min;
            }

            return date > max ? max : date;
        }

        public static DateTime AddDays(DateTime day, int days)
        {
            var date = Normalize(day);
            var min = Normalize(DateTime.MinValue);
            var max = Normalize(DateTime.MaxValue);

            if (days < 0 && (date - min).TotalDays < -(double)days)
            {
                return min;
            }

            if (days > 0 && (max - date).TotalDays < days)
            {
                return max;
            }

            return date.AddDays(days);
        }

        public static DateTime AddMonths(DateTime day, int months)
        {
            var date = Normalize(day);
            var target = (date.Year - 1) * 12L + date.Month - 1 + months;

            if (target < 0)
            {
                return Normalize(DateTime.MinValue);
            }

            if (target > 9999 * 12L - 1)
            {
                return Normalize(DateTime.MaxValue);
            }

            return date.AddMonths(months);
        }

        public static DateTime AddYears(DateTime day, int years) => AddMonths(day, years * 12);

        public static DayOfWeek GetFirstDayOfWeek(DayOfWeek? firstDayOfWeek, CultureInfo culture) =>
            firstDayOfWeek ?? culture.DateTimeFormat.FirstDayOfWeek;

        /// <summary>
        /// The six weeks that show a month. A cell is null when it falls outside what DateTime can hold.
        /// </summary>
        public static DateTime?[] GetMonthCells(DateTime month, DayOfWeek firstDayOfWeek)
        {
            var first = new DateTime(month.Year, month.Month, 1);
            var leading = ((int)first.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
            var min = Normalize(DateTime.MinValue);
            var max = Normalize(DateTime.MaxValue);
            var cells = new DateTime?[MonthCellCount];

            for (var i = 0; i < MonthCellCount; i++)
            {
                var offset = i - leading;
                var outside = (offset < 0 && (first - min).TotalDays < -offset)
                    || (offset > 0 && (max - first).TotalDays < offset);

                cells[i] = outside ? null : first.AddDays(offset);
            }

            return cells;
        }

        /// <summary>The first year of the decade, for example 2020 for 2026.</summary>
        public static int GetDecadeStart(int year) => year - year % 10;

        /// <summary>
        /// The grid is Gregorian, so a culture that defaults to another calendar is switched to its
        /// Gregorian one, or replaced by the invariant culture when it has none.
        /// </summary>
        public static CultureInfo GetGregorianCulture(CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            if (culture.DateTimeFormat.Calendar is GregorianCalendar)
            {
                return culture;
            }

            var gregorian = culture.OptionalCalendars.OfType<GregorianCalendar>().FirstOrDefault();

            if (gregorian == null)
            {
                return CultureInfo.InvariantCulture;
            }

            var clone = (CultureInfo)culture.Clone();
            clone.DateTimeFormat.Calendar = gregorian;

            return clone;
        }

        public static string Format(DateTime? value, DatePickerFormat format, CultureInfo culture) =>
            value.HasValue
                ? value.Value.ToString(format == DatePickerFormat.Short ? "d" : "D", culture)
                : string.Empty;

        /// <summary>Reads a typed date. Text that holds only a time is rejected.</summary>
        public static bool TryParse(string text, CultureInfo culture, out DateTime date)
        {
            date = default;

            const DateTimeStyles styles = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault;

            // The culture's own long and short patterns are tried first: some long dates (an era name,
            // for instance) cannot be read back by the general parser.
            if (!DateTime.TryParseExact(text, new[] { "D", "d" }, culture, styles, out var parsed)
                && !DateTime.TryParse(text, culture, styles, out parsed))
            {
                return false;
            }

            if (parsed.Date == DateTime.MinValue.Date)
            {
                return false;
            }

            date = Normalize(parsed);
            return true;
        }
    }
}
