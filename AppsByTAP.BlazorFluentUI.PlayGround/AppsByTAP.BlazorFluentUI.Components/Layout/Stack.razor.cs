using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.DataGrid;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Layout
{
    /// <summary>Lays its children out in a row or a column with even spacing, as WPF's StackPanel.</summary>
    public partial class Stack : BaseComponentViewModel
    {
        /// <summary>Vertical (the default) stacks children top to bottom; Horizontal places them left to right.</summary>
        [Parameter]
        public GroupDirection Orientation { get; set; } = GroupDirection.Vertical;

        /// <summary>CSS length between children.</summary>
        [Parameter]
        public string Spacing { get; set; } = "8px";

        /// <summary>Horizontal placement of the children.</summary>
        [Parameter]
        public HorizontalAlignment HorizontalAlignment { get; set; } = HorizontalAlignment.Stretch;

        /// <summary>Vertical placement of the children.</summary>
        [Parameter]
        public VerticalAlignment VerticalAlignment { get; set; } = VerticalAlignment.Stretch;

        /// <summary>Moves children that do not fit onto another line.</summary>
        [Parameter]
        public bool Wrap { get; set; }

        [Parameter]
        public string Width { get; set; }

        [Parameter]
        public string Height { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private bool IsHorizontal => Orientation == GroupDirection.Horizontal;

        // In a row the main axis is horizontal; in a column it is vertical.
        private string JustifyContent => IsHorizontal ? Map(HorizontalAlignment) : Map(VerticalAlignment);

        private string AlignItems => IsHorizontal ? Map(VerticalAlignment) : Map(HorizontalAlignment);

        private string RootStyle =>
            $"flex-direction: {(IsHorizontal ? "row" : "column")}; " +
            $"flex-wrap: {(Wrap ? "wrap" : "nowrap")}; " +
            $"gap: {Spacing}; " +
            $"justify-content: {JustifyContent}; " +
            $"align-items: {AlignItems}; " +
            (string.IsNullOrEmpty(Width) ? "" : $"width: {Width}; ") +
            (string.IsNullOrEmpty(Height) ? "" : $"height: {Height}; ") +
            Style;

        // justify-content has no stretch; flex-start is the closest.
        private static string Map(HorizontalAlignment value) => value switch
        {
            HorizontalAlignment.Center => "center",
            HorizontalAlignment.Right => "flex-end",
            HorizontalAlignment.Left => "flex-start",
            _ => "stretch"
        };

        private static string Map(VerticalAlignment value) => value switch
        {
            VerticalAlignment.Center => "center",
            VerticalAlignment.Bottom => "flex-end",
            VerticalAlignment.Top => "flex-start",
            _ => "stretch"
        };
    }
}
