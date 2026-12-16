using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Common
{
    /// <summary>
    /// Wraps wwwroot/js/Overlay.js: focus trapping, focus restoration and page scroll locking for Dialog and Panel.
    /// </summary>
    internal sealed class OverlayInterop : IAsyncDisposable
    {
        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/Overlay.js";

        private readonly IJSRuntime _jsRuntime;
        private readonly string _key = Guid.NewGuid().ToString("N");
        private Task<IJSObjectReference> _module;

        public OverlayInterop(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public bool IsActive { get; private set; }

        private Task<IJSObjectReference> Module => _module ??= _jsRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        public async Task ActivateAsync(ElementReference surface, bool lockScroll, bool trapFocus)
        {
            if (IsActive)
            {
                return;
            }

            IsActive = true;
            await InvokeAsync("activate", _key, surface, new { lockScroll, trapFocus });
        }

        public async Task DeactivateAsync()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            await InvokeAsync("deactivate", _key);
        }

        private async Task InvokeAsync(string identifier, params object[] args)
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
            await DeactivateAsync();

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
