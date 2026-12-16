namespace AppsByTAP.BlazorFluentUI.Components.ContextualMenu
{
    /// <summary>
    /// Where the menu opens relative to its target. Start aligns the menu's left edge with the target's left edge;
    /// End aligns the right edges. The menu flips above or below, and shifts sideways, to stay in the window.
    /// </summary>
    public enum ContextualMenuPlacement
    {
        BottomStart,
        BottomEnd,
        TopStart,
        TopEnd
    }
}
