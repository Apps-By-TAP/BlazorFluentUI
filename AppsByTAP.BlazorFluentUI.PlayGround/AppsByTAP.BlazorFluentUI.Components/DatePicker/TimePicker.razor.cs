using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    /// <summary>
    /// A time input: a text box that reads typed times such as 2pm or 14:30, and a drop-down list of times every MinuteIncrement
    /// minutes. Binds SelectedTime as a TimeSpan? time of day.
    /// </summary>
    public partial class TimePicker : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        [CascadingParameter]
        private EditContext EditContext { get; set; }

        [Parameter]
        public TimeSpan? SelectedTime { get; set; }
        [Parameter]
        public EventCallback<TimeSpan?> SelectedTimeChanged { get; set; }
        [Parameter]
        public Expression<Func<TimeSpan?>> SelectedTimeExpression { get; set; }

        /// <summary>Earliest time that can be chosen (inclusive).</summary>
        [Parameter]
        public TimeSpan? MinTime { get; set; }

        /// <summary>Latest time that can be chosen (inclusive).</summary>
        [Parameter]
        public TimeSpan? MaxTime { get; set; }

        /// <summary>Minutes between the times in the drop-down list. Typed times can be any minute.</summary>
        [Parameter]
        public int MinuteIncrement { get; set; } = 15;

        [Parameter]
        public TimePickerFormat SelectedTimeFormat { get; set; } = TimePickerFormat.Short;

        /// <summary>Culture for reading and writing times; null uses the current culture.</summary>
        [Parameter]
        public CultureInfo Culture { get; set; }

        [Parameter]
        public bool IsDropDownOpen { get; set; }
        [Parameter]
        public EventCallback<bool> IsDropDownOpenChanged { get; set; }

        [Parameter]
        public string Label { get; set; }
        [Parameter]
        public string PlaceHolder { get; set; } = "Select a time";
        [Parameter]
        public string Width { get; set; } = "160px";
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>Accessible name of the clock button.</summary>
        [Parameter]
        public string ClockButtonAriaLabel { get; set; } = "Choose time";

        [Parameter]
        public EventCallback DropDownOpened { get; set; }
        [Parameter]
        public EventCallback DropDownClosed { get; set; }
        [Parameter]
        public EventCallback<TimePickerTimeValidationErrorEventArgs> TimeValidationError { get; set; }

        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/TimePicker.js";
        private Task<IJSObjectReference> _module;
        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        private readonly string _labelId = $"time-picker-label-{Guid.NewGuid():N}";
        private readonly string _listId = $"time-picker-list-{Guid.NewGuid():N}";
        private ElementReference _root;
        private ElementReference _anchor;
        private ElementReference _input;
        private ElementReference _popup;

        private string _text = string.Empty;
        private string _formattedText = string.Empty;

        private bool _isShowing;
        private bool _wasShowing;
        private bool _scrollRequested;
        private int _backdropLayer;
        private int _popupLayer;

        private IReadOnlyList<TimeSpan> _options = Array.Empty<TimeSpan>();
        private IReadOnlyList<string> _optionTexts = Array.Empty<string>();
        private int _highlight = -1;

        private EditContext _subscribedContext;
        private FieldIdentifier? _fieldIdentifier;

        private CultureInfo FormattingCulture => Culture ?? CultureInfo.CurrentCulture;

        private string FieldCssClass =>
            EditContext != null && _fieldIdentifier.HasValue ? EditContext.FieldCssClass(_fieldIdentifier.Value) : string.Empty;

        private bool IsInvalid =>
            EditContext != null && _fieldIdentifier.HasValue && !EditContext.IsValid(_fieldIdentifier.Value);

        private string OptionId(int index) => $"{_listId}-{index}";

        protected override void OnParametersSet()
        {
            _fieldIdentifier = SelectedTimeExpression == null ? null : FieldIdentifier.Create(SelectedTimeExpression);

            if (!ReferenceEquals(_subscribedContext, EditContext))
            {
                Unsubscribe();
                _subscribedContext = EditContext;

                if (_subscribedContext != null)
                {
                    _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
                }
            }

            // Only rewrite the box when the value (or how it is written) changes, so a re-render does not wipe what is being typed.
            string formatted = Format(SelectedTime);

            if (formatted != _formattedText)
            {
                _formattedText = formatted;
                _text = formatted;
            }

            _options = TimePickerLogic.Options(MinTime, MaxTime, MinuteIncrement);
            _optionTexts = _options.Select(option => Format(option)).ToList();

            UpdatePopupState();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var module = await Module;
                await module.InvokeVoidAsync("attach", _input);
            }

            if (_isShowing != _wasShowing)
            {
                _wasShowing = _isShowing;

                if (_isShowing)
                {
                    var module = await Module;
                    await module.InvokeVoidAsync("open", _popup, _anchor);
                    _scrollRequested = true;
                    await DropDownOpened.InvokeAsync();
                }
                else
                {
                    await DropDownClosed.InvokeAsync();
                }
            }

            if (_scrollRequested && _isShowing)
            {
                _scrollRequested = false;
                var module = await Module;
                await module.InvokeVoidAsync("scrollToOption", _popup, _highlight >= 0 ? OptionId(_highlight) : null);
            }
        }

        private string Format(TimeSpan? value) => TimePickerLogic.Format(value, SelectedTimeFormat, FormattingCulture);

        private void UpdatePopupState()
        {
            bool show = IsDropDownOpen && !Disabled;

            if (show && !_isShowing)
            {
                _highlight = TimePickerLogic.NearestIndex(_options, SelectedTime.HasValue ? TimePickerLogic.Normalize(SelectedTime.Value) : null);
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

        private async Task ToggleAsync()
        {
            await SetDropDownOpenAsync(!_isShowing);
            await _input.FocusAsync();
        }

        private async Task CloseFromOutsideAsync()
        {
            await CommitTextAsync(_text);
            await SetDropDownOpenAsync(false);
        }

        private void OnInput(ChangeEventArgs e)
        {
            _text = e.Value?.ToString() ?? string.Empty;

            // Type-ahead: point at the first listed time that starts with the text.
            if (_isShowing)
            {
                int match = TimePickerLogic.MatchIndex(_optionTexts, _text);

                if (match >= 0)
                {
                    _highlight = match;
                    _scrollRequested = true;
                }
            }
        }

        private async Task OnKeyDownAsync(KeyboardEventArgs e)
        {
            switch (e.Key)
            {
                case "F4":
                    await SetDropDownOpenAsync(!_isShowing);
                    break;
                case "ArrowDown" when e.AltKey:
                    await SetDropDownOpenAsync(true);
                    break;
                case "ArrowUp" when e.AltKey:
                    await SetDropDownOpenAsync(false);
                    break;
                case "ArrowDown":
                case "ArrowUp":
                    if (!_isShowing)
                    {
                        await SetDropDownOpenAsync(true);
                    }
                    else if (_options.Count > 0)
                    {
                        int delta = e.Key == "ArrowDown" ? 1 : -1;
                        _highlight = _highlight < 0 ? 0 : Math.Clamp(_highlight + delta, 0, _options.Count - 1);
                        _scrollRequested = true;
                    }
                    break;
                case "Enter":
                    if (_isShowing && _highlight >= 0 && _highlight < _options.Count)
                    {
                        await ChooseAsync(_highlight);
                    }
                    else
                    {
                        await CommitTextAsync(_text);
                    }
                    break;
                case "Escape":
                    if (_isShowing)
                    {
                        // Escape gives back the last committed time.
                        _text = _formattedText;
                        await SetDropDownOpenAsync(false);
                    }
                    break;
                case "Tab":
                    if (_isShowing)
                    {
                        await CommitTextAsync(_text);
                        await SetDropDownOpenAsync(false);
                    }
                    break;
            }
        }

        // While the list is open, leaving the box is not the end of the edit: pressing an option blurs the box before the
        // click lands. The list closes from the backdrop, Tab, or Escape, and those paths commit the text.
        private async Task OnBlurAsync(FocusEventArgs e)
        {
            if (!_isShowing)
            {
                await CommitTextAsync(_text);
            }
        }

        private async Task ChooseAsync(int index)
        {
            var commit = SetSelectedTimeAsync(_options[index]);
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
                await SetSelectedTimeAsync(null);
                return;
            }

            if (!TimePickerLogic.TryParse(text, FormattingCulture, out TimeSpan time))
            {
                await RejectAsync(text, TimePickerTimeValidationErrorReason.InvalidFormat);
            }
            else if (!TimePickerLogic.IsInRange(time, MinTime, MaxTime))
            {
                await RejectAsync(text, TimePickerTimeValidationErrorReason.OutOfRange);
            }
            else
            {
                await SetSelectedTimeAsync(time);
            }
        }

        // The box goes back to the last good value.
        private Task RejectAsync(string text, TimePickerTimeValidationErrorReason reason)
        {
            _text = _formattedText;
            return TimeValidationError.InvokeAsync(new TimePickerTimeValidationErrorEventArgs(text, reason));
        }

        private async Task SetSelectedTimeAsync(TimeSpan? value)
        {
            _formattedText = Format(value);
            _text = _formattedText;

            TimeSpan? current = SelectedTime.HasValue ? TimePickerLogic.Normalize(SelectedTime.Value) : null;

            if (current == value)
            {
                return;
            }

            SelectedTime = value;
            await SelectedTimeChanged.InvokeAsync(value);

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
            }
        }
    }
}
