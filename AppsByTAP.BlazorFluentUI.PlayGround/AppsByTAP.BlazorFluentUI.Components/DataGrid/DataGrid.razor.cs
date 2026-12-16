// Adapted from Microsoft Fluent UI Blazor's FluentDataGrid (MIT License,
// Copyright (c) Microsoft Corporation), which builds on ASP.NET Core QuickGrid (MIT License,
// Copyright (c) .NET Foundation and Contributors). See THIRD-PARTY-NOTICES.md.

#nullable enable

using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.ContextualMenu;
using AppsByTAP.BlazorFluentUI.Components.DataPager;
using AppsByTAP.BlazorFluentUI.Components.Icon;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A read-only data grid with WPF-style properties: columns, sorting (Shift+click adds a level), single or extended
    /// selection, paging through a shared <see cref="PaginationState"/>, row virtualization, a remote items provider,
    /// column resizing, reordering and freezing, row details, and hierarchical rows.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public partial class DataGrid<TItem> : BaseComponentViewModel, IAsyncDisposable
    {
        private const int HeaderRowCount = 1;
        private const double ResizeStep = 20;

        [Inject] IJSRuntime JSRuntime { get; set; } = default!;
        [Inject] IServiceProvider Services { get; set; } = default!;

        // ---------------------------------------------------------------- Data

        /// <summary>The rows to show. An <see cref="IQueryable{T}"/> is queried as it is; an <see cref="INotifyCollectionChanged"/> collection refreshes the grid when it changes.</summary>
        [Parameter] public IEnumerable<TItem>? ItemsSource { get; set; }

        /// <summary>A callback that supplies rows page by page or window by window, for server data. Use instead of <see cref="ItemsSource"/>.</summary>
        [Parameter] public DataGridItemsProvider<TItem>? ItemsProvider { get; set; }

        /// <summary>A stable key per row, such as a primary key. Used for <c>@key</c>, selection and expanded state. Defaults to the item itself.</summary>
        [Parameter] public Func<TItem, object?>? ItemKey { get; set; }

        /// <summary>Gives each item's child rows and turns the grid into a hierarchy (tree grid). Works with <see cref="ItemsSource"/> only.</summary>
        [Parameter] public Func<TItem, IEnumerable<TItem>?>? ChildItemsSource { get; set; }

        /// <summary>Whether hierarchy rows start expanded.</summary>
        [Parameter] public bool IsHierarchyExpandedByDefault { get; set; }

        // ---------------------------------------------------------------- Columns

        /// <summary>The column components, such as <see cref="DataGridTextColumn{TItem, TValue}"/>.</summary>
        [Parameter] public RenderFragment? ChildContent { get; set; }

        /// <summary>Creates a column for each public simple-typed property of <typeparamref name="TItem"/>, after any declared columns, as in WPF.</summary>
        [Parameter] public bool AutoGenerateColumns { get; set; }

        /// <summary>Default width of columns that do not set <c>Width</c>, in WPF <c>DataGridLength</c> form.</summary>
        [Parameter] public string ColumnWidth { get; set; } = "*";

        /// <summary>Sizes every column to its widest content once data first loads.</summary>
        [Parameter] public bool AutoFit { get; set; }

        /// <summary>Whether the user can sort columns from their headers.</summary>
        [Parameter] public bool CanUserSortColumns { get; set; } = true;

        /// <summary>Whether the user can resize columns, by dragging, with the header menu, or with + and - on a focused header.</summary>
        [Parameter] public bool CanUserResizeColumns { get; set; }

        /// <summary>Whether the user can reorder columns, by dragging headers or with the header menu.</summary>
        [Parameter] public bool CanUserReorderColumns { get; set; }

        /// <summary>Number of leading columns that stay in place when the grid scrolls horizontally.</summary>
        [Parameter] public int FrozenColumnCount { get; set; }

        /// <summary>Number of trailing columns that stay in place when the grid scrolls horizontally.</summary>
        [Parameter] public int FrozenEndColumnCount { get; set; }

        /// <summary>Raised after the user moves a column.</summary>
        [Parameter] public EventCallback<DataGridColumnEventArgs<TItem>> ColumnReordered { get; set; }

        // ---------------------------------------------------------------- Sorting

        /// <summary>Raised before a column's sort changes. Set <c>Handled</c> to cancel it.</summary>
        [Parameter] public EventCallback<DataGridSortingEventArgs<TItem>> Sorting { get; set; }

        // ---------------------------------------------------------------- Selection

        /// <summary>How rows can be selected.</summary>
        [Parameter] public DataGridSelectionMode SelectionMode { get; set; } = DataGridSelectionMode.Single;

        /// <summary>The selected row; in Extended mode, the most recently selected one.</summary>
        [Parameter] public TItem? SelectedItem { get; set; }

        /// <summary>Raised when <see cref="SelectedItem"/> changes.</summary>
        [Parameter] public EventCallback<TItem?> SelectedItemChanged { get; set; }

        /// <summary>All selected rows.</summary>
        [Parameter] public IEnumerable<TItem>? SelectedItems { get; set; }

        /// <summary>Raised when <see cref="SelectedItems"/> changes.</summary>
        [Parameter] public EventCallback<IEnumerable<TItem>> SelectedItemsChanged { get; set; }

        /// <summary>Raised after the selection changes, with the rows added and removed.</summary>
        [Parameter] public EventCallback<DataGridSelectionChangedEventArgs<TItem>> SelectionChanged { get; set; }

        // ---------------------------------------------------------------- Paging and virtualization

        /// <summary>A shared <see cref="PaginationState"/>; the grid shows one page at a time. Pass the same instance to a <c>DataPager</c>.</summary>
        [Parameter] public PaginationState? PagingSource { get; set; }

        /// <summary>Sets <see cref="PagingSource"/>'s page size to the number of rows that fit the grid's height. The grid needs a height.</summary>
        [Parameter] public bool AutoPageSize { get; set; }

        /// <summary>Renders only the rows in view, for long lists. The grid needs a height. Uses table layout, so star widths share space evenly.</summary>
        [Parameter] public bool EnableRowVirtualization { get; set; }

        /// <summary>Row height in pixels; also the item size used by virtualization and <see cref="AutoPageSize"/>.</summary>
        [Parameter] public double RowHeight { get; set; } = 36;

        /// <summary>Rows rendered above and below the visible ones when virtualizing.</summary>
        [Parameter] public int OverscanCount { get; set; } = 3;

        // ---------------------------------------------------------------- Rows

        /// <summary>Content of the details area under a row.</summary>
        [Parameter] public RenderFragment<TItem>? RowDetailsTemplate { get; set; }

        /// <summary>When row details are shown.</summary>
        [Parameter] public DataGridRowDetailsVisibilityMode RowDetailsVisibilityMode { get; set; } = DataGridRowDetailsVisibilityMode.VisibleWhenToggled;

        /// <summary>Decides per row whether it has details; rows without them get no expand button.</summary>
        [Parameter] public Func<TItem, bool>? HasRowDetails { get; set; }

        /// <summary>A CSS class for each row.</summary>
        [Parameter] public Func<TItem, string?>? RowClass { get; set; }

        /// <summary>Inline CSS for each row's cells.</summary>
        [Parameter] public Func<TItem, string?>? RowStyle { get; set; }

        /// <summary>Raised when a row is clicked, after selection is updated.</summary>
        [Parameter] public EventCallback<DataGridRowClickEventArgs<TItem>> RowClick { get; set; }

        /// <summary>Raised when a row is double-clicked.</summary>
        [Parameter] public EventCallback<DataGridRowClickEventArgs<TItem>> RowDoubleClick { get; set; }

        /// <summary>Raised when a cell is clicked.</summary>
        [Parameter] public EventCallback<DataGridCellClickEventArgs<TItem>> CellClick { get; set; }

        // ---------------------------------------------------------------- Appearance

        /// <summary>Which grid lines are drawn.</summary>
        [Parameter] public DataGridGridLinesVisibility GridLinesVisibility { get; set; } = DataGridGridLinesVisibility.Horizontal;

        /// <summary>Whether the column header row is shown.</summary>
        [Parameter] public DataGridHeadersVisibility HeadersVisibility { get; set; } = DataGridHeadersVisibility.Column;

        /// <summary>Keeps the header row visible while the grid scrolls. The grid needs a height.</summary>
        [Parameter] public bool IsHeaderSticky { get; set; }

        /// <summary>Background of every other row, such as a palette variable. Null leaves all rows the same.</summary>
        [Parameter] public string? AlternatingRowBackground { get; set; }

        /// <summary>Highlights the row under the pointer.</summary>
        [Parameter] public bool ShowHover { get; set; } = true;

        /// <summary>Default text wrapping of cells.</summary>
        [Parameter] public TextWrapping TextWrapping { get; set; } = TextWrapping.NoWrap;

        // ---------------------------------------------------------------- States

        /// <summary>Forces the loading state on or off. Null shows it while an <see cref="ItemsProvider"/> loads.</summary>
        [Parameter] public bool? Loading { get; set; }

        /// <summary>Replaces the default spinner shown while loading.</summary>
        [Parameter] public RenderFragment? LoadingContent { get; set; }

        /// <summary>Replaces the default "no data" text.</summary>
        [Parameter] public RenderFragment? EmptyContent { get; set; }

        /// <summary>Shown instead of rows when loading fails and <see cref="HandleLoadingError"/> returned true.</summary>
        [Parameter] public RenderFragment<Exception>? ErrorContent { get; set; }

        /// <summary>Decides whether a loading exception is shown in the grid (true) or rethrown (false or null).</summary>
        [Parameter] public Func<Exception, bool>? HandleLoadingError { get; set; }

        /// <summary>The grid's text, for translation.</summary>
        [Parameter] public DataGridStrings Strings { get; set; } = new();

        /// <summary>Accessible name of the grid.</summary>
        [Parameter] public string? AriaLabel { get; set; }

        // ================================================================ State

        private readonly DataGridContext<TItem> _context;
        private readonly EventCallbackSubscriber<PaginationState> _pageChangedSubscriber;
        private readonly EventCallbackSubscriber<object?> _columnsFirstCollectedSubscriber;
        private DataGridInterop<DataGrid<TItem>>? _interop;
        private ElementReference _root;
        private readonly string _id = "dg-" + Guid.NewGuid().ToString("N").Substring(0, 8);

        private readonly List<DataGridColumnBase<TItem>> _collectingColumns = new();
        private readonly HashSet<DataGridColumnBase<TItem>> _aliveColumns = new();
        private bool _collectingStarted;
        private List<DataGridColumnBase<TItem>> _allColumns = new();
        private List<DataGridColumnBase<TItem>> _columns = new();
        private List<DataGridColumnBase<TItem>>? _userOrder;
        private readonly Dictionary<DataGridColumnBase<TItem>, double> _userWidths = new();
        private bool _defaultSortApplied;

        private readonly List<DataGridSortColumn<TItem>> _sortColumns = new();
        private string _announcement = string.Empty;

        private List<DataGridRowInfo<TItem>> _rows = new();
        private int _totalItemCount;
        private CancellationTokenSource? _pendingLoad;
        private bool _isLoading;
        private bool _hasLoadedOnce;
        private Exception? _lastError;
        private Virtualize<DataGridRowInfo<TItem>>? _virtualize;
        private bool _virtualizeHasData;

        private object? _lastItemsSource;
        private object? _lastItemsProvider;
        private INotifyCollectionChanged? _observedCollection;
        private int _lastPageIndex = -1;
        private int _lastPageSize = -1;
        private bool _lastVirtualization;
        private IDataGridAsyncQueryExecutor? _asyncExecutor;

        private List<TItem> _selection = new();
        private int? _anchorIndex;
        private object? _lastSelectedItemParam;
        private object? _lastSelectedItemsParam;

        private readonly HashSet<object> _expandedDetails = new();
        private readonly HashSet<object> _toggledHierarchy = new();

        private List<ContextualMenuItem> _menuItems = new();
        private string? _menuTarget;
        private bool _menuOpen;
        private DataGridColumnBase<TItem>? _optionsColumn;
        private bool _optionsOpen;
        private string? _optionsTarget;
        private bool _positionOptionsPending;

        private bool _autoFitPending;
        private Dictionary<DataGridColumnBase<TItem>, double>? _autoFitWidths;
        private string? _lastJsSignature;

        /// <summary>Creates the grid.</summary>
        public DataGrid()
        {
            _context = new DataGridContext<TItem>(this);
            _pageChangedSubscriber = new EventCallbackSubscriber<PaginationState>(
                EventCallback.Factory.Create<PaginationState>(this, OnPageChangedAsync));
            _columnsFirstCollectedSubscriber = new EventCallbackSubscriber<object?>(
                EventCallback.Factory.Create<object?>(this, OnColumnsFirstCollectedAsync));
            _columnsFirstCollectedSubscriber.SubscribeOrMove(_context.ColumnsFirstCollected);
        }

        // ================================================================ Public API

        /// <summary>The visible columns in display order.</summary>
        public IReadOnlyList<DataGridColumnBase<TItem>> Columns => _columns;

        /// <summary>The current sort levels in priority order.</summary>
        public IReadOnlyList<DataGridSortColumn<TItem>> SortColumns => _sortColumns;

        /// <summary>Re-reads the data source, as WPF's <c>Items.Refresh()</c>. Call after changing a plain list in place.</summary>
        public async Task RefreshAsync()
        {
            await RefreshDataCoreAsync();
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>Sorts by <paramref name="column"/> alone. With no direction, a column already sorted alone toggles.</summary>
        public Task SortByColumnAsync(DataGridColumnBase<TItem> column, ListSortDirection? direction = null)
            => ApplySortAsync(column, direction, addLevel: false);

        /// <summary>Adds <paramref name="column"/> to the sort, or toggles it when it is already a level.</summary>
        public Task AddSortByColumnAsync(DataGridColumnBase<TItem> column, ListSortDirection? direction = null)
            => ApplySortAsync(column, direction, addLevel: true);

        /// <summary>Removes <paramref name="column"/> from the sort.</summary>
        public async Task RemoveSortByColumnAsync(DataGridColumnBase<TItem> column)
        {
            var index = _sortColumns.FindIndex(level => level.Column == column);

            if (index < 0 || await IsSortingHandledAsync(new DataGridSortingEventArgs<TItem>(column, null, false)))
            {
                return;
            }

            _sortColumns.RemoveAt(index);
            await SortChangedAsync();
        }

        /// <summary>Removes every sort level.</summary>
        public async Task ClearSortAsync()
        {
            if (_sortColumns.Count == 0)
            {
                return;
            }

            _sortColumns.Clear();
            await SortChangedAsync();
        }

        /// <summary>Selects every row: all of <see cref="ItemsSource"/>, or the loaded rows with an <see cref="ItemsProvider"/>. Extended mode only.</summary>
        public Task SelectAllAsync()
        {
            if (SelectionMode != DataGridSelectionMode.Extended)
            {
                return Task.CompletedTask;
            }

            var all = ItemsSource is not null && ItemsProvider is null
                ? (ChildItemsSource is null ? ItemsSource.ToList() : FlattenAll(ItemsSource))
                : _rows.Select(row => row.Item).ToList();

            return SetSelectionAsync(all, SelectedItem);
        }

        /// <summary>Clears the selection.</summary>
        public Task UnselectAllAsync() => SetSelectionAsync(new List<TItem>(), default);

        /// <summary>Scrolls the row at the zero-based <paramref name="index"/> of the current page or source into view.</summary>
        public Task ScrollIntoViewAsync(int index)
            => _interop?.ScrollToRowAsync(index, RowHeight, EnableRowVirtualization) ?? Task.CompletedTask;

        /// <summary>Whether <paramref name="item"/>'s details are expanded by its toggle button.</summary>
        public bool IsRowDetailsExpanded(TItem item) => _expandedDetails.Contains(KeyOf(item));

        /// <summary>Shows or hides <paramref name="item"/>'s details in <c>VisibleWhenToggled</c> mode.</summary>
        public Task ToggleRowDetailsAsync(TItem item)
        {
            var key = KeyOf(item);

            if (!_expandedDetails.Remove(key))
            {
                _expandedDetails.Add(key);
            }

            StateHasChanged();
            return Task.CompletedTask;
        }

        /// <summary>Expands or collapses <paramref name="item"/>'s child rows.</summary>
        public async Task ToggleExpandedAsync(TItem item)
        {
            var key = KeyOf(item);

            if (!_toggledHierarchy.Remove(key))
            {
                _toggledHierarchy.Add(key);
            }

            await RefreshAsync();
        }

        /// <summary>Expands every hierarchy row.</summary>
        public Task ExpandAllAsync() => SetAllExpandedAsync(true);

        /// <summary>Collapses every hierarchy row.</summary>
        public Task CollapseAllAsync() => SetAllExpandedAsync(false);

        /// <summary>Moves <paramref name="column"/> to the zero-based <paramref name="displayIndex"/>. Frozen columns cannot move.</summary>
        public async Task MoveColumnAsync(DataGridColumnBase<TItem> column, int displayIndex)
        {
            var order = (_userOrder ?? _allColumns).Where(c => c.IsVisible).ToList();

            if (!DataGridLogic.MoveColumn(order, column, displayIndex, FrozenColumnCount, FrozenEndColumnCount))
            {
                return;
            }

            var hidden = (_userOrder ?? _allColumns).Where(c => !c.IsVisible);
            _userOrder = order.Concat(hidden).ToList();
            ApplyColumnOrder();
            StateHasChanged();
            var reordered = new DataGridColumnEventArgs<TItem>(column, _columns.IndexOf(column));
            await ColumnReordered.InvokeAsync(reordered);
        }

        /// <summary>Sets <paramref name="column"/>'s width in pixels, as if the user resized it.</summary>
        public Task SetColumnWidthAsync(DataGridColumnBase<TItem> column, double width)
        {
            _userWidths[column] = Math.Max(MinWidthPixels(column), width);
            StateHasChanged();
            return Task.CompletedTask;
        }

        /// <summary>Restores every column to its declared width.</summary>
        public Task ResetColumnWidthsAsync()
        {
            _userWidths.Clear();
            _autoFitWidths = null;
            StateHasChanged();
            return Task.CompletedTask;
        }

        // ================================================================ Lifecycle

        /// <inheritdoc />
        protected override void OnInitialized()
        {
            _interop = new DataGridInterop<DataGrid<TItem>>(JSRuntime, this);
        }

        /// <inheritdoc />
        protected override async Task OnParametersSetAsync()
        {
            if (ItemsSource is not null && ItemsProvider is not null)
            {
                throw new InvalidOperationException($"DataGrid requires either {nameof(ItemsSource)} or {nameof(ItemsProvider)}, but not both.");
            }

            if (ChildItemsSource is not null && ItemsProvider is not null)
            {
                throw new InvalidOperationException($"{nameof(ChildItemsSource)} works with {nameof(ItemsSource)} only.");
            }

            _pageChangedSubscriber.SubscribeOrMove(PagingSource?.CurrentPageItemsChanged);
            SyncSelectionFromParameters();

            var sourceChanged = !ReferenceEquals(_lastItemsSource, ItemsSource) || !Equals(_lastItemsProvider, ItemsProvider);

            if (sourceChanged)
            {
                _lastItemsSource = ItemsSource;
                _lastItemsProvider = ItemsProvider;
                ObserveCollection(ItemsSource as INotifyCollectionChanged);
                _asyncExecutor = ResolveAsyncExecutor();
            }

            var pageChanged = PagingSource is not null && (PagingSource.PageIndex != _lastPageIndex || PagingSource.PageSize != _lastPageSize);
            var virtualizationChanged = _lastVirtualization != EnableRowVirtualization;
            _lastVirtualization = EnableRowVirtualization;

            if (_allColumns.Count > 0 && (sourceChanged || pageChanged || virtualizationChanged))
            {
                await RefreshDataCoreAsync();
            }
        }

        /// <inheritdoc />
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_interop is null)
            {
                return;
            }

            var options = JsOptions();

            if (!_interop.IsInitialized)
            {
                await _interop.InitializeAsync(_root, options);
                _lastJsSignature = options.Signature;
            }
            else if (options.Signature != _lastJsSignature)
            {
                _lastJsSignature = options.Signature;
                await _interop.UpdateAsync(options);
            }
            else if (FrozenColumnCount + FrozenEndColumnCount > 0)
            {
                await _interop.UpdateAsync(options);
            }

            if (_positionOptionsPending && _optionsOpen && _optionsTarget is not null)
            {
                _positionOptionsPending = false;
                await _interop.OpenPopupAsync(_optionsTarget);
            }

            if (_autoFitPending && _rows.Count > 0)
            {
                _autoFitPending = false;
                var widths = await _interop.MeasureAutoFitAsync();

                if (widths is { Length: > 0 } && widths.Length == _columns.Count)
                {
                    _autoFitWidths = _columns.Select((column, i) => (column, width: widths[i])).ToDictionary(x => x.column, x => x.width);
                    StateHasChanged();
                }
            }
        }

        /// <inheritdoc />
        public async ValueTask DisposeAsync()
        {
            _pendingLoad?.Cancel();
            _pageChangedSubscriber.Dispose();
            _columnsFirstCollectedSubscriber.Dispose();
            ObserveCollection(null);

            if (_interop is not null)
            {
                await _interop.DisposeAsync();
            }

            GC.SuppressFinalize(this);
        }

        // ================================================================ Columns

        internal void AddColumn(DataGridColumnBase<TItem> column)
        {
            if (!_collectingStarted || _collectingColumns.Contains(column))
            {
                return;
            }

            _collectingColumns.Add(column);
        }

        internal void RegisterColumn(DataGridColumnBase<TItem> column) => _aliveColumns.Add(column);

        internal void UnregisterColumn(DataGridColumnBase<TItem> column)
        {
            if (_aliveColumns.Remove(column))
            {
                _allColumns.Remove(column);
                _userOrder?.Remove(column);
                _userWidths.Remove(column);

                if (_sortColumns.RemoveAll(level => level.Column == column) > 0)
                {
                    _ = InvokeAsync(RefreshDataCoreAsync);
                }

                ApplyColumnOrder();
                _ = InvokeAsync(StateHasChanged);
            }
        }

        private void StartCollectingColumns()
        {
            _collectingColumns.Clear();
            _collectingStarted = true;
        }

        private void FinishCollectingColumns()
        {
            _collectingStarted = false;

            // A column whose parameters did not change does not re-render with the grid, so it is missing from this
            // pass. Keep the previous order for those and slot newly rendered columns in after their predecessor.
            var collected = MergeCollectedColumns(_allColumns.Where(_aliveColumns.Contains).ToList(), _collectingColumns, _aliveColumns);

            for (var i = 0; i < collected.Count; i++)
            {
                collected[i].DeclarationIndex = i;
            }
            var changed = collected.Count != _allColumns.Count || collected.Where((column, i) => !ReferenceEquals(column, _allColumns[i])).Any();
            _allColumns = collected;

            if (changed && _userOrder is not null)
            {
                // Keep the user's order for columns that still exist; new ones go where they were declared.
                var kept = _userOrder.Where(collected.Contains).ToList();
                foreach (var column in collected.Where(column => !kept.Contains(column)))
                {
                    kept.Insert(Math.Min(column.DeclarationIndex, kept.Count), column);
                }

                _userOrder = kept;
            }

            if (changed)
            {
                foreach (var stale in _userWidths.Keys.Where(column => !collected.Contains(column)).ToList())
                {
                    _userWidths.Remove(stale);
                }

                _sortColumns.RemoveAll(level => !collected.Contains(level.Column));
            }

            if (!_defaultSortApplied && collected.Count > 0)
            {
                _defaultSortApplied = true;
                _sortColumns.AddRange(collected
                    .Where(column => column.SortDirection is not null && column.EffectiveSortBy is not null)
                    .Select(column => new DataGridSortColumn<TItem>(column, column.SortDirection!.Value)));
            }

            ApplyColumnOrder();
        }

        internal static List<T> MergeCollectedColumns<T>(List<T> previous, IReadOnlyList<T> rendered, ICollection<T> alive) where T : class
        {
            if (alive.All(rendered.Contains))
            {
                return rendered.Where(alive.Contains).ToList();
            }

            var result = previous.ToList();

            for (var i = 0; i < rendered.Count; i++)
            {
                if (result.Contains(rendered[i]) || !alive.Contains(rendered[i]))
                {
                    continue;
                }

                var predecessor = i > 0 ? result.IndexOf(rendered[i - 1]) : -1;
                result.Insert(predecessor + 1, rendered[i]);
            }

            return result;
        }

        private void ApplyColumnOrder()
        {
            var ordered = _userOrder ?? DataGridLogic.OrderByDisplayIndex(_allColumns, column => column.DisplayIndex);
            _columns = ordered.Where(column => column.IsVisible).ToList();
        }

        private async Task OnColumnsFirstCollectedAsync(object? _)
        {
            _autoFitPending = AutoFit;
            await RefreshDataCoreAsync();
        }

        internal ListSortDirection? GetSortDirection(DataGridColumnBase<TItem> column)
            => _sortColumns.FirstOrDefault(level => level.Column == column)?.Direction;

        internal int GetDisplayIndex(DataGridColumnBase<TItem> column) => _columns.IndexOf(column);

        private int SortLevelOf(DataGridColumnBase<TItem> column) => _sortColumns.FindIndex(level => level.Column == column) + 1;

        // ================================================================ Sorting

        private async Task ApplySortAsync(DataGridColumnBase<TItem> column, ListSortDirection? direction, bool addLevel)
        {
            if (column.EffectiveSortBy is null)
            {
                return;
            }

            var existing = _sortColumns.FirstOrDefault(level => level.Column == column);
            ListSortDirection newDirection;

            if (direction is ListSortDirection requested)
            {
                newDirection = requested;
            }
            else if (existing is not null && (addLevel || _sortColumns.Count == 1))
            {
                newDirection = existing.Direction == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            }
            else
            {
                newDirection = ListSortDirection.Ascending;
            }

            if (await IsSortingHandledAsync(new DataGridSortingEventArgs<TItem>(column, newDirection, addLevel)))
            {
                return;
            }

            if (addLevel)
            {
                if (existing is not null)
                {
                    existing.Direction = newDirection;
                }
                else
                {
                    _sortColumns.Add(new DataGridSortColumn<TItem>(column, newDirection));
                }
            }
            else
            {
                _sortColumns.Clear();
                _sortColumns.Add(new DataGridSortColumn<TItem>(column, newDirection));
            }

            await SortChangedAsync();
        }

        private async Task<bool> IsSortingHandledAsync(DataGridSortingEventArgs<TItem> args)
        {
            await Sorting.InvokeAsync(args);
            return args.Handled;
        }

        private async Task SortChangedAsync()
        {
            _announcement = _sortColumns.Count == 0
                ? Strings.SortClearedAnnouncement
                : string.Format(CultureInfo.CurrentCulture, Strings.SortedAnnouncementFormat, HeaderText(_sortColumns[0].Column),
                    _sortColumns[0].Ascending ? Strings.Ascending : Strings.Descending);

            if (PagingSource is not null && PagingSource.PageIndex != 0)
            {
                // Moving to the first page reloads the data through OnPageChangedAsync.
                await PagingSource.MoveToFirstPageAsync();
            }
            else
            {
                await RefreshDataCoreAsync();
            }

            StateHasChanged();
        }

        // ================================================================ Data loading

        private Task OnPageChangedAsync(PaginationState _) => RefreshDataCoreAsync();

        private async Task RefreshDataCoreAsync()
        {
            _pendingLoad?.Cancel();
            var thisLoad = _pendingLoad = new CancellationTokenSource();

            if (PagingSource is not null)
            {
                _lastPageIndex = PagingSource.PageIndex;
                _lastPageSize = PagingSource.PageSize;
            }

            if (EnableRowVirtualization)
            {
                if (_virtualize is not null)
                {
                    await _virtualize.RefreshDataAsync();
                }

                _pendingLoad = null;
                StateHasChanged();
                return;
            }

            var startIndex = PagingSource is null ? 0 : PagingSource.PageIndex * PagingSource.PageSize;
            var request = new DataGridItemsProviderRequest<TItem>(startIndex, PagingSource?.PageSize, _sortColumns.ToList(), thisLoad.Token);

            _isLoading = ItemsProvider is not null || _asyncExecutor is not null;
            if (_isLoading && _hasLoadedOnce)
            {
                StateHasChanged();
            }

            var result = await ResolveItemsAsync(request);

            if (thisLoad.IsCancellationRequested)
            {
                return;
            }

            _rows = result.Rows;
            _totalItemCount = result.Total;
            _isLoading = false;
            _hasLoadedOnce = true;
            _pendingLoad = null;

            if (PagingSource is not null)
            {
                await PagingSource.SetItemCountAsync(_totalItemCount);
            }

            StateHasChanged();
        }

        private async ValueTask<ItemsProviderResult<DataGridRowInfo<TItem>>> ProvideVirtualizedItemsAsync(ItemsProviderRequest request)
        {
            var startIndex = request.StartIndex;
            var count = request.Count;

            if (PagingSource is not null)
            {
                startIndex += PagingSource.PageIndex * PagingSource.PageSize;
                count = Math.Max(0, Math.Min(request.Count, PagingSource.PageSize - request.StartIndex));
            }

            var providerRequest = new DataGridItemsProviderRequest<TItem>(startIndex, count, _sortColumns.ToList(), request.CancellationToken);
            var result = await ResolveItemsAsync(providerRequest);

            if (request.CancellationToken.IsCancellationRequested)
            {
                return default;
            }

            var hadData = _virtualizeHasData;
            var totalChanged = result.Total != _totalItemCount;
            _totalItemCount = result.Total;
            _rows = result.Rows;
            _virtualizeHasData = true;
            _hasLoadedOnce = true;

            if (PagingSource is not null)
            {
                await PagingSource.SetItemCountAsync(result.Total);
            }

            if (!hadData || totalChanged || _isLoading)
            {
                _isLoading = false;
                _ = InvokeAsync(StateHasChanged);
            }

            var viewCount = PagingSource is null
                ? result.Total
                : Math.Max(0, Math.Min(PagingSource.PageSize, result.Total - (PagingSource.PageIndex * PagingSource.PageSize)));

            return new ItemsProviderResult<DataGridRowInfo<TItem>>(result.Rows, viewCount);
        }

        private async Task<(List<DataGridRowInfo<TItem>> Rows, int Total)> ResolveItemsAsync(DataGridItemsProviderRequest<TItem> request)
        {
            _lastError = null;

            try
            {
                if (ItemsProvider is not null)
                {
                    var providerResult = await ItemsProvider(request);
                    var index = request.StartIndex;
                    return (providerResult.Items.Select(item => new DataGridRowInfo<TItem>(item, index++)).ToList(), providerResult.TotalItemCount);
                }

                if (ItemsSource is null)
                {
                    return (new List<DataGridRowInfo<TItem>>(), 0);
                }

                if (ChildItemsSource is not null)
                {
                    var flat = DataGridLogic.FlattenHierarchy(ItemsSource, ChildItemsSource, IsExpanded,
                        level => request.ApplySorting(level.AsQueryable()));
                    var page = flat.Skip(request.StartIndex);
                    return ((request.Count is int take ? page.Take(take) : page).ToList(), flat.Count);
                }

                var query = ItemsSource as IQueryable<TItem> ?? ItemsSource.AsQueryable();
                var pageQuery = request.ApplyTo(query);

                if (_asyncExecutor is not null)
                {
                    var total = await _asyncExecutor.CountAsync(query, request.CancellationToken);
                    var items = request.Count == 0 ? Array.Empty<TItem>() : await _asyncExecutor.ToArrayAsync(pageQuery, request.CancellationToken);
                    var asyncIndex = request.StartIndex;
                    return (items.Select(item => new DataGridRowInfo<TItem>(item, asyncIndex++)).ToList(), total);
                }

                var syncIndex = request.StartIndex;
                return (pageQuery.ToList().Select(item => new DataGridRowInfo<TItem>(item, syncIndex++)).ToList(), query.Count());
            }
            catch (OperationCanceledException) when (request.CancellationToken.IsCancellationRequested)
            {
            }
            catch (Exception ex) when (HandleLoadingError?.Invoke(ex) == true)
            {
                _lastError = ex.GetBaseException();
                _isLoading = false;
            }

            return (new List<DataGridRowInfo<TItem>>(), 0);
        }

        private IDataGridAsyncQueryExecutor? ResolveAsyncExecutor()
        {
            if (ItemsSource is not IQueryable<TItem> queryable)
            {
                return null;
            }

            return Services.GetServices<IDataGridAsyncQueryExecutor>().FirstOrDefault(executor => executor.IsSupported(queryable));
        }

        private void ObserveCollection(INotifyCollectionChanged? collection)
        {
            if (ReferenceEquals(_observedCollection, collection))
            {
                return;
            }

            if (_observedCollection is not null)
            {
                _observedCollection.CollectionChanged -= OnCollectionChanged;
            }

            _observedCollection = collection;

            if (collection is not null)
            {
                collection.CollectionChanged += OnCollectionChanged;
            }
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
            => _ = InvokeAsync(RefreshAsync);

        private bool EffectiveLoading => Loading ?? (_isLoading || (ItemsProvider is not null && !_hasLoadedOnce));

        // ================================================================ Selection

        private IEqualityComparer<TItem> Comparer => new ItemKeyComparer<TItem>(KeyOf);

        private object KeyOf(TItem item) => (ItemKey?.Invoke(item) ?? item) ?? string.Empty;

        private bool IsSelected(TItem item) => _selection.Contains(item, Comparer);

        private void SyncSelectionFromParameters()
        {
            if (!ReferenceEquals(_lastSelectedItemsParam, SelectedItems) && SelectedItems is not null)
            {
                _lastSelectedItemsParam = SelectedItems;
                _selection = SelectionMode == DataGridSelectionMode.Single ? SelectedItems.Take(1).ToList() : SelectedItems.ToList();
            }

            if (!Equals(_lastSelectedItemParam, SelectedItem))
            {
                _lastSelectedItemParam = SelectedItem;

                if (SelectedItem is null)
                {
                    if (SelectionMode != DataGridSelectionMode.Extended || SelectedItems is null)
                    {
                        _selection.Clear();
                    }
                }
                else if (SelectionMode != DataGridSelectionMode.Extended)
                {
                    _selection = new List<TItem> { SelectedItem };
                }
                else if (!IsSelected(SelectedItem))
                {
                    _selection = new List<TItem> { SelectedItem };
                }
            }

            if (SelectionMode == DataGridSelectionMode.None && _selection.Count > 0)
            {
                _selection.Clear();
            }
        }

        private async Task SetSelectionAsync(List<TItem> selection, TItem? primary)
        {
            var comparer = Comparer;
            var added = selection.Where(item => !_selection.Contains(item, comparer)).ToList();
            var removed = _selection.Where(item => !selection.Contains(item, comparer)).ToList();

            if (added.Count == 0 && removed.Count == 0)
            {
                return;
            }

            _selection = selection;
            var newPrimary = primary is not null && selection.Contains(primary, comparer) ? primary : selection.LastOrDefault();

            _lastSelectedItemParam = newPrimary;
            _lastSelectedItemsParam = null;

            await SelectedItemChanged.InvokeAsync(newPrimary);
            var selectedItems = _selection.ToList();
            await SelectedItemsChanged.InvokeAsync(selectedItems);
            var changes = new DataGridSelectionChangedEventArgs<TItem>(added, removed);
            await SelectionChanged.InvokeAsync(changes);
            StateHasChanged();
        }

        private Task SelectRowAsync(DataGridRowInfo<TItem> row, bool ctrl, bool shift)
        {
            var (selection, anchor) = DataGridLogic.ApplyClick(_selection, _rows, row, _anchorIndex, ctrl, shift, SelectionMode, Comparer);
            _anchorIndex = anchor;
            return SetSelectionAsync(selection, row.Item);
        }

        internal bool IsItemSelected(TItem item) => IsSelected(item);

        internal Task ToggleItemSelectionAsync(TItem item)
        {
            var comparer = Comparer;
            var row = _rows.FirstOrDefault(candidate => comparer.Equals(candidate.Item, item));
            var info = _rows.Any(candidate => comparer.Equals(candidate.Item, item)) ? row : new DataGridRowInfo<TItem>(item, -1);
            return SelectRowAsync(info, ctrl: SelectionMode == DataGridSelectionMode.Extended || IsSelected(item), shift: false);
        }

        internal bool? AllRowsSelectedState()
        {
            if (_selection.Count == 0)
            {
                return false;
            }

            var total = ItemsSource is not null && ItemsProvider is null && ChildItemsSource is null ? ItemsSource.Count() : _rows.Count;
            return _selection.Count >= total ? true : null;
        }

        internal Task ToggleSelectAllAsync() => AllRowsSelectedState() == true ? UnselectAllAsync() : SelectAllAsync();

        private List<TItem> FlattenAll(IEnumerable<TItem> roots)
            => DataGridLogic.FlattenHierarchy(roots, ChildItemsSource!, _ => true, level => level).Select(row => row.Item).ToList();

        // ================================================================ Hierarchy and details

        private bool IsExpanded(TItem item) => IsHierarchyExpandedByDefault ^ _toggledHierarchy.Contains(KeyOf(item));

        private async Task SetAllExpandedAsync(bool expanded)
        {
            _toggledHierarchy.Clear();

            if (expanded != IsHierarchyExpandedByDefault && ItemsSource is not null && ChildItemsSource is not null)
            {
                foreach (var item in FlattenAll(ItemsSource))
                {
                    _toggledHierarchy.Add(KeyOf(item));
                }
            }

            await RefreshAsync();
        }

        private bool ShowsDetails(TItem item) => RowDetailsTemplate is not null && (HasRowDetails?.Invoke(item) ?? true) && RowDetailsVisibilityMode switch
        {
            DataGridRowDetailsVisibilityMode.Visible => true,
            DataGridRowDetailsVisibilityMode.VisibleWhenSelected => IsSelected(item),
            DataGridRowDetailsVisibilityMode.VisibleWhenToggled => IsRowDetailsExpanded(item),
            _ => false,
        };

        private bool ShowsDetailsToggle => RowDetailsTemplate is not null && RowDetailsVisibilityMode == DataGridRowDetailsVisibilityMode.VisibleWhenToggled;

        private DataGridColumnBase<TItem>? HierarchyColumn
            => ChildItemsSource is null ? null : _columns.FirstOrDefault(column => column.IsHierarchyColumn) ?? _columns.FirstOrDefault(column => column is not DataGridSelectColumn<TItem>);

        private DataGridColumnBase<TItem>? DetailsToggleColumn
            => ShowsDetailsToggle ? _columns.FirstOrDefault(column => column is not DataGridSelectColumn<TItem>) : null;

        // ================================================================ Events from markup

        private async Task OnRowClickAsync(DataGridRowInfo<TItem> row, MouseEventArgs e)
        {
            if (SelectionMode != DataGridSelectionMode.None)
            {
                await SelectRowAsync(row, e.CtrlKey || e.MetaKey, e.ShiftKey);
            }

            var click = new DataGridRowClickEventArgs<TItem>(row.Item, row.Index, e);
            await RowClick.InvokeAsync(click);
        }

        private Task OnRowDoubleClickAsync(DataGridRowInfo<TItem> row, MouseEventArgs e)
        {
            var doubleClick = new DataGridRowClickEventArgs<TItem>(row.Item, row.Index, e);
            return RowDoubleClick.InvokeAsync(doubleClick);
        }

        private Task OnCellClickAsync(DataGridRowInfo<TItem> row, DataGridColumnBase<TItem> column, MouseEventArgs e)
        {
            var cellClick = new DataGridCellClickEventArgs<TItem>(row.Item, column, e);
            return CellClick.InvokeAsync(cellClick);
        }

        private async Task OnRowKeyDownWithToggleAsync(DataGridRowInfo<TItem> row, KeyboardEventArgs e)
        {
            var expand = e.Key is "+" or "Add";
            var collapse = e.Key is "-" or "Subtract";

            if (expand || collapse)
            {
                if (row.HasChildren && row.IsExpanded != expand)
                {
                    await ToggleExpandedAsync(row.Item);
                }

                if (ShowsDetailsToggle && (HasRowDetails?.Invoke(row.Item) ?? true) && IsRowDetailsExpanded(row.Item) != expand)
                {
                    await ToggleRowDetailsAsync(row.Item);
                }

                return;
            }

            await OnRowKeyDownAsync(row, e);
        }

        private async Task OnRowKeyDownAsync(DataGridRowInfo<TItem> row, KeyboardEventArgs e)
        {
            if (SelectionMode == DataGridSelectionMode.None)
            {
                return;
            }

            if (e.Key is " " or "Enter")
            {
                await SelectRowAsync(row, e.CtrlKey || e.MetaKey || (SelectionMode == DataGridSelectionMode.Extended && e.Key == " "), e.ShiftKey);
            }
            else if ((e.CtrlKey || e.MetaKey) && (e.Key == "a" || e.Key == "A"))
            {
                await SelectAllAsync();
            }
        }

        private async Task OnHeaderClickAsync(DataGridColumnBase<TItem> column, MouseEventArgs e)
        {
            if (e.ShiftKey)
            {
                await AddSortByColumnAsync(column);
            }
            else
            {
                await SortByColumnAsync(column);
            }
        }

        private async Task OnHeaderKeyDownAsync(DataGridColumnBase<TItem> column, KeyboardEventArgs e)
        {
            if (!column.CanResize(CanUserResizeColumns))
            {
                return;
            }

            if (e.Key is "+" or "=")
            {
                await ResizeColumnByAsync(column, ResizeStep);
            }
            else if (e.Key is "-" or "_")
            {
                await ResizeColumnByAsync(column, -ResizeStep);
            }
            else if (e.ShiftKey && (e.Key == "R" || e.Key == "r"))
            {
                await ResetColumnWidthsAsync();
            }
        }

        private async Task ResizeColumnByAsync(DataGridColumnBase<TItem> column, double delta)
        {
            if (_interop is null)
            {
                return;
            }

            var current = _userWidths.TryGetValue(column, out var known) ? known : await _interop.GetColumnWidthAsync(column.ColumnId);

            if (current <= 0)
            {
                return;
            }

            await SetColumnWidthAsync(column, current + delta);
        }

        /// <summary>Called by DataGrid.js when a column resize drag ends.</summary>
        [JSInvokable]
        public void OnColumnResized(string columnId, double width)
        {
            var column = _columns.FirstOrDefault(c => c.ColumnId == columnId);

            if (column is not null)
            {
                _userWidths[column] = Math.Max(MinWidthPixels(column), width);
                StateHasChanged();
            }
        }

        /// <summary>Called by DataGrid.js when a header is dropped on another.</summary>
        [JSInvokable]
        public async Task OnColumnDropped(string sourceId, string targetId, bool insertAfter)
        {
            var source = _columns.FirstOrDefault(c => c.ColumnId == sourceId);
            var target = _columns.FirstOrDefault(c => c.ColumnId == targetId);

            if (source is null || target is null || source == target || !source.CanReorder(CanUserReorderColumns))
            {
                return;
            }

            var from = _columns.IndexOf(source);
            var to = _columns.IndexOf(target) + (insertAfter ? 1 : 0);

            if (from < to)
            {
                to--;
            }

            await MoveColumnAsync(source, to);
        }

        /// <summary>Called by DataGrid.js with the number of rows that fit when <see cref="AutoPageSize"/> is on.</summary>
        [JSInvokable]
        public async Task OnVisibleRowCountChanged(int rows)
        {
            if (AutoPageSize && PagingSource is not null && rows > 0)
            {
                await PagingSource.SetPageSizeAsync(rows);
            }
        }

        // ================================================================ Header menu

        private void OpenHeaderMenu(DataGridColumnBase<TItem> column)
        {
            var items = new List<ContextualMenuItem>();

            if (column.CanSort(CanUserSortColumns))
            {
                items.Add(MenuItem(Strings.SortAscending, IconTypes.ChevronUp, () => SortByColumnAsync(column, ListSortDirection.Ascending), GetSortDirection(column) == ListSortDirection.Ascending && _sortColumns.Count == 1));
                items.Add(MenuItem(Strings.SortDescending, IconTypes.ChevronDown, () => SortByColumnAsync(column, ListSortDirection.Descending), GetSortDirection(column) == ListSortDirection.Descending && _sortColumns.Count == 1));

                if (_sortColumns.Count > 0 && GetSortDirection(column) is null)
                {
                    items.Add(MenuItem(Strings.AddToSort, IconTypes.None, () => AddSortByColumnAsync(column)));
                }

                if (GetSortDirection(column) is not null)
                {
                    items.Add(MenuItem(Strings.RemoveSort, IconTypes.None, () => RemoveSortByColumnAsync(column)));
                }

                if (_sortColumns.Count > 1)
                {
                    items.Add(MenuItem(Strings.ClearSort, IconTypes.None, ClearSortAsync));
                }
            }

            if (column.ColumnOptions is not null)
            {
                AddDivider(items);
                items.Add(MenuItem(Strings.Filter, IconTypes.Filter, () => ShowColumnOptionsAsync(column)));
            }

            if (column.CanResize(CanUserResizeColumns))
            {
                AddDivider(items);
                items.Add(MenuItem(Strings.WidenColumn, IconTypes.None, () => ResizeColumnByAsync(column, ResizeStep)));
                items.Add(MenuItem(Strings.NarrowColumn, IconTypes.None, () => ResizeColumnByAsync(column, -ResizeStep)));
                items.Add(MenuItem(Strings.ResetColumnWidths, IconTypes.None, ResetColumnWidthsAsync));
            }

            if (IsReorderable(column))
            {
                var index = _columns.IndexOf(column);
                var first = FrozenColumnCount;
                var last = _columns.Count - 1 - FrozenEndColumnCount;
                AddDivider(items);
                items.Add(MenuItem(Strings.MoveColumnLeft, IconTypes.None, () => MoveColumnAsync(column, index - 1), disabled: index <= first));
                items.Add(MenuItem(Strings.MoveColumnRight, IconTypes.None, () => MoveColumnAsync(column, index + 1), disabled: index >= last));
                items.Add(MenuItem(Strings.MoveColumnToStart, IconTypes.None, () => MoveColumnAsync(column, first), disabled: index <= first));
                items.Add(MenuItem(Strings.MoveColumnToEnd, IconTypes.None, () => MoveColumnAsync(column, last), disabled: index >= last));
            }

            _menuItems = items;
            _menuTarget = MenuButtonId(column);
            _menuOpen = true;
        }

        private static void AddDivider(List<ContextualMenuItem> items)
        {
            if (items.Count > 0)
            {
                items.Add(new ContextualMenuItem { ItemType = ContextualMenuItemType.Divider });
            }
        }

        private static ContextualMenuItem MenuItem(string text, IconTypes icon, Func<Task> action, bool isChecked = false, bool disabled = false)
            => new()
            {
                Text = text,
                Icon = icon,
                IsChecked = isChecked,
                Disabled = disabled,
                OnClick = _ => action(),
            };

        /// <summary>Opens <paramref name="column"/>'s <c>ColumnOptions</c> in a popup under its header.</summary>
        public Task ShowColumnOptionsAsync(DataGridColumnBase<TItem> column)
        {
            if (column.ColumnOptions is null)
            {
                return Task.CompletedTask;
            }

            _optionsColumn = column;
            _optionsTarget = MenuButtonId(column);
            _optionsOpen = true;
            _positionOptionsPending = true;
            StateHasChanged();
            return Task.CompletedTask;
        }

        /// <summary>Closes the column options popup. Called by DataGrid.js on Escape or a click outside it.</summary>
        [JSInvokable]
        public void CloseColumnOptions()
        {
            if (_optionsOpen)
            {
                _optionsOpen = false;
                _optionsColumn = null;
                StateHasChanged();
            }
        }

        private bool HasHeaderMenu(DataGridColumnBase<TItem> column)
            => column.CanSort(CanUserSortColumns) || column.ColumnOptions is not null || column.CanResize(CanUserResizeColumns) || IsReorderable(column);

        private bool IsReorderable(DataGridColumnBase<TItem> column)
        {
            if (!column.CanReorder(CanUserReorderColumns))
            {
                return false;
            }

            var index = _columns.IndexOf(column);
            return index >= FrozenColumnCount && index < _columns.Count - FrozenEndColumnCount && _columns.Count - FrozenColumnCount - FrozenEndColumnCount > 1;
        }

        // ================================================================ Rendering helpers

        private string MenuButtonId(DataGridColumnBase<TItem> column) => $"{RootId}-{column.ColumnId}-menu";

        private string RootId => string.IsNullOrEmpty(ID) ? _id : ID;

        private static string HeaderText(DataGridColumnBase<TItem> column) => column.DisplayHeader ?? string.Empty;

        private bool IsGridMode => !EnableRowVirtualization;

        private string? PinSide(int displayIndex)
        {
            if (displayIndex < FrozenColumnCount)
            {
                return "start";
            }

            return displayIndex >= _columns.Count - FrozenEndColumnCount ? "end" : null;
        }

        private double MinWidthPixels(DataGridColumnBase<TItem> column)
        {
            var css = DataGridLength.ToCss(column.MinWidth ?? string.Empty);
            return css is not null && css.EndsWith("px", StringComparison.Ordinal)
                   && double.TryParse(css[..^2], NumberStyles.Float, CultureInfo.InvariantCulture, out var px) ? px : 40;
        }

        private string? EffectiveWidth(DataGridColumnBase<TItem> column)
        {
            if (_userWidths.TryGetValue(column, out var user))
            {
                return user.ToString("0.##", CultureInfo.InvariantCulture) + "px";
            }

            if (_autoFitWidths is not null && _autoFitWidths.TryGetValue(column, out var fit))
            {
                return Math.Max(fit, MinWidthPixels(column)).ToString("0.##", CultureInfo.InvariantCulture) + "px";
            }

            return column.Width ?? ColumnWidth;
        }

        private string GridTemplateColumns
            => string.Join(" ", _columns.Select(column => DataGridLength.ToGridTrack(EffectiveWidth(column), column.MinWidth)));

        private string TableStyle
            => IsGridMode ? $"grid-template-columns: {GridTemplateColumns};" : string.Empty;

        private string RootStyle => Style;

        private string RowHeightCss => RowHeight.ToString("0.##", CultureInfo.InvariantCulture) + "px";

        private string HeaderCellStyle(DataGridColumnBase<TItem> column)
        {
            var style = $"height: {RowHeightCss}; min-width: {DataGridLength.ToCss(column.MinWidth) ?? "0px"};";

            if (!IsGridMode && DataGridLength.ToTableWidth(EffectiveWidth(column)) is string width)
            {
                style += $" width: {width};";
            }

            return style + " " + column.Style;
        }

        private string CellStyle(DataGridColumnBase<TItem> column, DataGridRowInfo<TItem> row, bool selected)
        {
            var wraps = (column.TextWrapping ?? TextWrapping) == TextWrapping.Wrap && IsGridMode;
            var style = (wraps ? "min-height: " : "height: ") + RowHeightCss + ";";

            if (!selected && row.Index % 2 == 1 && !string.IsNullOrWhiteSpace(AlternatingRowBackground))
            {
                style += $" background: {AlternatingRowBackground};";
            }

            if (!string.IsNullOrEmpty(column.Style))
            {
                style += " " + column.Style;
            }

            var rowStyle = RowStyle?.Invoke(row.Item);
            return string.IsNullOrEmpty(rowStyle) ? style : $"{style} {rowStyle}";
        }

        private string CellClass(DataGridColumnBase<TItem> column, int displayIndex)
        {
            var wrapping = column.TextWrapping ?? TextWrapping;
            var css = $"dg-cell dg-align-{column.HorizontalContentAlignment.ToString().ToLowerInvariant()}";

            if (wrapping == TextWrapping.Wrap)
            {
                css += " dg-wrap";
            }

            if (PinSide(displayIndex) is string pin)
            {
                css += $" dg-pinned dg-pinned-{pin}";
            }

            return string.IsNullOrEmpty(column.ClassName) ? css : $"{css} {column.ClassName}";
        }

        private string RowCss(DataGridRowInfo<TItem> row, bool selected)
        {
            var css = "dg-row";

            if (selected)
            {
                css += " dg-row-selected";
            }

            if (row.Index % 2 == 1)
            {
                css += " dg-row-alt";
            }

            var custom = RowClass?.Invoke(row.Item);
            return string.IsNullOrEmpty(custom) ? css : $"{css} {custom}";
        }

        private string? AriaSort(DataGridColumnBase<TItem> column)
        {
            if (_sortColumns.Count == 0 || _sortColumns[0].Column != column)
            {
                return column.CanSort(CanUserSortColumns) ? "none" : null;
            }

            return _sortColumns[0].Ascending ? "ascending" : "descending";
        }

        private string RootClass
        {
            get
            {
                var css = $"dg-root dg-lines-{GridLinesVisibility.ToString().ToLowerInvariant()}";

                if (IsHeaderSticky)
                {
                    css += " dg-sticky-header";
                }

                if (ShowHover)
                {
                    css += " dg-hover";
                }

                return string.IsNullOrEmpty(ClassName) ? css : $"{css} {ClassName}";
            }
        }

        private DataGridJsOptions JsOptions()
        {
            var options = new DataGridJsOptions
            {
                Resizable = _columns.Any(column => column.CanResize(CanUserResizeColumns)),
                Reorderable = _columns.Any(IsReorderable),
                Pinned = FrozenColumnCount + FrozenEndColumnCount > 0,
                AutoPageSize = AutoPageSize && PagingSource is not null,
                RowHeight = RowHeight,
                GridMode = IsGridMode,
            };

            options.Signature = string.Join("|", options.Resizable, options.Reorderable, options.Pinned, options.AutoPageSize, options.GridMode,
                string.Join(",", _columns.Select(column => column.ColumnId)), GridTemplateColumns);
            return options;
        }

        internal sealed class DataGridJsOptions
        {
            public bool Resizable { get; set; }
            public bool Reorderable { get; set; }
            public bool Pinned { get; set; }
            public bool AutoPageSize { get; set; }
            public double RowHeight { get; set; }
            public bool GridMode { get; set; }

            [System.Text.Json.Serialization.JsonIgnore]
            public string Signature { get; set; } = string.Empty;
        }
    }
}
