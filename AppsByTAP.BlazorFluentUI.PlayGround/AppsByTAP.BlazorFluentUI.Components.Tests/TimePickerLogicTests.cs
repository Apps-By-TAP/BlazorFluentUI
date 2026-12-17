using System;
using System.Globalization;
using System.Linq;
using AppsByTAP.BlazorFluentUI.Components.DatePicker;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class TimePickerLogicTests
    {
        private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");
        private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

        [Theory]
        [InlineData("2:30 PM", 14, 30, 0)]
        [InlineData("2pm", 14, 0, 0)]
        [InlineData("2 p.m.", 14, 0, 0)]
        [InlineData("12am", 0, 0, 0)]
        [InlineData("12 PM", 12, 0, 0)]
        [InlineData("14:30", 14, 30, 0)]
        [InlineData("1430", 14, 30, 0)]
        [InlineData("930", 9, 30, 0)]
        [InlineData("9", 9, 0, 0)]
        [InlineData("14:30:15", 14, 30, 15)]
        [InlineData("143015", 14, 30, 15)]
        [InlineData(" 7.45 ", 7, 45, 0)]
        [InlineData("1030p", 22, 30, 0)]
        public void ReadsCommonTypedForms(string text, int hour, int minute, int second)
        {
            Assert.True(TimePickerLogic.TryParse(text, Us, out TimeSpan time));
            Assert.Equal(new TimeSpan(hour, minute, second), time);
        }

        [Theory]
        [InlineData("")]
        [InlineData("noon-ish")]
        [InlineData("25:00")]
        [InlineData("12:60")]
        [InlineData("13pm")]
        [InlineData("0am")]
        [InlineData("12/3/2026")]
        public void RejectsTextThatIsNotATime(string text)
        {
            Assert.False(TimePickerLogic.TryParse(text, Us, out _));
        }

        [Fact]
        public void ReadsTheCulturesOwnFormat()
        {
            Assert.True(TimePickerLogic.TryParse("14:05", German, out TimeSpan time));
            Assert.Equal(new TimeSpan(14, 5, 0), time);
        }

        [Fact]
        public void FormatsWithTheCulturesPatterns()
        {
            var time = new TimeSpan(14, 5, 9);
            Assert.Equal("2:05 PM", TimePickerLogic.Format(time, TimePickerFormat.Short, Us));
            Assert.Equal("2:05:09 PM", TimePickerLogic.Format(time, TimePickerFormat.Long, Us));
            Assert.Equal("14:05", TimePickerLogic.Format(time, TimePickerFormat.Short, German));
            Assert.Equal(string.Empty, TimePickerLogic.Format(null, TimePickerFormat.Short, Us));
        }

        [Fact]
        public void NormalizeKeepsOnlyTheTimeOfDayToTheSecond()
        {
            Assert.Equal(new TimeSpan(1, 0, 0), TimePickerLogic.Normalize(new TimeSpan(1, 1, 0, 0)));
            Assert.Equal(new TimeSpan(23, 0, 0), TimePickerLogic.Normalize(TimeSpan.FromHours(-1)));
            Assert.Equal(new TimeSpan(10, 0, 5), TimePickerLogic.Normalize(new TimeSpan(0, 10, 0, 5, 900)));
        }

        [Fact]
        public void OptionsStepFromMidnightWithinTheLimits()
        {
            var options = TimePickerLogic.Options(new TimeSpan(9, 10, 0), new TimeSpan(10, 0, 0), 15);
            Assert.Equal(new[] { "09:15", "09:30", "09:45", "10:00" }, options.Select(o => o.ToString(@"hh\:mm")));
        }

        [Fact]
        public void AFullDayOfHalfHoursHas48Options()
        {
            var options = TimePickerLogic.Options(null, null, 30);
            Assert.Equal(48, options.Count);
            Assert.Equal(TimeSpan.Zero, options[0]);
            Assert.Equal(new TimeSpan(23, 30, 0), options[^1]);
        }

        [Fact]
        public void NearestIndexPicksTheOptionAtOrBeforeTheValue()
        {
            var options = TimePickerLogic.Options(null, null, 60);
            Assert.Equal(9, TimePickerLogic.NearestIndex(options, new TimeSpan(9, 40, 0)));
            Assert.Equal(0, TimePickerLogic.NearestIndex(options, null));
            Assert.Equal(-1, TimePickerLogic.NearestIndex(Array.Empty<TimeSpan>(), null));
        }

        [Fact]
        public void TypeAheadMatchesTheStartOfAnOption()
        {
            var texts = new[] { "9:00 AM", "9:30 AM", "10:00 AM" };
            Assert.Equal(2, TimePickerLogic.MatchIndex(texts, "10"));
            Assert.Equal(1, TimePickerLogic.MatchIndex(texts, "9:3"));
            Assert.Equal(-1, TimePickerLogic.MatchIndex(texts, "11"));
        }

        [Fact]
        public void RangeIsInclusive()
        {
            Assert.True(TimePickerLogic.IsInRange(new TimeSpan(9, 0, 0), new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0)));
            Assert.False(TimePickerLogic.IsInRange(new TimeSpan(17, 0, 1), null, new TimeSpan(17, 0, 0)));
        }

        [Fact]
        public void CombineKeepsTheKind()
        {
            DateTime value = TimePickerLogic.Combine(new DateTime(2026, 12, 16, 5, 0, 0), new TimeSpan(14, 30, 0), DateTimeKind.Utc);
            Assert.Equal(new DateTime(2026, 12, 16, 14, 30, 0), value);
            Assert.Equal(DateTimeKind.Utc, value.Kind);
        }
    }
}
