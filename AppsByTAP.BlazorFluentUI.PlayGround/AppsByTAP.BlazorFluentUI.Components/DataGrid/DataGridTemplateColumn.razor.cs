// Adapted from Microsoft Fluent UI Blazor's TemplateColumn (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using System;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A column whose cells are any Razor content, as WPF's <c>DataGridTemplateColumn</c>. It sorts with
    /// <see cref="SortBy"/> or <c>SortMemberPath</c>; without either it cannot sort.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public partial class DataGridTemplateColumn<TItem> : DataGridColumnBase<TItem>
    {
        /// <summary>The content of each cell, given the row's item, as WPF's <c>CellTemplate</c>.</summary>
        [Parameter, EditorRequired]
        public RenderFragment<TItem> CellTemplate { get; set; } = default!;

        /// <summary>Gives the text of a cell for <c>ShowCellToolTip</c> and accessible names.</summary>
        [Parameter]
        public Func<TItem, string?>? CellText { get; set; }

        /// <summary>How the column sorts. Without it, <c>SortMemberPath</c> is used.</summary>
        [Parameter]
        public override DataGridSort<TItem>? SortBy { get; set; }

        /// <inheritdoc />
        protected internal override void CellContent(RenderTreeBuilder builder, TItem item)
        {
            if (CellTemplate is not null)
            {
                builder.AddContent(0, CellTemplate(item));
            }
        }

        /// <inheritdoc />
        protected internal override string? GetCellText(TItem item) => CellText?.Invoke(item);
    }
}
