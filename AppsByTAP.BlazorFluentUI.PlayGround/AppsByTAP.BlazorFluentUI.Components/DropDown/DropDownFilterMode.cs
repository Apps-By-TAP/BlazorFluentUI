namespace AppsByTAP.BlazorFluentUI.Components.DropDown
{
    /// <summary>How an editable DropDown matches typed text against item text.</summary>
    public enum DropDownFilterMode
    {
        /// <summary>Items whose text contains the typed text anywhere.</summary>
        Contains,
        /// <summary>Items whose text starts with the typed text.</summary>
        StartsWith,
        /// <summary>No filtering: every item stays listed and typing only moves the highlight.</summary>
        None
    }
}
