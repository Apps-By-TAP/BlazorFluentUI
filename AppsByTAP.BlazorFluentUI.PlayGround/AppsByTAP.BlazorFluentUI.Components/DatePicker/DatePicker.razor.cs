using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    public partial class DatePicker : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        [CascadingParameter]
        private EditContext EditContext { get; set; }

        [Parameter]
        public DateTime? SelectedDate { get; set; }
        [Parameter]
        public EventCallback<DateTime?> SelectedDateChanged { get; set; }
        [Parameter]
        public Expression<Func<DateTime?>> SelectedDateExpression { get; set; }
        [Parameter]
        public DateTime? DisplayDate { get; set; }
        [Parameter]
        public EventCallback<DateTime?> DisplayDateChanged { get; set; }
        [Parameter]
        public DateTime? DisplayDateStart { get; set; }
        [Parameter]
        public DateTime? DisplayDateEnd { get; set; }
        [Parameter]
        public IEnumerable<CalendarDateRange> BlackoutDates { get; set; }
        [Parameter]
        public DayOfWeek? FirstDayOfWeek { get; set; }
        [Parameter]
        public bool IsTodayHighlighted { get; set; } = true;
        [Parameter]
        public CultureInfo Culture { get; set; }
        [Parameter]
        public bool IsDropDownOpen { get; set; }
        [Parameter]
        public EventCallback<bool> IsDropDownOpenChanged { get; set; }
        [Parameter]
        public DatePickerFormat SelectedDateFormat { get; set; } = DatePickerFormat.Long;
        [Parameter]
        public string Label { get; set; }
        [Parameter]
        public string PlaceHolder { get; set; } = "Select a date";
        [Parameter]
        public string Width { get; set; } = "300px";
        [Parameter]
        public bool Disabled { get; set; }
        [Parameter]
        public EventCallback CalendarOpened { get; set; }
        [Parameter]
        public EventCallback CalendarClosed { get; set; }
        [Parameter]
        public EventCallback<DatePickerDateValidationErrorEventArgs> DateValidationError { get; set; }

        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/DatePicker.js";
        private Task<IJSObjectReference> _module;
        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        private readonly string _labelId = $"date-picker-label-{Guid.NewGuid():N}";
        private ElementReference _root;
        private ElementReference _anchor;
        private ElementReference _input;
        private ElementReference _popup;

        private string _text = string.Empty;
        private string _formattedText = string.Empty;

        private bool _isShowing;
        private bool _wasShowing;
        private bool _focusInputRequested;
        private int _backdropLayer;
        private int _popupLayer;

        private DateTime? _calendarDisplayDate;
        private DateTime? _lastDisplayDate;

        private EditContext _subscribedContext;
        private FieldIdentifier? _fieldIdentifier;

        private CultureInfo FormattingCulture => CalendarDateLogic.GetGregorianCulture(Culture);

        private string FieldCssClass =>
            EditContext != null && _fieldIdentifier.HasValue ? EditContext.FieldCssClass(_fieldIdentifier.Value) : string.Empty;

        private bool IsInvalid =>
            EditContext != null && _fieldIdentifier.HasValue && !EditContext.IsValid(_fieldIdentifier.Value);

        protected override void OnParametersSet()
        {
            _fieldIdentifier = SelectedDateExpression == null ? null : FieldIdentifier.Create(SelectedDateExpression);

            if (!ReferenceEquals(_subscribedContext, EditContext))
            {
                Unsubscribe();
                _subscribedContext = EditContext;

                if (_subscribedContext != null)
                {
                    _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
                }
            }

            // Only rewrite the box when the value (or how it is written) changes, so that an unrelated
            // re-render does not wipe what the user is typing.
            var formatted = FormatDate(SelectedDate);

            if (formatted != _formattedText)
            {
                _formattedText = formatted;
                _text = formatted;
            }

            if (DisplayDate != _lastDisplayDate)
            {
                _lastDisplayDate = DisplayDate;

                if (DisplayDate.HasValue)
                {
                    _calendarDisplayDate = DisplayDate;
                }
            }

            UpdatePopupState();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var module = await Module;
                await module.InvokeVoidAsync("attach", _root);
            }

            if (_isShowing != _wasShowing)
            {
                _wasShowing = _isShowing;

                if (_isShowing)
                {
                    var module = await Module;
                    await module.InvokeVoidAsync("open", _popup, _anchor);
                    await CalendarOpened.InvokeAsync();
                }
                else
                {
                    await CalendarClosed.InvokeAsync();
                }
            }

            if (_focusInputRequested && !_isShowing)
            {
                _focusInputRequested = false;
                await _input.FocusAsync();
            }
        }

        private string FormatDate(DateTime? value) => CalendarDateLogic.Format(value, SelectedDateFormat, FormattingCulture);

        private void UpdatePopupState()
        {
            var show = IsDropDownOpen && !Disabled;

            if (show && !_isShowing)
            {
                _calendarDisplayDate = SelectedDate ?? DisplayDate ?? DateTime.Today;
                _backdropLayer = LayerCounter.GetLayer();
                _popupLayer = LayerCounter.GetLayer();
            }

            _isShowing = show;
        }

        private async Task SetDropDownOpenAsync(bool open)
        {
            if (IsDropDownOpen == open || (open && Disabled))
            {
                return;
            }

            IsDropDownOpen = open;
            UpdatePopupState();
            await IsDropDownOpenChanged.InvokeAsync(open);
        }

        private Task ToggleAsync() => SetDropDownOpenAsync(!_isShowing);

        private Task CloseFromOutsideAsync() => SetDropDownOpenAsync(false);

        private async Task OnKeyDownAsync(KeyboardEventArgs e)
        {
            if (e.Key == "Escape" && _isShowing)
            {
                _focusInputRequested = true;
                await SetDropDownOpenAsync(false);
            }
            else if (e.Key == "F4" || (e.AltKey && e.Key == "ArrowDown"))
            {
                await SetDropDownOpenAsync(true);
            }
        }

        private async Task OnCalendarDisplayDateChangedAsync(DateTime? date)
        {
            _calendarDisplayDate = date;
            await DisplayDateChanged.InvokeAsync(date);
        }

        private async Task OnDateActivatedAsync(DateTime date)
        {
            _focusInputRequested = true;

            // Start both before waiting, so a slow SelectedDateChanged handler does not keep the calendar open.
            var commit = SetSelectedDateAsync(date);
            var close = SetDropDownOpenAsync(false);

            await Task.WhenAll(commit, close);
        }

        private async Task CommitTextAsync(string text)
        {
            if (text == _formattedText)
            {
                _text = text;
                return;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                await SetSelectedDateAsync(null);
                return;
            }

            if (!CalendarDateLogic.TryParse(text, FormattingCulture, out var date))
            {
                await RejectAsync(text, DatePickerDateValidationErrorReason.InvalidFormat);
            }
            else if (!CalendarDateLogic.IsInRange(date, DisplayDateStart, DisplayDateEnd))
            {
                await RejectAsync(text, DatePickerDateValidationErrorReason.OutOfRange);
            }
            else if (CalendarDateLogic.IsBlackedOut(date, BlackoutDates))
            {
                await RejectAsync(text, DatePickerDateValidationErrorReason.BlackoutDate);
            }
            else
            {
                await SetSelectedDateAsync(date);
            }
        }

        // The box keeps showing the previous value, because _text is left alone.
        private Task RejectAsync(string text, DatePickerDateValidationErrorReason reason)
        {
            var args = new DatePickerDateValidationErrorEventArgs(text, reason);

            return DateValidationError.InvokeAsync(args);
        }

        private async Task SetSelectedDateAsync(DateTime? value)
        {
            _formattedText = FormatDate(value);
            _text = _formattedText;

            if (CalendarDateLogic.Normalize(SelectedDate) == value)
            {
                return;
            }

            SelectedDate = value;
            await SelectedDateChanged.InvokeAsync(value);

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

        public async ValueTask DisposeAsync()
        {
            Unsubscribe();

            if (_module == null)
            {
                return;
            }

            try
            {
                var module = await _module;
                await module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
            {
                // The page or circuit is already gone.
            }
        }
    }
}
