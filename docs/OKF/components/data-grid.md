---
type: Blazor Component
title: "DataGrid<TItem>"
description: "A read-only data grid with WPF-style properties: sorting, single or extended selection, paging, virtualization, a remote items provider, column resizing, reordering and freezing, row details, and hierarchical rows."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGrid`1"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor"
generic_parameters: ["TItem"]
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor"
    title: "DataGrid Razor source"
---

# DataGrid<TItem>

A read-only data grid with WPF-style properties: sorting, single or extended selection, paging, virtualization, a remote items provider, column resizing, reordering and freezing, row details, and hierarchical rows.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DataGrid`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGrid<TItem>`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

- `TItem`

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AlternatingRowBackground` | `string` | `null` | No | `-` | `DataGrid<TItem>` | CSS color of every other row, such as a palette variable. |
| `AriaLabel` | `string` | `null` | No | `-` | `DataGrid<TItem>` | Accessible name used when there is no visible title. |
| `AutoFit` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Sizes columns to their widest content when data first loads. |
| `AutoGenerateColumns` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Adds a column per public simple-typed property, after declared columns. |
| `AutoPageSize` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Sets the page size to the rows that fit the grid height. |
| `CanUserReorderColumns` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Lets the user move columns. |
| `CanUserResizeColumns` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Lets the user resize columns. |
| `CanUserSortColumns` | `bool` | `true` | No | `-` | `DataGrid<TItem>` | Lets the user sort from headers. |
| `CellClick` | `EventCallback<DataGridCellClickEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked when a cell is clicked. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `DataGrid<TItem>` | Child markup rendered by the component. |
| `ChildItemsSource` | `Func<TItem, IEnumerable<TItem>>` | `null` | No | `-` | `DataGrid<TItem>` | Child rows of each item; makes the grid hierarchical. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ColumnReordered` | `EventCallback<DataGridColumnEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked after the user moves a column. |
| `ColumnWidth` | `string` | `"*"` | No | `-` | `DataGrid<TItem>` | Default column width in DataGridLength form (*, 2*, Auto, pixels). |
| `EmptyContent` | `RenderFragment` | `null` | No | `-` | `DataGrid<TItem>` | Replaces the default no-data text. |
| `EnableRowVirtualization` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Renders only the rows in view; needs a grid height. |
| `ErrorContent` | `RenderFragment<Exception>` | `null` | No | `-` | `DataGrid<TItem>` | Shown when loading fails and HandleLoadingError returned true. |
| `FrozenColumnCount` | `int` | `0` | No | `-` | `DataGrid<TItem>` | Leading columns that stay in place when scrolling sideways. |
| `FrozenEndColumnCount` | `int` | `0` | No | `-` | `DataGrid<TItem>` | Trailing columns that stay in place when scrolling sideways. |
| `GridLinesVisibility` | `DataGridGridLinesVisibility` | `DataGridGridLinesVisibility.Horizontal` | No | `-` | `DataGrid<TItem>` | All, Horizontal, Vertical, or None. |
| `HandleLoadingError` | `Func<Exception, bool>` | `null` | No | `-` | `DataGrid<TItem>` | Returns true to show a loading exception in the grid instead of rethrowing it. |
| `HasRowDetails` | `Func<TItem, bool>` | `null` | No | `-` | `DataGrid<TItem>` | Decides per row whether it has details. |
| `HeadersVisibility` | `DataGridHeadersVisibility` | `DataGridHeadersVisibility.Column` | No | `-` | `DataGrid<TItem>` | Column shows the header row; None hides it. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsHeaderSticky` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Keeps the header visible while scrolling; needs a grid height. |
| `IsHierarchyExpandedByDefault` | `bool` | `false` | No | `-` | `DataGrid<TItem>` | Whether hierarchy rows start expanded. |
| `ItemKey` | `Func<TItem, object>` | `null` | No | `-` | `DataGrid<TItem>` | Stable key per row for @key, selection and expanded state. |
| `ItemsProvider` | `DataGridItemsProvider<TItem>` | `null` | No | `-` | `DataGrid<TItem>` | Callback that loads one page or window of rows; use instead of ItemsSource. |
| `ItemsSource` | `IEnumerable<TItem>` | `null` | No | `-` | `DataGrid<TItem>` | Rows to show; an IQueryable is queried as is, an INotifyCollectionChanged source refreshes the grid. |
| `Loading` | `bool?` | `null` | No | `-` | `DataGrid<TItem>` | Forces the loading state; null shows it while an ItemsProvider loads. |
| `LoadingContent` | `RenderFragment` | `null` | No | `-` | `DataGrid<TItem>` | Replaces the default loading spinner. |
| `OverscanCount` | `int` | `3` | No | `-` | `DataGrid<TItem>` | Extra rows rendered around the visible ones when virtualizing. |
| `PagingSource` | `PaginationState` | `null` | No | `-` | `DataGrid<TItem>` | Shared PaginationState; the grid shows one page at a time. |
| `RowClass` | `Func<TItem, string>` | `null` | No | `-` | `DataGrid<TItem>` | CSS class per row. |
| `RowClick` | `EventCallback<DataGridRowClickEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked when a row is clicked, after selection updates. |
| `RowDetailsTemplate` | `RenderFragment<TItem>` | `null` | No | `-` | `DataGrid<TItem>` | Content of the details area under a row. |
| `RowDetailsVisibilityMode` | `DataGridRowDetailsVisibilityMode` | `DataGridRowDetailsVisibilityMode.VisibleWhenToggled` | No | `-` | `DataGrid<TItem>` | When details show: Collapsed, Visible, VisibleWhenSelected, or VisibleWhenToggled. |
| `RowDoubleClick` | `EventCallback<DataGridRowClickEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked when a row is double-clicked. |
| `RowHeight` | `double` | `36` | No | `-` | `DataGrid<TItem>` | Row height in pixels; also the virtualization item size. |
| `RowStyle` | `Func<TItem, string>` | `null` | No | `-` | `DataGrid<TItem>` | Inline CSS per row's cells. |
| `SelectedItem` | `TItem` | `null` | No | `@bind-SelectedItem` | `DataGrid<TItem>` | Current single selected item. |
| `SelectedItemChanged` | `EventCallback<TItem>` | `default` | No | `-` | `DataGrid<TItem>` | Binding callback paired with SelectedItem; normally supplied by @bind syntax. |
| `SelectedItems` | `IEnumerable<TItem>` | `null` | No | `@bind-SelectedItems` | `DataGrid<TItem>` | Current multi-selection. |
| `SelectedItemsChanged` | `EventCallback<IEnumerable<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Binding callback paired with SelectedItems; normally supplied by @bind syntax. |
| `SelectionChanged` | `EventCallback<DataGridSelectionChangedEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked after the selection changes, with added and removed rows. |
| `SelectionMode` | `DataGridSelectionMode` | `DataGridSelectionMode.Single` | No | `-` | `DataGrid<TItem>` | None, Single, or Extended. |
| `ShowHover` | `bool` | `true` | No | `-` | `DataGrid<TItem>` | Highlights the row under the pointer. |
| `Sorting` | `EventCallback<DataGridSortingEventArgs<TItem>>` | `default` | No | `-` | `DataGrid<TItem>` | Invoked before a sort change; set Handled to cancel it. |
| `Strings` | `DataGridStrings` | `computed` | No | `-` | `DataGrid<TItem>` | All grid text, for translation. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TextWrapping` | `TextWrapping` | `TextWrapping.NoWrap` | No | `-` | `DataGrid<TItem>` | NoWrap or Wrap for cell text. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<DataGrid TItem="Employee" ItemsSource="employees">
    <DataGridTextColumn TItem="Employee" TValue="string" Binding="e => e.Name" />
    <DataGridTextColumn TItem="Employee" TValue="decimal" Binding="e => e.Salary" StringFormat="C0" />
</DataGrid>
```

Configured/composed:

```razor
<DataGrid TItem="Employee" ItemsSource="employees" ItemKey="e => e.Id" PagingSource="paging"
          SelectionMode="DataGridSelectionMode.Extended" @bind-SelectedItems="selected"
          CanUserResizeColumns="true" CanUserReorderColumns="true" FrozenColumnCount="1"
          IsHeaderSticky="true" Style="height: 420px;" AriaLabel="Employees">
    <ChildContent>
        <DataGridSelectColumn TItem="Employee" />
        <DataGridTextColumn TItem="Employee" TValue="string" Binding="e => e.Name" SortDirection="ListSortDirection.Ascending" />
        <DataGridTemplateColumn TItem="Employee" Header="Team" SortMemberPath="Team">
            <CellTemplate><span class="badge">@context.Team</span></CellTemplate>
        </DataGridTemplateColumn>
        <DataGridCheckBoxColumn TItem="Employee" Binding="e => e.IsRemote" />
    </ChildContent>
    <RowDetailsTemplate>@context.Notes</RowDetailsTemplate>
</DataGrid>
<DataPager Source="paging" PageSizeOptions="pageSizes" />

@code {
    PaginationState paging = new() { PageSize = 25 };
    IEnumerable<Employee> selected = Enumerable.Empty<Employee>();
    int[] pageSizes = { 10, 25, 50 };
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `span`, `table`, `tbody`, `td`, `th`, `thead`, `tr`.
- Composed component elements observed in the Razor source: `CascadingValue`, `ContextualMenu`, `DataGridColumnsCollectedNotifier`, `DataGridDefer`, `Icon`, `ItemContent`, `Placeholder`, `Spinner`, `TItem`, `Virtualize`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `DataGridGridLinesVisibility`
- `DataGridHeadersVisibility`
- `DataGridItemsProvider<TItem>`
- `DataGridRowDetailsVisibilityMode`
- `DataGridSelectionMode`
- `DataGridStrings`
- `EventCallback<DataGridCellClickEventArgs<TItem>>`
- `EventCallback<DataGridColumnEventArgs<TItem>>`
- `EventCallback<DataGridRowClickEventArgs<TItem>>`
- `EventCallback<DataGridSelectionChangedEventArgs<TItem>>`
- `EventCallback<DataGridSortingEventArgs<TItem>>`
- `EventCallback<IEnumerable<TItem>>`
- `EventCallback<TItem>`
- `Func<Exception, bool>`
- `Func<TItem, bool>`
- `Func<TItem, IEnumerable<TItem>>`
- `Func<TItem, object>`
- `Func<TItem, string>`
- `IEnumerable<TItem>`
- `PaginationState`
- `RenderFragment<Exception>`
- `RenderFragment<TItem>`
- `TextWrapping`
- `TItem`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnInitialized`, `OnParametersSetAsync`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `CellClick` (`EventCallback<DataGridCellClickEventArgs<TItem>>`) is invoked with `cellClick`.
- `ColumnReordered` (`EventCallback<DataGridColumnEventArgs<TItem>>`) is invoked with `reordered`.
- `RowClick` (`EventCallback<DataGridRowClickEventArgs<TItem>>`) is invoked with `click`.
- `RowDoubleClick` (`EventCallback<DataGridRowClickEventArgs<TItem>>`) is invoked with `doubleClick`.
- `SelectedItemChanged` (`EventCallback<TItem>`) is invoked with `newPrimary`.
- `SelectedItemsChanged` (`EventCallback<IEnumerable<TItem>>`) is invoked with `selectedItems`.
- `SelectionChanged` (`EventCallback<DataGridSelectionChangedEventArgs<TItem>>`) is invoked with `changes`.
- `Sorting` (`EventCallback<DataGridSortingEventArgs<TItem>>`) is invoked with `args`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`
- `IServiceProvider`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.
- ``js/DataGrid.js`` is imported through the internal ``DataGridInterop`` helper for keyboard navigation, column resizing and reordering, frozen-column offsets, auto-fit, auto page size, the column options popup, and scrolling to a row.

Source files:

- [DataGrid.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor)
- [DataGrid.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor.cs)
- [DataGrid.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGrid.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-BodyBackground`
- `--semanticColors-BodyDivider`
- `--semanticColors-BodyStandoutBackground`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBorder`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBackground`
- `--semanticColors-InputBackgroundChecked`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticColors-InputForegroundChecked`
- `--semanticColors-ListHeaderBackgroundHovered`
- `--semanticColors-ListHeaderBackgroundPressed`
- `--semanticColors-ListItemBackgroundChecked`
- `--semanticColors-ListItemBackgroundCheckedHovered`
- `--semanticColors-ListItemBackgroundHovered`
- `--semanticColors-MenuBackground`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ErrorText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The table has role="grid", aria-rowcount, aria-colcount, aria-multiselectable in Extended mode and aria-busy while loading. Rows carry aria-rowindex and aria-selected; hierarchy rows aria-level and aria-expanded. Only the primary sort column gets aria-sort; sort changes are announced in a polite live region. The grid has one tab stop: arrow keys move between cells, Home and End go to the first and last cell of the row, Ctrl+Home and Ctrl+End to the first and last cell of the grid, Page Up and Page Down move ten rows. Space and Enter select the focused row (Space adds to an Extended selection), Ctrl+A selects all, + and - expand and collapse child rows and details. On a header, Enter sorts, Shift+Enter adds a sort level, + and - resize the column, Shift+R resets widths, and Alt+Down, Shift+F10 or the Menu key open the column menu, which offers sorting, filtering, resizing, and moving without a pointer. Expand buttons are native buttons with aria-expanded; selection boxes are role="checkbox" with aria-checked (mixed for a partial select-all). Set AriaLabel to name the grid.

## Exceptions

- Explicit source throw: `InvalidOperationException($"{nameof(ChildItemsSource)} works with {nameof(ItemsSource)} only.")`.
- Explicit source throw: `InvalidOperationException($"DataGrid requires either {nameof(ItemsSource)} or {nameof(ItemsProvider)}, but not both.")`.

## Gotchas and current limitations

- Set ItemsSource or ItemsProvider, not both; ChildItemsSource works with ItemsSource only.
- ItemsSource is re-read when the reference changes or an INotifyCollectionChanged source raises CollectionChanged. After changing a plain List in place, call RefreshAsync (WPF's Items.Refresh()).
- Editing is not built in (the grid is read-only); put inputs in a DataGridTemplateColumn.
- EnableRowVirtualization, AutoPageSize, and IsHeaderSticky need a grid height, for example Style="height: 400px". Virtualization switches to table layout, where star and Auto widths share space evenly.
- RowHeight is the expected height; Virtualize measures real rows, so borders and wrapped text are tolerated.
- Selection compares rows by ItemKey (default: the item). Set ItemKey when items are re-created on each load, such as with an ItemsProvider. With an ItemsProvider, Shift-ranges and select-all cover the loaded rows only.
- RowDetailsVisibilityMode defaults to VisibleWhenToggled (expand buttons); WPF's own default is VisibleWhenSelected.
- Sorting first raises Sorting; Handled cancels it. Shift+click always adds a sort level, as in WPF. Changing the sort moves a paged grid to its first page.
- Column widths set by the user are kept per column instance until ResetColumnWidthsAsync; they are not persisted.
- Frozen columns (FrozenColumnCount, FrozenEndColumnCount) count visible columns in display order and cannot be moved.
- Column components must be direct content of the grid (or inside fragments it renders); they render nothing themselves.
- HandleLoadingError returning false or null rethrows the exception.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
