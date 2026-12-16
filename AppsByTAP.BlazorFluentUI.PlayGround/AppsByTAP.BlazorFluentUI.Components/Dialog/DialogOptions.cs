namespace AppsByTAP.BlazorFluentUI.Components.Dialog
{
    /// <summary>
    /// What <see cref="IDialogService.ShowAsync"/> shows.
    /// </summary>
    public sealed class DialogOptions
    {
        public string Title { get; set; }

        public string Message { get; set; }

        /// <summary>Text of the primary button. Choosing it completes the dialog with true.</summary>
        public string ConfirmText { get; set; } = "OK";

        /// <summary>Text of the secondary button. Null or empty hides it. Choosing it completes the dialog with false.</summary>
        public string CancelText { get; set; } = "Cancel";

        /// <summary>When true (the default) a click outside does not close the dialog. Escape always closes it with false.</summary>
        public bool IsBlocking { get; set; } = true;

        /// <summary>Uses role="alertdialog".</summary>
        public bool IsAlert { get; set; }

        /// <summary>Moves focus to the cancel button instead of the confirm button, for destructive actions.</summary>
        public bool FocusCancel { get; set; }
    }
}
