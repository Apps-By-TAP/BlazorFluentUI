---
type: Blazor Component
title: "Stack"
description: "Lays its children out in a row or a column with even spacing and alignment, as WPF's StackPanel."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Layout.Stack"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor"
    title: "Stack Razor source"
---

# Stack

Lays its children out in a row or a column with even spacing and alignment, as WPF's StackPanel.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Layout`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Layout.Stack`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Stack` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Height` | `string` | `null` | No | `-` | `Stack` | Height value; consult the exact type for pixels versus CSS text. |
| `HorizontalAlignment` | `HorizontalAlignment` | `HorizontalAlignment.Stretch` | No | `-` | `Stack` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Orientation` | `GroupDirection` | `GroupDirection.Vertical` | No | `-` | `Stack` | Vertical (default) or Horizontal stacking direction. |
| `Spacing` | `string` | `"8px"` | No | `-` | `Stack` | CSS length between children. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `VerticalAlignment` | `VerticalAlignment` | `VerticalAlignment.Stretch` | No | `-` | `Stack` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `Width` | `string` | `null` | No | `-` | `Stack` | CSS width value. |
| `Wrap` | `bool` | `false` | No | `-` | `Stack` | Moves children that do not fit onto another line. |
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
<Stack>
    <TextField Label="First name" />
    <TextField Label="Last name" />
</Stack>
```

Configured/composed:

```razor
<Stack Orientation="GroupDirection.Horizontal" Spacing="12px" HorizontalAlignment="HorizontalAlignment.Right" VerticalAlignment="VerticalAlignment.Center" Wrap="true" Width="100%">
    <DefaultButton Text="Cancel" />
    <DefaultButton Text="Save" IsPrimary="true" />
</Stack>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `GroupDirection`
- `HorizontalAlignment`
- `VerticalAlignment`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Stack.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor)
- [Stack.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor.cs)
- [Stack.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Stack.razor.css)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Layout only: the component renders plain div elements with no role, so reading and Tab order follow the markup order, not the visual order. Spacer is aria-hidden. Do not use Grid spans or hidden breakpoints to reorder or hide content that keyboard and screen-reader users need.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Orientation is a GroupDirection (Vertical or Horizontal) and defaults to Vertical, as WPF's StackPanel.
- HorizontalAlignment is the DataGrid namespace's enum (Left, Center, Right, Stretch); add @using AppsByTAP.BlazorFluentUI.Components.DataGrid or qualify it. VerticalAlignment is Layout.VerticalAlignment.
- Both alignments default to Stretch. Along the stacking direction Stretch behaves as the start, because flexbox cannot stretch a gap.
- Spacing is a CSS length string such as "8px" or "1rem", not a number.
- Children are not wrapped in extra elements; give a child its own width or flex style to size it.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
