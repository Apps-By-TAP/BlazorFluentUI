using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Common
{
    /// <summary>
    /// The 16px inline SVG status glyphs shared by MessageBar and toasts. They draw with currentColor,
    /// so the caller sets the color. The bundled icon font has no info or warning glyphs, hence SVG.
    /// </summary>
    internal static class StatusIcons
    {
        private const string Circle = "<circle cx=\"8\" cy=\"8\" r=\"6.9\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.2\" />";

        public const string Info = Circle
            + "<path d=\"M8 7.2v4.2\" stroke=\"currentColor\" stroke-width=\"1.2\" stroke-linecap=\"round\" />"
            + "<circle cx=\"8\" cy=\"5\" r=\".8\" fill=\"currentColor\" />";

        public const string Error = Circle
            + "<path d=\"M5.6 5.6l4.8 4.8M10.4 5.6l-4.8 4.8\" stroke=\"currentColor\" stroke-width=\"1.2\" stroke-linecap=\"round\" />";

        public const string Blocked = Circle
            + "<path d=\"M3.2 12.8l9.6-9.6\" stroke=\"currentColor\" stroke-width=\"1.2\" />";

        public const string Warning =
            "<path d=\"M8 1.6l6.6 12.3H1.4z\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.2\" stroke-linejoin=\"round\" />"
            + "<path d=\"M8 6v4\" stroke=\"currentColor\" stroke-width=\"1.2\" stroke-linecap=\"round\" />"
            + "<circle cx=\"8\" cy=\"11.9\" r=\".8\" fill=\"currentColor\" />";

        public const string Success = Circle
            + "<path d=\"M5 8.2l2 2 4-4.2\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" />";

        /// <summary>A decorative 16px SVG built from one of the glyph strings above.</summary>
        public static RenderFragment Render(string glyph) => builder =>
            builder.AddMarkupContent(0,
                "<svg viewBox=\"0 0 16 16\" width=\"16\" height=\"16\" focusable=\"false\" aria-hidden=\"true\">" + glyph + "</svg>");
    }
}
