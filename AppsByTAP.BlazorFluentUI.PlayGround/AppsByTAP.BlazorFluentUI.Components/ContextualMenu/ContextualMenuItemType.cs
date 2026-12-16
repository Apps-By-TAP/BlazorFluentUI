namespace AppsByTAP.BlazorFluentUI.Components.ContextualMenu
{
    /// <summary>
    /// What a <see cref="ContextualMenuItem"/> renders as.
    /// </summary>
    public enum ContextualMenuItemType
    {
        /// <summary>A command, link, checkable item or submenu.</summary>
        Normal,
        /// <summary>A horizontal line between groups of items.</summary>
        Divider,
        /// <summary>A non-interactive group title.</summary>
        Header
    }
}
