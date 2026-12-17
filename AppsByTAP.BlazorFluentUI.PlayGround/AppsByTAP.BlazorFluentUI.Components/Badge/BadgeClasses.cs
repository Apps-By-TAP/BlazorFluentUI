namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>CSS class names shared by Badge and CounterBadge.</summary>
    internal static class BadgeClasses
    {
        public static string For(BadgeAppearance appearance) => "fluent-badge-" + appearance.ToString().ToLowerInvariant();

        public static string For(BadgeColor color) => "fluent-badge-color-" + color.ToString().ToLowerInvariant();

        public static string For(BadgeSize size) => size switch
        {
            BadgeSize.Tiny => "fluent-badge-tiny",
            BadgeSize.ExtraSmall => "fluent-badge-extra-small",
            BadgeSize.Small => "fluent-badge-small",
            BadgeSize.Large => "fluent-badge-large",
            BadgeSize.ExtraLarge => "fluent-badge-extra-large",
            _ => "fluent-badge-medium"
        };

        public static string For(BadgeShape shape) => "fluent-badge-" + shape.ToString().ToLowerInvariant();

        /// <summary>Tiny and ExtraSmall badges are dots: they hide their text and icon.</summary>
        public static bool IsDotSize(BadgeSize size) => size is BadgeSize.Tiny or BadgeSize.ExtraSmall;
    }
}
