---
type: Blazor Component
title: "DataGridTextColumn<TItem, TValue>"
description: "A DataGrid column that shows the formatted text of a bound value, as WPF's DataGridTextColumn."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTextColumn.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridTextColumn`2"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTextColumn.razor"
generic_parameters: ["TItem", "TValue"]
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTextColumn.razor"
    title: "DataGridTextColumn Razor source"
---

# DataGridTextColumn<TItem, TValue>

A DataGrid column that shows the formatted text of a bound value, as WPF's DataGridTextColumn.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DataGrid`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridTextColumn<TItem, TValue>`
- Base type: `DataGridColumnBase<TItem>`
- Intended level: consumer-facing component.

### Generic type parameters

- `TItem`
- `TValue`

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Binding` | `Expression<Func<TItem, TValue>>` | `null` | Yes | `-` | `DataGridTextColumn<TItem, TValue>` | The bound value as an expression, such as x => x.Name. |
| `CanUserReorder` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserReorderColumns for this column. |
| `CanUserResize` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserResizeColumns for this column. |
| `CanUserSort` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserSortColumns for this column. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ColumnOptions` | `RenderFragment` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Content, such as a filter, opened from the column menu. |
| `Comparer` | `IComparer<TValue>` | `null` | No | `-` | `DataGridTextColumn<TItem, TValue>` | Compares values when sorting. |
| `Culture` | `CultureInfo` | `null` | No | `-` | `DataGridTextColumn<TItem, TValue>` | Culture used to format values; null uses the current culture. |
| `DisplayIndex` | `int?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Initial zero-based column position. |
| `Header` | `string` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Header text; also the accessible name of the column. |
| `HeaderTemplate` | `RenderFragment<DataGridColumnBase<TItem>>` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Custom header content; Header stays the accessible name. |
| `HorizontalContentAlignment` | `HorizontalAlignment` | `HorizontalAlignment.Left` | No | `-` | `DataGridColumnBase<TItem>` | Left, Center, Right, or Stretch. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsFiltered` | `bool` | `false` | No | `-` | `DataGridColumnBase<TItem>` | Shows a filter indicator in the header. |
| `IsHierarchyColumn` | `bool` | `false` | No | `-` | `DataGridColumnBase<TItem>` | Draws the hierarchy indent and expand button in this column. |
| `IsVisible` | `bool` | `true` | No | `-` | `DataGridColumnBase<TItem>` | Hides the column without removing it. |
| `MinWidth` | `string` | `"60px"` | No | `-` | `DataGridColumnBase<TItem>` | Narrowest width, by layout or by resizing. |
| `PlaceholderTemplate` | `RenderFragment<PlaceholderContext>` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Cell content while a virtualized row loads. |
| `ShowCellToolTip` | `bool` | `false` | No | `-` | `DataGridColumnBase<TItem>` | Shows each cell's text as a tooltip. |
| `SortDirection` | `ListSortDirection?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Initial sort; such columns form the default sort in declaration order. |
| `SortMemberPath` | `string` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Property path used to sort when the column has no other sort. |
| `StringFormat` | `string` | `null` | No | `-` | `DataGridTextColumn<TItem, TValue>` | Format such as C2 or {0:N0} kg, as WPF StringFormat. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TextWrapping` | `TextWrapping?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | NoWrap or Wrap for cell text. |
| `Width` | `string` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Column width in WPF DataGridLength form: *, 2*, Auto, pixels such as 120, or a CSS length; null uses the grid ColumnWidth. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Context` | `DataGridContext<TItem>` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Supplied by the parent DataGrid; never set it. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<DataGrid TItem="Employee" ItemsSource="employees">
    <DataGridTextColumn TItem="Employee" TValue="string" Binding="e => e.Name" />
</DataGrid>
```

Configured/composed:

```razor
<DataGridTextColumn TItem="Employee" TValue="decimal" Binding="e => e.Salary" Header="Salary"
                    StringFormat="C0" Width="120" HorizontalContentAlignment="HorizontalAlignment.Right"
                    SortDirection="ListSortDirection.Descending" ShowCellToolTip="true" />
```

## Rendered structure

- Composed component elements observed in the Razor source: `TItem`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CultureInfo`
- `DataGridContext<TItem>`
- `Expression<Func<TItem, TValue>>`
- `HorizontalAlignment`
- `IComparer<TValue>`
- `ListSortDirection?`
- `RenderFragment<DataGridColumnBase<TItem>>`
- `RenderFragment<PlaceholderContext>`
- `TextWrapping?`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `OnParametersSet`.

No EventCallback parameters are exposed.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- No component-scoped ``.razor.css`` file is associated with this component.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [DataGridTextColumn.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTextColumn.razor)
- [DataGridTextColumn.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTextColumn.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Columns render no markup of their own; the DataGrid draws their header (role="columnheader") and cells (role="gridcell") and provides the keyboard behavior. Header is the accessible name of the column and of its options button, so set it even when HeaderTemplate is used.

## Exceptions

- Explicit source throw: `InvalidOperationException($"{nameof(DataGridTextColumn<TItem, TValue>)} requires a {nameof(Binding)}.")`.

## Gotchas and current limitations

- Binding is an expression, Binding="x => x.Name"; TValue must match its type exactly, for example TValue="decimal" for a decimal property.
- Header defaults to the property's [Display(Name)], then [DisplayName], then the property name.
- StringFormat accepts a format such as "C2" or a composite format such as "{0:N0} kg". Enums use their [Display(Name)].
- The column sorts by the bound value (with Comparer when set). A Binding that is not a simple member access still sorts in memory but cannot be described to a server through GetSortDescriptions.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
