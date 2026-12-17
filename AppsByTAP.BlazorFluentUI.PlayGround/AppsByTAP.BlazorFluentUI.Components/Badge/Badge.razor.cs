using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Icon;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>A small visual label for a status, category or count.</summary>
    public partial class Badge : BaseComponentViewModel
    {
        /// <summary>Badge text. Ignored when <see cref="ChildContent"/> is set.</summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>Rich badge content. Takes precedence over <see cref="Text"/>.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Optional icon shown next to the text.</summary>
        [Parameter]
        public IconTypes? Icon { get; set; }

        [Parameter]
        public BadgeIconPosition IconPosition { get; set; } = BadgeIconPosition.Before;

        [Parameter]
        public BadgeAppearance Appearance { get; set; } = BadgeAppearance.Filled;

        [Parameter]
        public BadgeColor Color { get; set; } = BadgeColor.Brand;

        [Parameter]
        public BadgeSize Size { get; set; } = BadgeSize.Medium;

        [Parameter]
        public BadgeShape Shape { get; set; } = BadgeShape.Circular;

        /// <summary>Accessible name. When set, the badge is exposed as an image with this name; otherwise its text is read as is.</summary>
        [Parameter]
        public string AriaLabel { get; set; }
    }
}
