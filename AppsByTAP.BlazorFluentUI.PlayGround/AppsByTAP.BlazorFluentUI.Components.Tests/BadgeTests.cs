using AppsByTAP.BlazorFluentUI.Components.Badge;
using AppsByTAP.BlazorFluentUI.Components.Persona;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class BadgeTests
    {
        [Theory]
        [InlineData(5, 99, false, false, "5")]
        [InlineData(99, 99, false, false, "99")]
        [InlineData(100, 99, false, false, "99+")]
        [InlineData(12, 9, false, false, "9+")]
        [InlineData(0, 99, false, false, null)]
        [InlineData(0, 99, true, false, "0")]
        [InlineData(7, 99, false, true, null)]
        public void CounterShowsCountCappedAtOverflow(int count, int overflow, bool showZero, bool isDot, string expected)
        {
            Assert.Equal(expected, CounterBadge.DisplayText(count, overflow, showZero, isDot));
        }

        [Theory]
        [InlineData(PresenceStatus.Available, false, "Available")]
        [InlineData(PresenceStatus.DoNotDisturb, false, "Do not disturb")]
        [InlineData(PresenceStatus.Unknown, false, "Status unknown")]
        [InlineData(PresenceStatus.Busy, true, "Busy, out of office")]
        [InlineData(PresenceStatus.OutOfOffice, true, "Out of office")]
        public void PresenceLabelNamesTheStatus(PresenceStatus status, bool isOutOfOffice, string expected)
        {
            Assert.Equal(expected, PresenceBadge.LabelFor(status, isOutOfOffice));
        }

        [Fact]
        public void EveryPresenceStatusHasItsOwnClass()
        {
            var classes = new System.Collections.Generic.HashSet<string>();

            foreach (var status in System.Enum.GetValues<PresenceStatus>())
            {
                Assert.True(classes.Add(PresenceBadge.StatusClass(status)));
            }
        }

        [Theory]
        [InlineData(BadgeSize.Tiny, true)]
        [InlineData(BadgeSize.ExtraSmall, true)]
        [InlineData(BadgeSize.Small, false)]
        [InlineData(BadgeSize.ExtraLarge, false)]
        public void OnlyTheSmallestSizesAreDots(BadgeSize size, bool isDot)
        {
            Assert.Equal(isDot, BadgeClasses.IsDotSize(size));
        }

        [Theory]
        [InlineData(20, BadgeSize.ExtraSmall)]
        [InlineData(32, BadgeSize.Small)]
        [InlineData(48, BadgeSize.Medium)]
        [InlineData(64, BadgeSize.Large)]
        [InlineData(96, BadgeSize.ExtraLarge)]
        public void PersonaPresenceGrowsWithTheAvatar(int size, BadgeSize expected)
        {
            Assert.Equal(expected, PersonaViewModel.PresenceSizeFor(size));
        }
    }
}
