using System;

namespace AppsByTAP.BlazorFluentUI.Components.Layout
{
    /// <summary>Span rules shared by GridItem and its tests.</summary>
    internal static class GridLogic
    {
        internal const int Columns = 12;

        /// <summary>Breakpoint names, smallest first. Each applies from its minimum width up.</summary>
        internal static readonly string[] Breakpoints = { "xs", "sm", "md", "lg", "xl", "xxl" };

        /// <summary>
        /// Resolves the span at each breakpoint: an unset breakpoint inherits the next smaller one, and Xs defaults to all twelve columns.
        /// Values are clamped to 1-12; 0 or less hides the item at that breakpoint and is returned as 0.
        /// </summary>
        internal static int[] ResolveSpans(int? xs, int? sm, int? md, int? lg, int? xl, int? xxl)
        {
            int?[] given = { xs, sm, md, lg, xl, xxl };
            int[] spans = new int[given.Length];
            int current = Columns;

            for (int i = 0; i < given.Length; i++)
            {
                if (given[i].HasValue)
                {
                    current = Clamp(given[i].Value);
                }

                spans[i] = current;
            }

            return spans;
        }

        internal static int Clamp(int span) => span <= 0 ? 0 : Math.Min(span, Columns);

        internal static string CssClasses(int[] spans)
        {
            var classes = new string[spans.Length];

            for (int i = 0; i < spans.Length; i++)
            {
                classes[i] = $"grid-item-{Breakpoints[i]}-{spans[i]}";
            }

            return string.Join(" ", classes);
        }
    }
}
