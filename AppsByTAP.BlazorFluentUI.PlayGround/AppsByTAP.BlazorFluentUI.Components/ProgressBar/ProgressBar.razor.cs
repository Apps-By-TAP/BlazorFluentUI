using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using System;

namespace AppsByTAP.BlazorFluentUI.Components.ProgressBar
{
    /// <summary>
    /// A WPF-style progress bar: Value between Minimum and Maximum, or an animated bar when IsIndeterminate.
    /// </summary>
    public partial class ProgressBar : BaseComponentViewModel
    {
        [Parameter]
        public double Value { get; set; }

        [Parameter]
        public double Minimum { get; set; }

        [Parameter]
        public double Maximum { get; set; } = 100;

        /// <summary>Shows a moving bar for work whose length is unknown. Value is then ignored.</summary>
        [Parameter]
        public bool IsIndeterminate { get; set; }

        /// <summary>Text above the bar; also its accessible name.</summary>
        [Parameter]
        public string Label { get; set; }

        /// <summary>Text under the bar, such as "3 of 10 files".</summary>
        [Parameter]
        public string Description { get; set; }

        /// <summary>Bar thickness in pixels.</summary>
        [Parameter]
        public int BarHeight { get; set; } = 2;

        /// <summary>Accessible name used when there is no Label.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Progress";

        /// <summary>What screen readers say instead of the percentage, such as "3 of 10 files".</summary>
        [Parameter]
        public string AriaValueText { get; set; }

        private readonly string _labelId = $"progress-label-{Guid.NewGuid():N}";
        private readonly string _descriptionId = $"progress-description-{Guid.NewGuid():N}";

        private double Percent => PercentOf(Value, Minimum, Maximum);

        /// <summary>Value as a percentage of the range, clamped to 0-100 and rounded to one decimal.</summary>
        internal static double PercentOf(double value, double minimum, double maximum)
        {
            if (double.IsNaN(value) || maximum <= minimum)
            {
                return 0;
            }

            var percent = (value - minimum) / (maximum - minimum) * 100;
            return Math.Round(Math.Clamp(percent, 0, 100), 1);
        }
    }
}
