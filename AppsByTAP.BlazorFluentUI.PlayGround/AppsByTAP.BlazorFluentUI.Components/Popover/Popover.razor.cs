using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.Tooltip;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Popover
{
    /// <summary>
    /// A surface with a header and body that opens next to its trigger when the trigger is clicked.
    /// Unlike a Tooltip it can hold interactive content.
    /// </summary>
    public partial class Popover : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        /// <summary>The trigger. Clicking it opens and closes the popover.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public RenderFragment Header { get; set; }

        [Parameter]
        public RenderFragment Body { get; set; }

        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>The side of the trigger the popover prefers. It moves to the opposite side when there is no room.</summary>
        [Parameter]
        public TooltipPlacement Placement { get; set; } = TooltipPlacement.Bottom;

        [Parameter]
        public bool ShowBeak { get; set; } = true;

        /// <summary>CSS width of the surface. By default it fits its content, up to 360px.</summary>
        [Parameter]
        public string Width { get; set; }

        /// <summary>When true, clicking the trigger does nothing and an open popover closes.</summary>
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>When true (the default), a pointer press outside the popover closes it.</summary>
        [Parameter]
        public bool CanLightDismiss { get; set; } = true;

        /// <summary>Moves focus into the popover when it opens and keeps Tab inside it until it closes.</summary>
        [Parameter]
        public bool TrapFocus { get; set; }

        /// <summary>Accessible name of the surface when there is no Header.</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        [Parameter]
        public EventCallback OnOpen { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }

        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/Popover.js";
        private Task<IJSObjectReference> _module;
        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        private readonly string _surfaceId = $"popover-{Guid.NewGuid():N}";
        private readonly string _headerId = $"popover-header-{Guid.NewGuid():N}";
        private ElementReference _host;
        private ElementReference _trigger;
        private ElementReference _surface;
        private DotNetObjectReference<Popover> _self;
        private OverlayInterop _overlay;
        private bool _visible;
        private bool _placed;
        private bool _lastIsOpen;
        private int _layer;
        private bool _disposed;

        protected override async Task OnParametersSetAsync()
        {
            if (IsOpen != _lastIsOpen)
            {
                _lastIsOpen = IsOpen;
                await SetVisibleAsync(IsOpen, notify: false);
            }

            if (_visible && Disabled)
            {
                await SetVisibleAsync(false, notify: true);
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeJsAsync("init", _trigger, _surfaceId);
            }

            if (_visible && !_placed)
            {
                _placed = true;
                _self ??= DotNetObjectReference.Create(this);
                await InvokeJsAsync("show", _host, _trigger, _surface, Placement.ToString().ToLowerInvariant(), ShowBeak, CanLightDismiss, _self);

                if (TrapFocus)
                {
                    _overlay ??= new OverlayInterop(JSRuntime);
                    await _overlay.ActivateAsync(_surface, lockScroll: false, trapFocus: true);
                }
            }
        }

        private Task ToggleAsync() => Disabled ? Task.CompletedTask : SetVisibleAsync(!_visible, notify: true);

        /// <summary>Called by Popover.js when Escape is pressed and this is the newest open popover.</summary>
        [JSInvokable]
        public async Task OnEscape()
        {
            if (_visible)
            {
                await SetVisibleAsync(false, notify: true);
                await InvokeJsAsync("focusTrigger", _trigger);
            }
        }

        /// <summary>Called by Popover.js when the pointer is pressed outside the popover.</summary>
        [JSInvokable]
        public Task OnLightDismiss() => _visible ? SetVisibleAsync(false, notify: true) : Task.CompletedTask;

        private async Task SetVisibleAsync(bool show, bool notify)
        {
            if (show && Disabled)
            {
                show = false;
            }

            if (show == _visible || _disposed)
            {
                return;
            }

            if (show)
            {
                _layer = LayerCounter.GetLayer();
                _placed = false;
            }
            else
            {
                await CloseSurfaceAsync();
            }

            _visible = show;
            StateHasChanged();

            if (notify)
            {
                await IsOpenChanged.InvokeAsync(show);
            }

            await (show ? OnOpen : OnClose).InvokeAsync();
        }

        private async Task CloseSurfaceAsync()
        {
            if (!_placed)
            {
                return;
            }

            _placed = false;
            await InvokeJsAsync("hide", _surface, _trigger);

            if (_overlay is not null)
            {
                await _overlay.DeactivateAsync();
            }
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
            if (_disposed)
            {
                return;
            }

            await CloseSurfaceAsync();
            _disposed = true;

            if (_overlay is not null)
            {
                await _overlay.DisposeAsync();
            }

            if (_module is not null)
            {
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

            _self?.Dispose();
        }
    }
}
