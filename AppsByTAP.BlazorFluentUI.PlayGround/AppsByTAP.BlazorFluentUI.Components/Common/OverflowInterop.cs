using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Common
{
    /// <summary>
    /// Wraps wwwroot/js/Overflow.js, which tells CommandBar and Breadcrumb how many items fit
    /// by calling their [JSInvokable] OnOverflowChanged(int).
    /// </summary>
    internal sealed class OverflowInterop<TComponent> : IAsyncDisposable where TComponent : class
    {
        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/Overflow.js";

        private readonly IJSRuntime _jsRuntime;
        private readonly DotNetObjectReference<TComponent> _reference;
        private Task<IJSObjectReference> _module;
        private ElementReference _root;
        private bool _observing;

        public OverflowInterop(IJSRuntime jsRuntime, TComponent component)
        {
            _jsRuntime = jsRuntime;
            _reference = DotNetObjectReference.Create(component);
        }

        private Task<IJSObjectReference> Module => _module ??= _jsRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        public async Task ObserveAsync(ElementReference root, object options)
        {
            _root = root;
            _observing = true;
            await InvokeAsync("observe", root, _reference, options);
        }

        public Task RefreshAsync(object options) => _observing ? InvokeAsync("refresh", _root, options) : Task.CompletedTask;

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
            if (_module != null)
            {
                try
                {
                    var module = await _module;

                    if (_observing)
                    {
                        await module.InvokeVoidAsync("dispose", _root);
                    }

                    await module.DisposeAsync();
                }
                catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
                {
                    // The page or circuit is already gone.
                }
            }

            _reference.Dispose();
        }
    }
}
