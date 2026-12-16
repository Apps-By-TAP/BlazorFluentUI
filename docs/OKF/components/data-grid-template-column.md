---
type: Blazor Component
title: "DataGridTemplateColumn<TItem>"
description: "A DataGrid column whose cells are any Razor content, as WPF's DataGridTemplateColumn."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTemplateColumn.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridTemplateColumn`1"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTemplateColumn.razor"
generic_parameters: ["TItem"]
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTemplateColumn.razor"
    title: "DataGridTemplateColumn Razor source"
---

# DataGridTemplateColumn<TItem>

A DataGrid column whose cells are any Razor content, as WPF's DataGridTemplateColumn.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DataGrid`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridTemplateColumn<TItem>`
- Base type: `DataGridColumnBase<TItem>`
- Intended level: consumer-facing component.

### Generic type parameters

- `TItem`

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `CanUserReorder` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserReorderColumns for this column. |
| `CanUserResize` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserResizeColumns for this column. |
| `CanUserSort` | `bool?` | `null` | No | `-` | `DataGridColumnBase<TItem>` | Overrides CanUserSortColumns for this column. |
| `CellTemplate` | `RenderFragment<TItem>` | `null` | Yes | `-` | `DataGridTemplateColumn<TItem>` | Content of each cell, given the row item. |
| `CellText` | `Func<TItem, string>` | `null` | No | `-` | `DataGridTemplateColumn<TItem>` | Text of a cell for tooltips. |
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
| `SortBy` | `DataGridSort<TItem>` | `null` | No | `-` | `DataGridTemplateColumn<TItem>` | How the column sorts, built with DataGridSort. |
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
<DataGridTemplateColumn TItem="Employee" Header="Actions">
    <CellTemplate><button @onclick="() => Edit(context)">Edit</button></CellTemplate>
</DataGridTemplateColumn>
```

Configured/composed:

```razor
<DataGridTemplateColumn TItem="Employee" Header="Team" SortBy="byTeam" CellText="e => e.Team" Width="2*">
    <CellTemplate><span class="badge">@context.Team</span></CellTemplate>
</DataGridTemplateColumn>

@code {
    DataGridSort<Employee> byTeam = DataGridSort<Employee>.ByAscending(e => e.Team).ThenAscending(e => e.Name);
}
```

## Rendered structure

- Composed component elements observed in the Razor source: `TItem`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `DataGridContext<TItem>`
- `DataGridSort<TItem>`
- `Func<TItem, string>`
- `HorizontalAlignment`
- `ListSortDirection?`
- `RenderFragment<DataGridColumnBase<TItem>>`
- `RenderFragment<PlaceholderContext>`
- `RenderFragment<TItem>`
- `TextWrapping?`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

No lifecycle method is overridden in this component's Razor/code-behind files; normal ComponentBase parameter assignment and rendering apply.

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

- [DataGridTemplateColumn.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTemplateColumn.razor)
- [DataGridTemplateColumn.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataGrid/DataGridTemplateColumn.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Columns render no markup of their own; the DataGrid draws their header (role="columnheader") and cells (role="gridcell") and provides the keyboard behavior. Header is the accessible name of the column and of its options button, so set it even when HeaderTemplate is used.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Without SortBy or SortMemberPath the column cannot sort.
- Controls in a cell also select the row when clicked; stop propagation in the template if that is unwanted.
- Set CellText to give ShowCellToolTip text.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
