namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>Why a TimePicker rejected typed text.</summary>
    public enum TimePickerTimeValidationErrorReason
    {
        /// <summary>The text is not a time.</summary>
        InvalidFormat,
        /// <summary>The time is before MinTime or after MaxTime.</summary>
        OutOfRange
    }
}
