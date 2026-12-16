#nullable enable

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// Wraps wwwroot/js/DataGrid.js: keyboard navigation, column resizing and drag reordering, frozen-column offsets,
    /// auto-fit measuring and auto page size. Every call tolerates prerendering and a lost circuit.
    /// </summary>
    internal sealed class DataGridInterop<TComponent> : IAsyncDisposable where TComponent : class
    {
        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/DataGrid.js";

        private readonly IJSRuntime _jsRuntime;
        private readonly DotNetObjectReference<TComponent> _reference;
        private Task<IJSObjectReference>? _module;
        private ElementReference _root;
        private bool _initialized;

        public DataGridInterop(IJSRuntime jsRuntime, TComponent component)
        {
            _jsRuntime = jsRuntime;
            _reference = DotNetObjectReference.Create(component);
        }

        public bool IsInitialized => _initialized;

        private Task<IJSObjectReference> Module => _module ??= _jsRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        public async Task InitializeAsync(ElementReference root, object options)
        {
            _root = root;
            _initialized = await InvokeAsync("init", root, _reference, options);
        }

        public Task UpdateAsync(object options) => _initialized ? InvokeAsync("update", _root, options) : Task.CompletedTask;

        public Task<double> GetColumnWidthAsync(string columnId) => GetAsync<double>("getColumnWidth", _root, columnId);

        public Task<double[]?> MeasureAutoFitAsync() => GetAsync<double[]?>("measureAutoFit", _root);

        public Task OpenPopupAsync(string targetId) => InvokeAsync("openPopup", _root, targetId);

        public Task ScrollToRowAsync(int index, double rowHeight, bool virtualized) => InvokeAsync("scrollToRow", _root, index, rowHeight, virtualized);

        private async Task<bool> InvokeAsync(string identifier, params object[] args)
        {
            try
            {
                var module = await Module;
                await module.InvokeVoidAsync(identifier, args);
                return true;
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException or InvalidOperationException)
            {
                // Prerendering, or the page or circuit is already gone.
                return false;
            }
        }

        private async Task<T> GetAsync<T>(string identifier, params object[] args)
        {
            try
            {
                var module = await Module;
                return await module.InvokeAsync<T>(identifier, args);
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException or InvalidOperationException)
            {
                return default!;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_module != null)
            {
                try
                {
                    var module = await _module;

                    if (_initialized)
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
