using System;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>Describes text that a DatePicker rejected.</summary>
    public sealed class DatePickerDateValidationErrorEventArgs : EventArgs
    {
        public DatePickerDateValidationErrorEventArgs(string text, DatePickerDateValidationErrorReason reason)
        {
            Text = text;
            Reason = reason;
        }

        public string Text { get; }

        public DatePickerDateValidationErrorReason Reason { get; }
    }
}
