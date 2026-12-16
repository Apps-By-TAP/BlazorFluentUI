#nullable enable

using System.Globalization;
using System.Text.RegularExpressions;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// Converts WPF <c>DataGridLength</c>-style width strings to CSS: <c>"Auto"</c>, <c>"*"</c> / <c>"2*"</c> (share of the
    /// remaining width), a plain number of pixels such as <c>"120"</c>, or any CSS length such as <c>"8em"</c> or <c>"25%"</c>.
    /// </summary>
    internal static class DataGridLength
    {
        private static readonly Regex StarPattern = new(@"^\s*(\d*\.?\d*)\s*\*\s*$", RegexOptions.Compiled);
        private static readonly Regex NumberPattern = new(@"^\s*\d+(\.\d+)?\s*$", RegexOptions.Compiled);

        /// <summary>True when <paramref name="width"/> is a star width such as <c>"*"</c> or <c>"2*"</c>.</summary>
        public static bool IsStar(string? width) => width is not null && StarPattern.IsMatch(width);

        /// <summary>
        /// The CSS grid track for a column: star widths become <c>minmax(min, Nfr)</c>, <c>Auto</c> becomes
        /// <c>minmax(min, auto)</c>, and fixed widths are used as they are.
        /// </summary>
        public static string ToGridTrack(string? width, string? minWidth)
        {
            var min = string.IsNullOrWhiteSpace(minWidth) ? "0px" : ToCss(minWidth!) ?? "0px";

            if (string.IsNullOrWhiteSpace(width))
            {
                return $"minmax({min}, 1fr)";
            }

            var star = StarPattern.Match(width!);
            if (star.Success)
            {
                var factor = string.IsNullOrEmpty(star.Groups[1].Value) ? "1" : star.Groups[1].Value;
                return $"minmax({min}, {Normalize(factor)}fr)";
            }

            if (string.Equals(width!.Trim(), "auto", System.StringComparison.OrdinalIgnoreCase))
            {
                return $"minmax({min}, auto)";
            }

            return ToCss(width) ?? $"minmax({min}, 1fr)";
        }

        /// <summary>
        /// The CSS <c>width</c> of a column in table layout: fixed widths only; star and <c>Auto</c> widths return null
        /// so the browser shares the space.
        /// </summary>
        public static string? ToTableWidth(string? width)
        {
            if (string.IsNullOrWhiteSpace(width) || IsStar(width) || string.Equals(width!.Trim(), "auto", System.StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return ToCss(width);
        }

        /// <summary>A plain number becomes pixels; other values are passed through trimmed.</summary>
        public static string? ToCss(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            value = value.Trim();
            return NumberPattern.IsMatch(value) ? value + "px" : value;
        }

        private static string Normalize(string number)
            => double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
                ? parsed.ToString(CultureInfo.InvariantCulture)
                : "1";
    }
}
