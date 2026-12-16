---
type: Blazor Component
title: "DataGridCheckBoxColumn<TItem>"
description: "A read-only DataGrid column that shows a bound bool as a check box."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridCheckBoxColumn.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridCheckBoxColumn`1"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridCheckBoxColumn.razor"
generic_parameters: ["TItem"]
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridCheckBoxColumn.razor"
    title: "DataGridCheckBoxColumn Razor source"
---

# DataGridCheckBoxColumn<TItem>

A read-only DataGrid column that shows a bound bool as a check box.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DataGrid`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridCheckBoxColumn<TItem>`
- Base type: `DataGridColumnBase<TItem>`
- Intended level: consumer-facing component.

### Generic type parameters

- `TItem`

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Binding` | `Expression<Func<TItem, bool>>` | `null` | Yes | `-` | `DataGridCheckBoxColumn<TItem>` | The bound value as an expression, such as x => x.Name. |
| `CanUserReorder` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserReorderColumns for this column. |
| `CanUserResize` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserResizeColumns for this column. |
| `CanUserSort` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserSortColumns for this column. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ColumnOptions` | `RenderFragment` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Content, such as a filter, opened from the column menu. |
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
<DataGridCheckBoxColumn TItem="Employee" Binding="e => e.IsRemote" />
```

Configured/composed:

```razor
<DataGridCheckBoxColumn TItem="Employee" Binding="e => e.IsRemote" Header="Remote" Width="90" CanUserSort="false" />
```

## Rendered structure

- Composed component elements observed in the Razor source: `TItem`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `DataGridContext<TItem>`
- `Expression<Func<TItem, bool>>`
- `HorizontalAlignment`
- `ListSortDirection?`
- `RenderFragment<DataGridColumnBase<TItem>>`
- `RenderFragment<PlaceholderContext>`
- `TextWrapping?`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `OnInitialized`, `OnParametersSet`.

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

- [DataGridCheckBoxColumn.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridCheckBoxColumn.razor)
- [DataGridCheckBoxColumn.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridCheckBoxColumn.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Columns render no markup of their own; the DataGrid draws their header (role="columnheader") and cells (role="gridcell") and provides the keyboard behavior. Header is the accessible name of the column and of its options button, so set it even when HeaderTemplate is used.

## Exceptions

- Explicit source throw: `InvalidOperationException($"{nameof(DataGridCheckBoxColumn<TItem>)} requires a {nameof(Binding)}.")`.

## Gotchas and current limitations

- Read-only; the check box cannot be clicked. Use a DataGridTemplateColumn for editing.
- Content is centered unless HorizontalContentAlignment is set to something other than Left.
- Binding must be a bool property; nullable bool needs a DataGridTextColumn or template column.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
