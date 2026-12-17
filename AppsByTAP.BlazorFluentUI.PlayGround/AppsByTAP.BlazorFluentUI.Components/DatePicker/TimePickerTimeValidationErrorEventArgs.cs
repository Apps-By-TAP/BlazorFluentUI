using System;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>Describes text that a TimePicker rejected.</summary>
    public sealed class TimePickerTimeValidationErrorEventArgs : EventArgs
    {
        public TimePickerTimeValidationErrorEventArgs(string text, TimePickerTimeValidationErrorReason reason)
        {
            Text = text;
            Reason = reason;
        }

        public string Text { get; }

        public TimePickerTimeValidationErrorReason Reason { get; }
    }
}
