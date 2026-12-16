using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AppsByTAP.BlazorFluentUI.Components.DatePicker;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class CalendarDateLogicTests
    {
        private static DateTime Day(int year, int month, int day) => new(year, month, day);

        public static IEnumerable<object[]> FirstDays() =>
            Enum.GetValues<DayOfWeek>().Select(day => new object[] { day });

        [Theory]
        [MemberData(nameof(FirstDays))]
        public void MonthGridStartsOnTheFirstDayOfWeekAndHoldsTheWholeMonth(DayOfWeek firstDayOfWeek)
        {
            foreach (var month in new[] { Day(2024, 2, 1), Day(2026, 2, 1), Day(2026, 12, 1) })
            {
                var cells = CalendarDateLogic.GetMonthCells(month, firstDayOfWeek);

                Assert.Equal(42, cells.Length);
                Assert.Equal(firstDayOfWeek, cells[0]!.Value.DayOfWeek);
                Assert.Equal(
                    DateTime.DaysInMonth(month.Year, month.Month),
                    cells.Count(cell => cell!.Value.Month == month.Month));
                Assert.True(Array.IndexOf(cells, (DateTime?)month) < 7);
            }
        }

        [Fact]
        public void MonthThatStartsOnTheFirstDayOfWeekHasNoLeadingDays()
        {
            // 1 February 2026 is a Sunday.
            var cells = CalendarDateLogic.GetMonthCells(Day(2026, 2, 1), DayOfWeek.Sunday);

            Assert.Equal(Day(2026, 2, 1), cells[0]);
        }

        [Fact]
        public void MonthGridLeavesGapsAtTheLimitsOfDateTime()
        {
            var firstMonth = CalendarDateLogic.GetMonthCells(Day(1, 1, 1), DayOfWeek.Sunday);
            var lastMonth = CalendarDateLogic.GetMonthCells(Day(9999, 12, 1), DayOfWeek.Sunday);

            // 1 January 0001 is a Monday, so the Sunday before it cannot exist.
            Assert.Null(firstMonth[0]);
            Assert.Equal(DateTime.MinValue, firstMonth[1]);
            Assert.Null(lastMonth[41]);
            Assert.Contains((DateTime?)DateTime.MaxValue.Date, lastMonth);
        }

        [Fact]
        public void ArithmeticStopsAtTheLimitsOfDateTime()
        {
            Assert.Equal(DateTime.MinValue.Date, CalendarDateLogic.AddDays(DateTime.MinValue, -1));
            Assert.Equal(DateTime.MaxValue.Date, CalendarDateLogic.AddDays(DateTime.MaxValue, 1));
            Assert.Equal(DateTime.MinValue.Date, CalendarDateLogic.AddMonths(Day(1, 1, 15), -1));
            Assert.Equal(DateTime.MaxValue.Date, CalendarDateLogic.AddMonths(Day(9999, 12, 15), 1));
            Assert.Equal(DateTime.MinValue.Date, CalendarDateLogic.AddYears(Day(5, 6, 1), -10));
            Assert.Equal(DateTime.MaxValue.Date, CalendarDateLogic.AddYears(Day(9995, 6, 1), 10));
        }

        [Fact]
        public void AddingMonthsKeepsTheDayWhereTheMonthAllows()
        {
            Assert.Equal(Day(2026, 2, 28), CalendarDateLogic.AddMonths(Day(2026, 1, 31), 1));
            Assert.Equal(Day(2024, 2, 29), CalendarDateLogic.AddMonths(Day(2024, 1, 31), 1));
        }

        [Fact]
        public void RangeIncludesBothEndsAndIgnoresTimes()
        {
            var start = new DateTime(2026, 3, 10, 18, 0, 0);
            var end = new DateTime(2026, 3, 20, 2, 0, 0);

            Assert.True(CalendarDateLogic.IsInRange(Day(2026, 3, 10), start, end));
            Assert.True(CalendarDateLogic.IsInRange(new DateTime(2026, 3, 20, 23, 0, 0), start, end));
            Assert.False(CalendarDateLogic.IsInRange(Day(2026, 3, 9), start, end));
            Assert.False(CalendarDateLogic.IsInRange(Day(2026, 3, 21), start, end));
        }

        [Fact]
        public void AnEndBeforeTheStartIsTreatedAsTheStart()
        {
            var range = CalendarDateLogic.GetRange(Day(2026, 3, 10), Day(2026, 3, 1));

            Assert.Equal((Day(2026, 3, 10), Day(2026, 3, 10)), range);
        }

        [Fact]
        public void ClampMovesADateIntoTheRange()
        {
            Assert.Equal(Day(2026, 3, 10), CalendarDateLogic.Clamp(Day(2020, 1, 1), Day(2026, 3, 10), Day(2026, 3, 20)));
            Assert.Equal(Day(2026, 3, 20), CalendarDateLogic.Clamp(Day(2030, 1, 1), Day(2026, 3, 10), Day(2026, 3, 20)));
            Assert.Equal(Day(2026, 3, 15), CalendarDateLogic.Clamp(Day(2026, 3, 15), null, null));
        }

        [Fact]
        public void BlackoutRangesCoverSingleDaysRangesAndOverlaps()
        {
            var blackouts = new List<CalendarDateRange>
            {
                new(new DateTime(2026, 5, 1, 13, 0, 0)),
                new(Day(2026, 5, 20), Day(2026, 5, 10)),
                new(Day(2026, 5, 15), Day(2026, 5, 25))
            };

            Assert.True(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 1), blackouts));
            Assert.False(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 2), blackouts));
            Assert.True(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 10), blackouts));
            Assert.True(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 25), blackouts));
            Assert.False(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 26), blackouts));
            Assert.False(CalendarDateLogic.IsBlackedOut(Day(2026, 5, 26), null));
        }

        [Fact]
        public void ReversedBlackoutEndsAreSwapped()
        {
            var range = new CalendarDateRange(Day(2026, 5, 20), Day(2026, 5, 10));

            Assert.Equal(Day(2026, 5, 10), range.Start);
            Assert.Equal(Day(2026, 5, 20), range.End);
        }

        [Fact]
        public void SelectableNeedsToBeInRangeAndNotBlackedOut()
        {
            var blackouts = new[] { new CalendarDateRange(Day(2026, 3, 15)) };

            Assert.True(CalendarDateLogic.IsSelectable(Day(2026, 3, 14), Day(2026, 3, 10), Day(2026, 3, 20), blackouts));
            Assert.False(CalendarDateLogic.IsSelectable(Day(2026, 3, 15), Day(2026, 3, 10), Day(2026, 3, 20), blackouts));
            Assert.False(CalendarDateLogic.IsSelectable(Day(2026, 3, 21), Day(2026, 3, 10), Day(2026, 3, 20), blackouts));
        }

        [Theory]
        [InlineData(2019, 2010)]
        [InlineData(2020, 2020)]
        [InlineData(2029, 2020)]
        [InlineData(5, 0)]
        public void DecadeStartsOnTheRoundYear(int year, int expected)
        {
            Assert.Equal(expected, CalendarDateLogic.GetDecadeStart(year));
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("en-GB")]
        [InlineData("de-DE")]
        [InlineData("fr-FR")]
        [InlineData("th-TH")]
        [InlineData("ar-SA")]
        public void FormattedDatesCanBeReadBack(string name)
        {
            var culture = CalendarDateLogic.GetGregorianCulture(CultureInfo.GetCultureInfo(name));
            var date = Day(2026, 3, 5);

            Assert.IsType<GregorianCalendar>(culture.DateTimeFormat.Calendar);

            foreach (var format in Enum.GetValues<DatePickerFormat>())
            {
                var text = CalendarDateLogic.Format(date, format, culture);

                Assert.True(CalendarDateLogic.TryParse(text, culture, out var parsed), $"{name} {format}: {text}");
                Assert.Equal(date, parsed);
            }
        }

        [Fact]
        public void ShortTextFollowsTheCulture()
        {
            Assert.True(CalendarDateLogic.TryParse("3/5/2026", CultureInfo.GetCultureInfo("en-US"), out var american));
            Assert.True(CalendarDateLogic.TryParse("3/5/2026", CultureInfo.GetCultureInfo("en-GB"), out var british));

            Assert.Equal(Day(2026, 3, 5), american);
            Assert.Equal(Day(2026, 5, 3), british);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("tomorrow")]
        [InlineData("10:30")]
        [InlineData("2/30/2026")]
        public void TextThatIsNotADateIsRejected(string text)
        {
            Assert.False(CalendarDateLogic.TryParse(text, CultureInfo.GetCultureInfo("en-US"), out _));
        }

        [Fact]
        public void FormattingNothingGivesEmptyText()
        {
            Assert.Equal(string.Empty, CalendarDateLogic.Format(null, DatePickerFormat.Long, CultureInfo.InvariantCulture));
        }

        [Fact]
        public void FirstDayOfWeekComesFromTheCultureUnlessSet()
        {
            var german = CultureInfo.GetCultureInfo("de-DE");

            Assert.Equal(DayOfWeek.Monday, CalendarDateLogic.GetFirstDayOfWeek(null, german));
            Assert.Equal(DayOfWeek.Saturday, CalendarDateLogic.GetFirstDayOfWeek(DayOfWeek.Saturday, german));
        }
    }
}
