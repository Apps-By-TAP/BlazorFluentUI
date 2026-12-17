using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AppsByTAP.BlazorFluentUI.Components.Slider
{
    /// <summary>
    /// A WPF-style slider for one value or, with IsSelectionRangeEnabled, a start and an end. Whole and decimal values use the
    /// same names as SpinButton: WholeValue and DecimalValue.
    /// </summary>
    public partial class Slider : BaseComponentViewModel, IDisposable
    {
        private const double ThumbSize = 16;

        [CascadingParameter]
        private EditContext EditContext { get; set; }

        /// <summary>Whole (default) binds the Whole* parameters; Decimal binds the Decimal* parameters.</summary>
        [Parameter]
        public SliderType Type { get; set; } = SliderType.Whole;

        [Parameter]
        public int WholeValue { get; set; }
        [Parameter]
        public EventCallback<int> WholeValueChanged { get; set; }
        [Parameter]
        public Expression<Func<int>> WholeValueExpression { get; set; }

        [Parameter]
        public double DecimalValue { get; set; }
        [Parameter]
        public EventCallback<double> DecimalValueChanged { get; set; }
        [Parameter]
        public Expression<Func<double>> DecimalValueExpression { get; set; }

        /// <summary>Shows two thumbs that bind the *SelectionStart and *SelectionEnd parameters instead of the value.</summary>
        [Parameter]
        public bool IsSelectionRangeEnabled { get; set; }

        [Parameter]
        public int WholeSelectionStart { get; set; }
        [Parameter]
        public EventCallback<int> WholeSelectionStartChanged { get; set; }
        [Parameter]
        public int WholeSelectionEnd { get; set; }
        [Parameter]
        public EventCallback<int> WholeSelectionEndChanged { get; set; }

        [Parameter]
        public double DecimalSelectionStart { get; set; }
        [Parameter]
        public EventCallback<double> DecimalSelectionStartChanged { get; set; }
        [Parameter]
        public double DecimalSelectionEnd { get; set; }
        [Parameter]
        public EventCallback<double> DecimalSelectionEndChanged { get; set; }

        [Parameter]
        public double MinValue { get; set; }
        [Parameter]
        public double MaxValue { get; set; } = 100;

        /// <summary>Distance moved by the arrow keys and the smallest step while dragging.</summary>
        [Parameter]
        public double IncrementAmount { get; set; } = 1;

        /// <summary>Decimal places kept for Decimal sliders.</summary>
        [Parameter]
        public int RoundingPlaces { get; set; } = 1;

        /// <summary>Distance between tick marks.</summary>
        [Parameter]
        public double TickFrequency { get; set; } = 1;

        [Parameter]
        public TickPlacement TickPlacement { get; set; } = TickPlacement.None;

        /// <summary>Makes the thumb stop only on tick marks.</summary>
        [Parameter]
        public bool IsSnapToTickEnabled { get; set; }

        /// <summary>Horizontal (default) or Vertical.</summary>
        [Parameter]
        public GroupDirection Orientation { get; set; } = GroupDirection.Horizontal;

        /// <summary>Puts the minimum on the right (horizontal) or at the top (vertical).</summary>
        [Parameter]
        public bool IsDirectionReversed { get; set; }

        /// <summary>Shows the current value, or the range, next to the slider.</summary>
        [Parameter]
        public bool ShowValue { get; set; }

        [Parameter]
        public string Label { get; set; }

        [Parameter]
        public LabelPosition LabelPosition { get; set; } = LabelPosition.Above;

        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>Length of a horizontal slider.</summary>
        [Parameter]
        public string Width { get; set; } = "300px";

        /// <summary>Length of a vertical slider.</summary>
        [Parameter]
        public string Height { get; set; } = "200px";

        /// <summary>Accessible name of the start thumb in range mode, after the Label.</summary>
        [Parameter]
        public string SelectionStartAriaLabel { get; set; } = "start";

        /// <summary>Accessible name of the end thumb in range mode, after the Label.</summary>
        [Parameter]
        public string SelectionEndAriaLabel { get; set; } = "end";

        private readonly string _labelId = $"slider-label-{Guid.NewGuid():N}";

        // Writing the value in a second, equal form makes Blazor update a thumb the browser moved past where we stopped it.
        private bool _valueAltFormat;
        private bool _startAltFormat;
        private bool _endAltFormat;

        private EditContext _subscribedContext;
        private FieldIdentifier? _fieldIdentifier;

        private bool IsWhole => Type == SliderType.Whole;
        private bool IsVertical => Orientation == GroupDirection.Vertical;
        private double Min => SliderLogic.Range(MinValue, MaxValue).Min;
        private double Max => SliderLogic.Range(MinValue, MaxValue).Max;
        private double StepSize => SliderLogic.Step(Type, IncrementAmount, IsSnapToTickEnabled, TickFrequency);

        private double CurrentValue => Normalize(IsWhole ? WholeValue : DecimalValue);
        private double CurrentStart => Normalize(IsWhole ? WholeSelectionStart : DecimalSelectionStart);
        private double CurrentEnd => Normalize(IsWhole ? WholeSelectionEnd : DecimalSelectionEnd);

        // When the thumbs meet in the upper half only the start thumb can move, so it must be the one on top.
        private bool StartOnTop => CurrentStart >= CurrentEnd && CurrentStart > (Min + Max) / 2;

        private string FieldCssClass =>
            EditContext != null && _fieldIdentifier.HasValue ? EditContext.FieldCssClass(_fieldIdentifier.Value) : string.Empty;

        private bool IsInvalid =>
            EditContext != null && _fieldIdentifier.HasValue && !EditContext.IsValid(_fieldIdentifier.Value);

        // Where along the track the minimum sits, and which size property runs along it.
        private string StartEdge => IsVertical ? (IsDirectionReversed ? "top" : "bottom") : (IsDirectionReversed ? "right" : "left");
        private string SizeProperty => IsVertical ? "height" : "width";

        protected override void OnParametersSet()
        {
            _fieldIdentifier = IsSelectionRangeEnabled ? null
                : IsWhole ? (WholeValueExpression == null ? null : FieldIdentifier.Create(WholeValueExpression))
                : (DecimalValueExpression == null ? null : FieldIdentifier.Create(DecimalValueExpression));

            if (!ReferenceEquals(_subscribedContext, EditContext))
            {
                Unsubscribe();
                _subscribedContext = EditContext;

                if (_subscribedContext != null)
                {
                    _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
                }
            }
        }

        private double Normalize(double value) => SliderLogic.Normalize(value, MinValue, MaxValue, StepSize, Type, RoundingPlaces);

        private static double? Parse(object value) =>
            double.TryParse(value?.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) ? parsed : null;

        private static string Invariant(double value) => value.ToString("R", CultureInfo.InvariantCulture);

        // "50e0" is the same number as "50" to the browser but a different string to the renderer.
        private static string ValueAttribute(double value, bool altFormat) => Invariant(value) + (altFormat ? "e0" : "");

        private string Display(double value) =>
            IsWhole ? value.ToString("N0", CultureInfo.CurrentCulture) : value.ToString("N" + Math.Clamp(RoundingPlaces, 0, 15), CultureInfo.CurrentCulture);

        private string Position(double value) =>
            $"calc({ThumbSize / 2}px + (100% - {ThumbSize}px) * {Invariant(SliderLogic.Percent(value, MinValue, MaxValue) / 100)})";

        private string FillStyle()
        {
            if (!IsSelectionRangeEnabled)
            {
                return $"{StartEdge}: 0; {SizeProperty}: {Position(CurrentValue)};";
            }

            double start = Math.Min(CurrentStart, CurrentEnd);
            double end = Math.Max(CurrentStart, CurrentEnd);
            string span = Invariant((SliderLogic.Percent(end, MinValue, MaxValue) - SliderLogic.Percent(start, MinValue, MaxValue)) / 100);
            return $"{StartEdge}: {Position(start)}; {SizeProperty}: calc((100% - {ThumbSize}px) * {span});";
        }

        private IReadOnlyList<double> Ticks => TickPlacement == TickPlacement.None
            ? Array.Empty<double>()
            : SliderLogic.Ticks(Min, Max, TickFrequency);

        private string RootStyle =>
            (LabelPosition == LabelPosition.Left ? "flex-direction: row; align-items: center; " : "flex-direction: column; ") + Style;

        private string RailStyle => IsVertical ? $"height: {Height};" : $"width: {Width};";

        private async Task OnValueInputAsync(ChangeEventArgs e)
        {
            if (Parse(e.Value) is not double raw)
            {
                return;
            }

            double value = Normalize(raw);

            if (value != raw)
            {
                _valueAltFormat = !_valueAltFormat;
            }

            if (value == CurrentValue)
            {
                return;
            }

            if (IsWhole)
            {
                WholeValue = (int)value;
                await WholeValueChanged.InvokeAsync(WholeValue);
            }
            else
            {
                DecimalValue = value;
                await DecimalValueChanged.InvokeAsync(DecimalValue);
            }

            if (EditContext != null && _fieldIdentifier.HasValue)
            {
                EditContext.NotifyFieldChanged(_fieldIdentifier.Value);
            }
        }

        private async Task OnRangeInputAsync(ChangeEventArgs e, bool movingStart)
        {
            if (Parse(e.Value) is not double raw)
            {
                return;
            }

            double proposed = Normalize(raw);
            (double start, double end) = SliderLogic.MoveThumb(movingStart, proposed, CurrentStart, CurrentEnd);
            double moved = movingStart ? start : end;

            if (moved != raw)
            {
                if (movingStart)
                {
                    _startAltFormat = !_startAltFormat;
                }
                else
                {
                    _endAltFormat = !_endAltFormat;
                }
            }

            if (movingStart && start != CurrentStart)
            {
                if (IsWhole)
                {
                    WholeSelectionStart = (int)start;
                    await WholeSelectionStartChanged.InvokeAsync(WholeSelectionStart);
                }
                else
                {
                    DecimalSelectionStart = start;
                    await DecimalSelectionStartChanged.InvokeAsync(DecimalSelectionStart);
                }
            }
            else if (!movingStart && end != CurrentEnd)
            {
                if (IsWhole)
                {
                    WholeSelectionEnd = (int)end;
                    await WholeSelectionEndChanged.InvokeAsync(WholeSelectionEnd);
                }
                else
                {
                    DecimalSelectionEnd = end;
                    await DecimalSelectionEndChanged.InvokeAsync(DecimalSelectionEnd);
                }
            }
        }

        private void OnValidationStateChanged(object sender, ValidationStateChangedEventArgs e) => InvokeAsync(StateHasChanged);

        private void Unsubscribe()
        {
            if (_subscribedContext != null)
            {
                _subscribedContext.OnValidationStateChanged -= OnValidationStateChanged;
                _subscribedContext = null;
            }
        }

        public void Dispose() => Unsubscribe();
    }
}
