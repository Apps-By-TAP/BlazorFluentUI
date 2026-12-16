using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Tooltip
{
    /// <summary>
    /// Shows a short description next to its child content when the pointer rests on it or it has keyboard focus.
    /// </summary>
    public partial class Tooltip : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        /// <summary>The element the tooltip describes.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Tooltip text. Ignored when <see cref="ContentTemplate"/> is set.</summary>
        [Parameter]
        public string Content { get; set; }

        /// <summary>Rich tooltip content. Takes precedence over <see cref="Content"/>.</summary>
        [Parameter]
        public RenderFragment ContentTemplate { get; set; }

        [Parameter]
        public TooltipPlacement Placement { get; set; } = TooltipPlacement.Top;

        /// <summary>Milliseconds the pointer or focus must stay before the tooltip opens.</summary>
        [Parameter]
        public int ShowDelay { get; set; } = 300;

        /// <summary>Milliseconds before the tooltip closes after the pointer or focus leaves. Gives the pointer time to reach the bubble.</summary>
        [Parameter]
        public int HideDelay { get; set; } = 150;

        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public string MaxWidth { get; set; } = "364px";

        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/Tooltip.js";
        private Task<IJSObjectReference> _module;
        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        private readonly string _bubbleId = $"tooltip-{Guid.NewGuid():N}";
        private ElementReference _host;
        private ElementReference _bubble;
        private CancellationTokenSource _timer;
        private bool _visible;
        private bool _placed;
        private bool _lastIsOpen;
        private int _layer;
        private bool _disposed;

        private bool HasContent => ContentTemplate is not null || !string.IsNullOrEmpty(Content);

        protected override async Task OnParametersSetAsync()
        {
            if (IsOpen != _lastIsOpen)
            {
                _lastIsOpen = IsOpen;
                CancelTimer();
                await SetVisibleAsync(IsOpen, notify: false);
            }

            if (_visible && (Disabled || !HasContent))
            {
                CancelTimer();
                await SetVisibleAsync(false, notify: true);
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_visible && !_placed)
            {
                _placed = true;
                await InvokeJsAsync("show", _host, _bubble, Placement.ToString().ToLowerInvariant());
            }
        }

        private Task OnPointerEnterAsync() => ScheduleAsync(true, ShowDelay);

        private Task OnPointerLeaveAsync() => ScheduleAsync(false, HideDelay);

        private async Task OnKeyDownAsync(KeyboardEventArgs args)
        {
            if (args.Key == "Escape" && _visible)
            {
                CancelTimer();
                await SetVisibleAsync(false, notify: true);
            }
        }

        private async Task ScheduleAsync(bool show, int delay)
        {
            CancelTimer();

            if (show == _visible)
            {
                return;
            }

            var timer = _timer = new CancellationTokenSource();

            if (delay > 0)
            {
                try
                {
                    await Task.Delay(delay, timer.Token);
                }
                catch (TaskCanceledException)
                {
                    return;
                }
            }

            if (!timer.IsCancellationRequested && !_disposed)
            {
                await SetVisibleAsync(show, notify: true);
            }
        }

        private async Task SetVisibleAsync(bool show, bool notify)
        {
            if (show && (Disabled || !HasContent))
            {
                show = false;
            }

            if (show == _visible)
            {
                return;
            }

            if (show)
            {
                _layer = LayerCounter.GetLayer();
                _placed = false;
            }
            else if (_placed)
            {
                _placed = false;
                await InvokeJsAsync("hide", _bubble);
            }

            _visible = show;
            StateHasChanged();

            if (notify)
            {
                await IsOpenChanged.InvokeAsync(show);
            }
        }

        private void CancelTimer()
        {
            _timer?.Cancel();
            _timer?.Dispose();
            _timer = null;
        }

        private async Task InvokeJsAsync(string identifier, params object[] args)
        {
            try
            {
                var module = await Module;
                await module.InvokeVoidAsync(identifier, args);
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException or InvalidOperationException)
            {
                // Prerendering, or the page or circuit is already gone.
            }
        }

        public async ValueTask DisposeAsync()
        {
            _disposed = true;
            CancelTimer();

            if (_module == null)
            {
                return;
            }

            try
            {
                var module = await _module;

                if (_placed)
                {
                    await module.InvokeVoidAsync("hide", _bubble);
                }

                await module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
            {
                // The page or circuit is already gone.
            }
        }
    }
}
