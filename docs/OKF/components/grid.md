---
type: Blazor Component
title: "Grid"
description: "A responsive 12-column grid; each GridItem sets how many columns it spans at each breakpoint."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Layout.Grid"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor"
    title: "Grid Razor source"
---

# Grid

A responsive 12-column grid; each GridItem sets how many columns it spans at each breakpoint.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Layout`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Layout.Grid`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Grid` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Spacing` | `string` | `"16px"` | No | `-` | `Grid` | CSS length between rows and columns. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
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
<Grid>
    <GridItem Sm="6">Left</GridItem>
    <GridItem Sm="6">Right</GridItem>
</Grid>
```

Configured/composed:

```razor
<Grid Spacing="24px">
    <GridItem Xs="12" Md="8">Main content</GridItem>
    <GridItem Xs="0" Md="4">Side panel, hidden on phones</GridItem>
</Grid>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `summary`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

No non-scalar supporting types beyond framework primitives.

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Grid.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor)
- [Grid.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/Grid.razor.css)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Layout only: the component renders plain div elements with no role, so reading and Tab order follow the markup order, not the visual order. Spacer is aria-hidden. Do not use Grid spans or hidden breakpoints to reorder or hide content that keyboard and screen-reader users need.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Put GridItem children directly inside Grid; any other child takes a single column.
- Spacing is a CSS length string used for both row and column gaps.
- The grid is CSS grid. Items fill rows from the start; there is no justify or offset option, so leave an empty GridItem to make a gap.
- Breakpoints follow the window width, not the grid's own width: Xs under 600px, Sm 600px, Md 960px, Lg 1280px, Xl 1920px, Xxl 2560px.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
