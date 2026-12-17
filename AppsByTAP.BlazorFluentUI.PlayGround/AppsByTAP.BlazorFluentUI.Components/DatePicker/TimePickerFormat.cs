namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>How a TimePicker writes its time, using the culture's patterns.</summary>
    public enum TimePickerFormat
    {
        /// <summary>Hours and minutes, the culture's short time pattern (for example 2:30 PM or 14:30).</summary>
        Short,
        /// <summary>Hours, minutes, and seconds, the culture's long time pattern.</summary>
        Long
    }
}
