using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.DataGrid;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Divider
{
    /// <summary>A line that separates content, with an optional label in the line.</summary>
    public partial class Divider : BaseComponentViewModel
    {
        /// <summary>Horizontal (the default) draws a line across; Vertical draws one down, filling the parent's height.</summary>
        [Parameter]
        public GroupDirection Orientation { get; set; } = GroupDirection.Horizontal;

        /// <summary>Optional label shown in the line.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Where the label sits along the line. Stretch is treated as Center.</summary>
        [Parameter]
        public HorizontalAlignment ContentAlignment { get; set; } = HorizontalAlignment.Center;

        [Parameter]
        public DividerAppearance Appearance { get; set; } = DividerAppearance.Default;

        /// <summary>Indents the line from both ends.</summary>
        [Parameter]
        public bool Inset { get; set; }

        private bool IsVertical => Orientation == GroupDirection.Vertical;

        private string AlignmentClass => ContentAlignment switch
        {
            HorizontalAlignment.Left => "divider-start",
            HorizontalAlignment.Right => "divider-end",
            _ => "divider-center"
        };
    }
}
