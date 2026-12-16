using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.SearchBox
{
    /// <summary>
    /// A search text box with a search icon and a clear button. Enter searches; Escape clears.
    /// </summary>
    public partial class SearchBox : BaseComponentViewModel, IDisposable
    {
        /// <summary>The text. It changes on every keystroke.</summary>
        [Parameter]
        public string Value { get; set; } = string.Empty;

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        /// <summary>Invoked with the text when the user presses Enter, and after typing pauses when SearchDelay is set.</summary>
        [Parameter]
        public EventCallback<string> OnSearch { get; set; }

        /// <summary>Invoked when the clear button or Escape empties the box.</summary>
        [Parameter]
        public EventCallback OnClear { get; set; }

        /// <summary>Milliseconds without typing before OnSearch runs on its own. 0 searches only on Enter.</summary>
        [Parameter]
        public int SearchDelay { get; set; }

        [Parameter]
        public string PlaceHolder { get; set; } = "Search";

        /// <summary>CSS width. Empty fills the container.</summary>
        [Parameter]
        public string Width { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>Draws only a bottom border.</summary>
        [Parameter]
        public bool Underlined { get; set; }

        [Parameter]
        public bool ShowIcon { get; set; } = true;

        [Parameter]
        public string AriaLabel { get; set; } = "Search";

        [Parameter]
        public string ClearButtonAriaLabel { get; set; } = "Clear text";

        private ElementReference _input;
        private string _value = string.Empty;
        private string _lastValue;
        private CancellationTokenSource _delay;

        protected override void OnParametersSet()
        {
            if (Value != _lastValue)
            {
                _lastValue = Value;
                _value = Value ?? string.Empty;
            }
        }

        /// <summary>Moves keyboard focus to the box.</summary>
        public ValueTask FocusAsync() => _input.FocusAsync();

        private async Task OnInputAsync(ChangeEventArgs args)
        {
            _value = args.Value?.ToString() ?? string.Empty;
            await ValueChanged.InvokeAsync(_value);

            if (SearchDelay > 0)
            {
                await SearchAfterDelayAsync(_value);
            }
        }

        private async Task SearchAfterDelayAsync(string text)
        {
            CancelDelay();
            var delay = _delay = new CancellationTokenSource();

            try
            {
                await Task.Delay(SearchDelay, delay.Token);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            await OnSearch.InvokeAsync(text);
        }

        private async Task OnKeyDownAsync(KeyboardEventArgs args)
        {
            if (args.Key == "Enter")
            {
                CancelDelay();
                await OnSearch.InvokeAsync(_value);
            }
            else if (args.Key == "Escape" && !string.IsNullOrEmpty(_value))
            {
                await ClearAsync();
            }
        }

        private async Task ClearFromButtonAsync()
        {
            await ClearAsync();
            await _input.FocusAsync();
        }

        private async Task ClearAsync()
        {
            CancelDelay();
            _value = string.Empty;
            await ValueChanged.InvokeAsync(_value);
            await OnClear.InvokeAsync();
        }

        private void CancelDelay()
        {
            _delay?.Cancel();
            _delay?.Dispose();
            _delay = null;
        }

        public void Dispose() => CancelDelay();
    }
}
