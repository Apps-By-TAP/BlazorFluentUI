namespace AppsByTAP.BlazorFluentUI.Components.MessageBar
{
    /// <summary>
    /// The kind of message, which sets the icon, the colors, and whether screen readers announce it at once.
    /// </summary>
    public enum MessageBarType
    {
        Info,
        Error,
        Blocked,
        SevereWarning,
        Success,
        Warning
    }
}
