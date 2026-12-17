namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>How a Badge or CounterBadge fills its color.</summary>
    public enum BadgeAppearance
    {
        /// <summary>Solid background in the badge color.</summary>
        Filled,
        /// <summary>No background or border; only the text and icon take the color.</summary>
        Ghost,
        /// <summary>A border and text in the badge color.</summary>
        Outline,
        /// <summary>A light wash of the badge color behind text in that color.</summary>
        Tint
    }

    /// <summary>The meaning a badge conveys through its color.</summary>
    public enum BadgeColor
    {
        Brand,
        Danger,
        Important,
        Informative,
        Severe,
        Subtle,
        Success,
        Warning
    }

    /// <summary>Badge height. Tiny and ExtraSmall are dots too small to show text.</summary>
    public enum BadgeSize
    {
        Tiny,
        ExtraSmall,
        Small,
        Medium,
        Large,
        ExtraLarge
    }

    /// <summary>Corner rounding of a badge.</summary>
    public enum BadgeShape
    {
        Circular,
        Rounded,
        Square
    }

    /// <summary>A person's availability, shown by PresenceBadge and Persona.</summary>
    public enum PresenceStatus
    {
        Available,
        Away,
        Busy,
        DoNotDisturb,
        Offline,
        OutOfOffice,
        Unknown
    }
}

namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>Which side of the text a Badge icon sits on.</summary>
    public enum BadgeIconPosition
    {
        Before,
        After
    }
}
