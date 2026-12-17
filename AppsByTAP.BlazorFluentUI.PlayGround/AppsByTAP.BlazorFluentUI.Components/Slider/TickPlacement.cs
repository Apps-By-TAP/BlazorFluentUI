namespace AppsByTAP.BlazorFluentUI.Components.Slider
{
    /// <summary>Where a Slider draws its tick marks, as WPF's TickPlacement.</summary>
    public enum TickPlacement
    {
        /// <summary>No tick marks.</summary>
        None,
        /// <summary>Above a horizontal slider, left of a vertical one.</summary>
        TopLeft,
        /// <summary>Below a horizontal slider, right of a vertical one.</summary>
        BottomRight,
        /// <summary>On both sides.</summary>
        Both
    }
}
