using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>Parsing, formatting, and list rules shared by TimePicker, DateTimePicker, and their tests.</summary>
    internal static class TimePickerLogic
    {
        internal static readonly TimeSpan EndOfDay = new(23, 59, 59);

        /// <summary>The most entries the drop-down list shows.</summary>
        internal const int MaxOptions = 24 * 60;

        // 2pm, 2 p.m., 14:30, 1430, 2:30:15 PM, 143015
        private static readonly Regex Loose = new(
            @"^(?<digits>\d{1,6})$|^(?<h>\d{1,2})(?:[:.](?<m>\d{1,2}))?(?:[:.](?<s>\d{1,2}))?$|^(?<h2>\d{1,2})(?:[:.]?(?<m2>\d{2}))?(?:[:.]?(?<s2>\d{2}))?\s*(?<ap>[ap])\.?\s*m?\.?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static string Format(TimeSpan? value, TimePickerFormat format, CultureInfo culture)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }

            culture ??= CultureInfo.CurrentCulture;
            string pattern = format == TimePickerFormat.Long ? culture.DateTimeFormat.LongTimePattern : culture.DateTimeFormat.ShortTimePattern;
            return DateTime.MinValue.Add(Normalize(value.Value)).ToString(pattern, culture);
        }

        /// <summary>Keeps a time of day: drops whole days and anything below a second.</summary>
        internal static TimeSpan Normalize(TimeSpan value)
        {
            long seconds = (long)Math.Floor(value.TotalSeconds) % (24 * 3600);

            if (seconds < 0)
            {
                seconds += 24 * 3600;
            }

            return TimeSpan.FromSeconds(seconds);
        }

        /// <summary>Reads the culture's own time formats first, then forms such as 2pm, 1430, and 14:30:15.</summary>
        internal static bool TryParse(string text, CultureInfo culture, out TimeSpan value)
        {
            value = default;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim();
            culture ??= CultureInfo.CurrentCulture;

            string[] patterns =
            {
                culture.DateTimeFormat.ShortTimePattern,
                culture.DateTimeFormat.LongTimePattern
            };

            if (DateTime.TryParseExact(text, patterns, culture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault, out DateTime exact))
            {
                value = exact.TimeOfDay;
                return true;
            }

            var match = Loose.Match(text);

            if (!match.Success)
            {
                // Last, anything the culture reads as a time alone (a date in the text is rejected).
                if (DateTime.TryParse(text, culture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault, out DateTime loose)
                    && loose.Date == DateTime.MinValue.Date)
                {
                    value = loose.TimeOfDay;
                    return true;
                }

                return false;
            }

            int hour, minute = 0, second = 0;
            bool hasMeridiem = match.Groups["ap"].Success;

            if (match.Groups["digits"].Success)
            {
                string digits = match.Groups["digits"].Value;

                // H, HH, HMM, HHMM, HMMSS, HHMMSS
                int hourLength = digits.Length switch { 1 or 2 => digits.Length, 3 or 5 => 1, _ => 2 };
                hour = int.Parse(digits.Substring(0, hourLength), CultureInfo.InvariantCulture);
                string rest = digits.Substring(hourLength);

                if (rest.Length >= 2)
                {
                    minute = int.Parse(rest.Substring(0, 2), CultureInfo.InvariantCulture);
                }

                if (rest.Length == 4)
                {
                    second = int.Parse(rest.Substring(2, 2), CultureInfo.InvariantCulture);
                }
            }
            else if (match.Groups["h"].Success)
            {
                hour = int.Parse(match.Groups["h"].Value, CultureInfo.InvariantCulture);
                minute = match.Groups["m"].Success ? int.Parse(match.Groups["m"].Value, CultureInfo.InvariantCulture) : 0;
                second = match.Groups["s"].Success ? int.Parse(match.Groups["s"].Value, CultureInfo.InvariantCulture) : 0;
            }
            else
            {
                hour = int.Parse(match.Groups["h2"].Value, CultureInfo.InvariantCulture);
                minute = match.Groups["m2"].Success ? int.Parse(match.Groups["m2"].Value, CultureInfo.InvariantCulture) : 0;
                second = match.Groups["s2"].Success ? int.Parse(match.Groups["s2"].Value, CultureInfo.InvariantCulture) : 0;
            }

            if (hasMeridiem)
            {
                if (hour < 1 || hour > 12)
                {
                    return false;
                }

                bool pm = char.ToLowerInvariant(match.Groups["ap"].Value[0]) == 'p';
                hour = hour % 12 + (pm ? 12 : 0);
            }

            if (hour > 23 || minute > 59 || second > 59)
            {
                return false;
            }

            value = new TimeSpan(hour, minute, second);
            return true;
        }

        internal static bool IsInRange(TimeSpan value, TimeSpan? minTime, TimeSpan? maxTime) =>
            (!minTime.HasValue || value >= minTime.Value) && (!maxTime.HasValue || value <= maxTime.Value);

        /// <summary>
        /// Times for the drop-down list: every <paramref name="minuteIncrement"/> minutes from midnight, kept within MinTime and MaxTime.
        /// </summary>
        internal static IReadOnlyList<TimeSpan> Options(TimeSpan? minTime, TimeSpan? maxTime, int minuteIncrement)
        {
            var options = new List<TimeSpan>();
            int step = Math.Clamp(minuteIncrement, 1, 24 * 60);
            TimeSpan min = minTime.HasValue ? Normalize(minTime.Value) : TimeSpan.Zero;
            TimeSpan max = maxTime.HasValue ? Normalize(maxTime.Value) : EndOfDay;

            // Line up with the increment from midnight, so 15 minutes gives :00, :15, :30, :45 whatever MinTime is.
            int firstMinute = (int)Math.Ceiling(min.TotalMinutes / step) * step;

            for (int minute = firstMinute; minute < 24 * 60 && options.Count < MaxOptions; minute += step)
            {
                var option = TimeSpan.FromMinutes(minute);

                if (option > max)
                {
                    break;
                }

                options.Add(option);
            }

            return options;
        }

        /// <summary>The option at or just before <paramref name="value"/>, or the first one; -1 when there are none.</summary>
        internal static int NearestIndex(IReadOnlyList<TimeSpan> options, TimeSpan? value)
        {
            if (options.Count == 0)
            {
                return -1;
            }

            if (!value.HasValue)
            {
                return 0;
            }

            int index = 0;

            for (int i = 0; i < options.Count; i++)
            {
                if (options[i] <= value.Value)
                {
                    index = i;
                }
            }

            return index;
        }

        /// <summary>The first option whose text starts with what the user typed, for type-ahead; -1 when none does.</summary>
        internal static int MatchIndex(IReadOnlyList<string> optionTexts, string typed)
        {
            if (string.IsNullOrWhiteSpace(typed))
            {
                return -1;
            }

            typed = typed.Trim();

            for (int i = 0; i < optionTexts.Count; i++)
            {
                if (optionTexts[i].StartsWith(typed, StringComparison.CurrentCultureIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Joins a date and a time of day, keeping the date's DateTimeKind.</summary>
        internal static DateTime Combine(DateTime date, TimeSpan time, DateTimeKind kind) =>
            DateTime.SpecifyKind(date.Date.Add(Normalize(time)), kind);
    }
}
