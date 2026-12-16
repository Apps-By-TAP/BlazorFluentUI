// Adapted from Microsoft Fluent UI Blazor's ColumnBase (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using System;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// The base of every <c>DataGrid</c> column. Columns are declared as child content of the grid and render nothing
    /// themselves; the grid collects them and draws the headers and cells. <see cref="BaseComponentViewModel.ClassName"/>
    /// and <see cref="BaseComponentViewModel.Style"/> are applied to every header and body cell of the column.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public abstract class DataGridColumnBase<TItem> : BaseComponentViewModel, IDisposable
    {
        private string? _lastSortMemberPath;
        private DataGridSort<TItem>? _sortMemberPathSort;

        [CascadingParameter]
        internal DataGridContext<TItem>? Context { get; set; }

        /// <summary>The header text. Also the accessible name of the column and its menu.</summary>
        [Parameter]
        public string? Header { get; set; }

        /// <summary>Custom header content. <see cref="Header"/> is still used as the accessible name.</summary>
        [Parameter]
        public RenderFragment<DataGridColumnBase<TItem>>? HeaderTemplate { get; set; }

        /// <summary>
        /// The column width in WPF <c>DataGridLength</c> form: <c>"*"</c>, <c>"2*"</c>, <c>"Auto"</c>, pixels such as
        /// <c>"120"</c>, or a CSS length. Defaults to the grid's <c>ColumnWidth</c>.
        /// </summary>
        [Parameter]
        public string? Width { get; set; }

        /// <summary>The narrowest the column can be, by layout or by resizing.</summary>
        [Parameter]
        public string MinWidth { get; set; } = "60px";

        /// <summary>Whether the user can sort by this column. <c>null</c> follows the grid's <c>CanUserSortColumns</c> when the column knows how to sort.</summary>
        [Parameter]
        public bool? CanUserSort { get; set; }

        /// <summary>Whether the user can resize this column. <c>null</c> follows the grid's <c>CanUserResizeColumns</c>.</summary>
        [Parameter]
        public bool? CanUserResize { get; set; }

        /// <summary>Whether the user can move this column. <c>null</c> follows the grid's <c>CanUserReorderColumns</c>. Frozen columns never move.</summary>
        [Parameter]
        public bool? CanUserReorder { get; set; }

        /// <summary>The initial sort direction. Columns with a direction form the default sort, in declaration order.</summary>
        [Parameter]
        public ListSortDirection? SortDirection { get; set; }

        /// <summary>
        /// A property path such as <c>"Address.City"</c> used to sort the column when it has no other sort, as in WPF.
        /// Lets template columns sort.
        /// </summary>
        [Parameter]
        public string? SortMemberPath { get; set; }

        /// <summary>Hides the column without removing it, as WPF's <c>Visibility</c>.</summary>
        [Parameter]
        public bool IsVisible { get; set; } = true;

        /// <summary>The column's initial zero-based position. Columns without one keep their declaration order.</summary>
        [Parameter]
        public int? DisplayIndex { get; set; }

        /// <summary>Alignment of the header and cell content.</summary>
        [Parameter]
        public HorizontalAlignment HorizontalContentAlignment { get; set; } = HorizontalAlignment.Left;

        /// <summary>Whether cell text wraps. <c>null</c> follows the grid's <c>TextWrapping</c>.</summary>
        [Parameter]
        public TextWrapping? TextWrapping { get; set; }

        /// <summary>Shows each cell's full text as a tooltip, useful for cut-off text.</summary>
        [Parameter]
        public bool ShowCellToolTip { get; set; }

        /// <summary>Content such as a filter box, shown in a popup from the header's options menu.</summary>
        [Parameter]
        public RenderFragment? ColumnOptions { get; set; }

        /// <summary>Shows a filter indicator in the header, for example while a <see cref="ColumnOptions"/> filter is active.</summary>
        [Parameter]
        public bool IsFiltered { get; set; }

        /// <summary>Content of a placeholder cell while a virtualized row is loading.</summary>
        [Parameter]
        public RenderFragment<PlaceholderContext>? PlaceholderTemplate { get; set; }

        /// <summary>
        /// Draws the hierarchy indent and expand button for <c>DataGrid.ChildItemsSource</c>. When no column sets it,
        /// the first visible column does.
        /// </summary>
        [Parameter]
        public bool IsHierarchyColumn { get; set; }

        /// <summary>How the column sorts. Columns supply it from their binding; <see cref="SortMemberPath"/> is the fallback.</summary>
        public virtual DataGridSort<TItem>? SortBy { get; set; }

        /// <summary>The sort the grid uses: <see cref="SortBy"/>, or else one built from <see cref="SortMemberPath"/>.</summary>
        internal DataGridSort<TItem>? EffectiveSortBy => SortBy ?? GetSortMemberPathSort();

        /// <summary>The column's current sort direction, or <c>null</c> when it is not sorted.</summary>
        public ListSortDirection? CurrentSortDirection => Context?.Grid.GetSortDirection(this);

        /// <summary>The column's current zero-based display position among visible columns, or -1 when hidden.</summary>
        public int CurrentDisplayIndex => Context?.Grid.GetDisplayIndex(this) ?? -1;

        internal string ColumnId { get; } = "c" + Guid.NewGuid().ToString("N").Substring(0, 8);

        internal int DeclarationIndex { get; set; }

        /// <summary>Renders the header content: <see cref="HeaderTemplate"/>, or else <see cref="Header"/>.</summary>
        protected internal virtual void HeaderContent(RenderTreeBuilder builder)
        {
            if (HeaderTemplate is not null)
            {
                builder.AddContent(0, HeaderTemplate(this));
            }
            else
            {
                builder.AddContent(1, DisplayHeader);
            }
        }

        /// <summary>The header shown: <see cref="Header"/>, or a default such as the bound property's display name.</summary>
        public string? DisplayHeader => Header ?? DefaultHeader;

        /// <summary>The header used when <see cref="Header"/> is not set.</summary>
        protected internal virtual string? DefaultHeader => null;

        /// <summary>Renders the cell content for <paramref name="item"/>.</summary>
        protected internal abstract void CellContent(RenderTreeBuilder builder, TItem item);

        /// <summary>The cell's text, used for tooltips and accessible names. Null when the column has no text.</summary>
        protected internal virtual string? GetCellText(TItem item) => null;

        /// <summary>True when cells handle their own clicks, so a click should not also select the row.</summary>
        protected internal virtual bool IsInteractive => false;

        /// <summary>True when the column can be sorted from its header.</summary>
        internal bool CanSort(bool gridDefault) => EffectiveSortBy is not null && (CanUserSort ?? gridDefault);

        internal bool CanResize(bool gridDefault) => CanUserResize ?? gridDefault;

        internal bool CanReorder(bool gridDefault) => CanUserReorder ?? gridDefault;

        /// <summary>Registers the column with the grid during the grid's render. Called from each column's markup.</summary>
        protected void RegisterWithGrid()
        {
            if (Context is null)
            {
                throw new InvalidOperationException($"{GetType().Name} must be placed inside a DataGrid.");
            }

            Context.Grid.AddColumn(this);
        }

        /// <inheritdoc />
        protected override void OnInitialized()
        {
            Context?.Grid.RegisterColumn(this);
        }

        /// <summary>Removes the column from the grid.</summary>
        public void Dispose()
        {
            Context?.Grid.UnregisterColumn(this);
            GC.SuppressFinalize(this);
        }

        /// <summary>Resets the cached <see cref="SortMemberPath"/> sort when the path changes.</summary>
        protected override void OnParametersSet()
        {
            if (!string.Equals(_lastSortMemberPath, SortMemberPath, StringComparison.Ordinal))
            {
                _lastSortMemberPath = SortMemberPath;
                _sortMemberPathSort = null;
            }
        }

        private DataGridSort<TItem>? GetSortMemberPathSort()
        {
            if (string.IsNullOrWhiteSpace(SortMemberPath))
            {
                return null;
            }

            return _sortMemberPathSort ??= CreateSortFromPath(SortMemberPath!);
        }

        /// <summary>Builds a sort from a property path such as <c>"Address.City"</c>.</summary>
        internal static DataGridSort<TItem> CreateSortFromPath(string path)
        {
            var parameter = Expression.Parameter(typeof(TItem), "item");
            Expression body = parameter;

            foreach (var part in path.Split('.'))
            {
                var property = body.Type.GetProperty(part, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                    ?? throw new ArgumentException($"'{part}' in SortMemberPath '{path}' is not a public property of {body.Type.Name}.", nameof(path));
                body = Expression.Property(body, property);
            }

            var lambda = Expression.Lambda(body, parameter);
            var method = typeof(DataGridSort<TItem>).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(candidate => candidate.Name == nameof(DataGridSort<TItem>.ByAscending) && candidate.GetParameters().Length == 1)
                .MakeGenericMethod(body.Type);

            return (DataGridSort<TItem>)method.Invoke(null, new object[] { lambda })!;
        }
    }
}
