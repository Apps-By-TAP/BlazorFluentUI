namespace AppsByTAP.BlazorFluentUI.Components.Slider
{
    /// <summary>Selects which value parameters a Slider reads and writes.</summary>
    public enum SliderType
    {
        /// <summary>Whole numbers: binds WholeValue, or WholeSelectionStart and WholeSelectionEnd.</summary>
        Whole,
        /// <summary>Decimals: binds DecimalValue, or DecimalSelectionStart and DecimalSelectionEnd.</summary>
        Decimal
    }
}
