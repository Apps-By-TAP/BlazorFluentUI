using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Skeleton
{
    /// <summary>
    /// A placeholder shape shown while content loads. Wrap the real content as ChildContent and set
    /// IsLoading to false when it is ready, or use a Skeleton on its own as one shape.
    /// </summary>
    public partial class Skeleton : BaseComponentViewModel
    {
        /// <summary>While true (the default) the placeholder shows; when false, ChildContent shows instead.</summary>
        [Parameter]
        public bool IsLoading { get; set; } = true;

        /// <summary>The real content, rendered once IsLoading is false.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>A custom placeholder, usually several Skeletons, shown instead of Shape while loading.</summary>
        [Parameter]
        public RenderFragment Template { get; set; }

        [Parameter]
        public SkeletonShape Shape { get; set; } = SkeletonShape.Rectangle;

        [Parameter]
        public SkeletonAnimation Animation { get; set; } = SkeletonAnimation.Wave;

        /// <summary>CSS width. Defaults to 100%, or 32px for a circle.</summary>
        [Parameter]
        public string Width { get; set; }

        /// <summary>CSS height. Defaults to 16px for a rectangle, the width for a circle and 12px per text line.</summary>
        [Parameter]
        public string Height { get; set; }

        /// <summary>Number of text lines when Shape is Text. The last of several lines is shorter.</summary>
        [Parameter]
        public int Lines { get; set; } = 1;

        /// <summary>Visually hidden text read by screen readers while loading.</summary>
        [Parameter]
        public string LoadingLabel { get; set; } = "Loading";

        private string ShapeStyle => Shape == SkeletonShape.Circle
            ? $"width: {Width ?? "32px"}; height: {Height ?? Width ?? "32px"};"
            : $"width: {Width ?? "100%"}; height: {Height ?? "16px"};";

        /// <summary>Width of text line <paramref name="index"/>: full width, except a shorter last line when there are several.</summary>
        internal static string LineWidth(int index, int lines) =>
            lines > 1 && index == lines - 1 ? "60%" : "100%";
    }
}
