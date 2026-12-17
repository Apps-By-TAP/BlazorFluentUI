using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>
    /// A DatePicker and a TimePicker side by side, bound together to one SelectedDateTime. Choosing a date keeps the time already
    /// shown, or uses DefaultTime.
    /// </summary>
    public partial class DateTimePicker : BaseComponentViewModel, IDisposable
    {
        [CascadingParameter]
        private EditContext EditContext { get; set; }

        [Parameter]
        public DateTime? SelectedDateTime { get; set; }
        [Parameter]
        public EventCallback<DateTime?> SelectedDateTimeChanged { get; set; }
        [Parameter]
        public Expression<Func<DateTime?>> SelectedDateTimeExpression { get; set; }

        /// <summary>Time used when a date is chosen and no time has been.</summary>
        [Parameter]
        public TimeSpan DefaultTime { get; set; } = TimeSpan.Zero;

        [Parameter]
        public DateTime? DisplayDateStart { get; set; }
        [Parameter]
        public DateTime? DisplayDateEnd { get; set; }
        [Parameter]
        public IEnumerable<CalendarDateRange> BlackoutDates { get; set; }
        [Parameter]
        public DayOfWeek? FirstDayOfWeek { get; set; }

        /// <summary>Earliest time on any day (inclusive).</summary>
        [Parameter]
        public TimeSpan? MinTime { get; set; }

        /// <summary>Latest time on any day (inclusive).</summary>
        [Parameter]
        public TimeSpan? MaxTime { get; set; }

        [Parameter]
        public int MinuteIncrement { get; set; } = 15;

        [Parameter]
        public CultureInfo Culture { get; set; }

        [Parameter]
        public DatePickerFormat SelectedDateFormat { get; set; } = DatePickerFormat.Short;

        [Parameter]
        public TimePickerFormat SelectedTimeFormat { get; set; } = TimePickerFormat.Short;

        [Parameter]
        public string Label { get; set; }
        [Parameter]
        public string DatePlaceHolder { get; set; } = "Select a date";
        [Parameter]
        public string TimePlaceHolder { get; set; } = "Select a time";
        [Parameter]
        public string Width { get; set; } = "360px";
        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public EventCallback<DatePickerDateValidationErrorEventArgs> DateValidationError { get; set; }
        [Parameter]
        public EventCallback<TimePickerTimeValidationErrorEventArgs> TimeValidationError { get; set; }

        private readonly string _labelId = $"date-time-picker-label-{Guid.NewGuid():N}";

        private DateTime? _date;
        private TimeSpan? _time;
        private DateTimeKind _kind = DateTimeKind.Unspecified;
        private DateTime? _lastSelected;
        private bool _initialized;

        private EditContext _subscribedContext;
        private FieldIdentifier? _fieldIdentifier;

        private string FieldCssClass =>
            EditContext != null && _fieldIdentifier.HasValue ? EditContext.FieldCssClass(_fieldIdentifier.Value) : string.Empty;

        protected override void OnParametersSet()
        {
            _fieldIdentifier = SelectedDateTimeExpression == null ? null : FieldIdentifier.Create(SelectedDateTimeExpression);

            if (!ReferenceEquals(_subscribedContext, EditContext))
            {
                Unsubscribe();
                _subscribedContext = EditContext;

                if (_subscribedContext != null)
                {
                    _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
                }
            }

            // Take a passed value only when it changes, so a time waiting for its date is not wiped by a re-render.
            if (!_initialized || !Same(SelectedDateTime, _lastSelected))
            {
                _initialized = true;
                _lastSelected = SelectedDateTime;

                if (SelectedDateTime.HasValue)
                {
                    _date = SelectedDateTime.Value.Date;
                    _time = TimePickerLogic.Normalize(SelectedDateTime.Value.TimeOfDay);
                    _kind = SelectedDateTime.Value.Kind;
                }
                else
                {
                    _date = null;
                }
            }
        }

        private static bool Same(DateTime? a, DateTime? b) => a == b && a?.Kind == b?.Kind;

        private async Task OnDateChangedAsync(DateTime? date)
        {
            _date = date;

            if (!date.HasValue)
            {
                await SetValueAsync(null);
                return;
            }

            _time ??= DefaultTime;
            await SetValueAsync(TimePickerLogic.Combine(date.Value, _time.Value, _kind));
        }

        private async Task OnTimeChangedAsync(TimeSpan? time)
        {
            // Clearing the time of a chosen date goes back to DefaultTime; without a date the time waits.
            _time = _date.HasValue ? time ?? DefaultTime : time;

            if (_date.HasValue)
            {
                await SetValueAsync(TimePickerLogic.Combine(_date.Value, _time.Value, _kind));
            }
        }

        private async Task SetValueAsync(DateTime? value)
        {
            if (Same(value, SelectedDateTime))
            {
                return;
            }

            SelectedDateTime = value;
            _lastSelected = value;
            await SelectedDateTimeChanged.InvokeAsync(value);

            if (EditContext != null && _fieldIdentifier.HasValue)
            {
                EditContext.NotifyFieldChanged(_fieldIdentifier.Value);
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
