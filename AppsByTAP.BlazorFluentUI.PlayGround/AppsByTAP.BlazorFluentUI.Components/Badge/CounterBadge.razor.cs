using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>A Badge that shows a count, such as unread messages, and caps it at <see cref="OverflowCount"/>.</summary>
    public partial class CounterBadge : BaseComponentViewModel
    {
        [Parameter]
        public int Count { get; set; }

        /// <summary>Largest count shown as a number; larger counts show as "99+".</summary>
        [Parameter]
        public int OverflowCount { get; set; } = 99;

        /// <summary>Show the badge when <see cref="Count"/> is 0. Hidden by default.</summary>
        [Parameter]
        public bool ShowZero { get; set; }

        /// <summary>Show a dot without the number.</summary>
        [Parameter]
        public bool IsDot { get; set; }

        /// <summary>Filled or Ghost. Outline and Tint fall back to Filled.</summary>
        [Parameter]
        public BadgeAppearance Appearance { get; set; } = BadgeAppearance.Filled;

        [Parameter]
        public BadgeColor Color { get; set; } = BadgeColor.Brand;

        [Parameter]
        public BadgeSize Size { get; set; } = BadgeSize.Medium;

        [Parameter]
        public BadgeShape Shape { get; set; } = BadgeShape.Circular;

        /// <summary>Accessible name, for example "5 unread messages". Without it, only the number is read.</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        private BadgeAppearance EffectiveAppearance =>
            Appearance == BadgeAppearance.Ghost ? BadgeAppearance.Ghost : BadgeAppearance.Filled;

        /// <summary>
        /// The text a counter shows, or null when it is hidden: when it is a dot, or the count is 0 and
        /// <paramref name="showZero"/> is false. Counts above <paramref name="overflowCount"/> show as "{overflowCount}+".
        /// </summary>
        public static string DisplayText(int count, int overflowCount, bool showZero, bool isDot)
        {
            if (isDot || (count == 0 && !showZero))
            {
                return null;
            }

            if (overflowCount >= 0 && count > overflowCount)
            {
                return overflowCount.ToString(CultureInfo.CurrentCulture) + "+";
            }

            return count.ToString(CultureInfo.CurrentCulture);
        }
    }
}
