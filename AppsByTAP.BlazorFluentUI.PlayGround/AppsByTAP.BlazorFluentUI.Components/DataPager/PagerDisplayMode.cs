namespace AppsByTAP.BlazorFluentUI.Components.DataPager
{
    /// <summary>Which buttons a <see cref="DataPager"/> shows, with Silverlight's <c>PagerDisplayMode</c> names.</summary>
    public enum PagerDisplayMode
    {
        /// <summary>First and last buttons around numbered page buttons.</summary>
        FirstLastNumeric,
        /// <summary>First, previous, next and last buttons around a "Page x of y" label.</summary>
        FirstLastPreviousNext,
        /// <summary>First, previous, numbered page buttons, next and last.</summary>
        FirstLastPreviousNextNumeric,
        /// <summary>Numbered page buttons only.</summary>
        Numeric,
        /// <summary>Previous and next buttons around a "Page x of y" label.</summary>
        PreviousNext,
        /// <summary>Previous, numbered page buttons and next.</summary>
        PreviousNextNumeric,
    }
}
