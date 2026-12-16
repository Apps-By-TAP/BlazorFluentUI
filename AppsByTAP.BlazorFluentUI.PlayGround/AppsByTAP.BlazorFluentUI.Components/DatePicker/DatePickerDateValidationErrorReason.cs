namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>Why a DatePicker rejected typed text.</summary>
    public enum DatePickerDateValidationErrorReason
    {
        InvalidFormat,
        OutOfRange,
        BlackoutDate
    }
}
