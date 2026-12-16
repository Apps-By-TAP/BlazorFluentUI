// Adapted from ASP.NET Core QuickGrid and Microsoft Fluent UI Blazor (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>Cascaded by the grid so its columns can register themselves.</summary>
    internal sealed class DataGridContext<TItem>
    {
        public DataGridContext(DataGrid<TItem> grid)
        {
            Grid = grid;
        }

        public DataGrid<TItem> Grid { get; }

        /// <summary>Raised once, after the grid has collected its columns for the first time.</summary>
        public EventCallbackSubscribable<object?> ColumnsFirstCollected { get; } = new();
    }

    /// <summary>
    /// Renders its content after its siblings, so the grid's columns (declared before it) have registered by the time
    /// the header and rows are drawn. Rendered from C#, so it can stay internal.
    /// </summary>
    internal sealed class DataGridDefer : ComponentBase
    {
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, ChildContent);
    }

    /// <summary>
    /// Raises <see cref="DataGridContext{TItem}.ColumnsFirstCollected"/> the first time it receives parameters, which
    /// happens just after the columns were collected on the grid's first render. Never renders anything.
    /// </summary>
    internal sealed class DataGridColumnsCollectedNotifier<TItem> : IComponent
    {
        private bool _isFirstRender = true;

        [Parameter]
        public DataGridContext<TItem>? Context { get; set; }

        public void Attach(RenderHandle renderHandle)
        {
        }

        public Task SetParametersAsync(ParameterView parameters)
        {
            if (!_isFirstRender)
            {
                return Task.CompletedTask;
            }

            _isFirstRender = false;
            parameters.SetParameterProperties(this);
            return Context?.ColumnsFirstCollected.InvokeCallbacksAsync(null) ?? Task.CompletedTask;
        }
    }
}
