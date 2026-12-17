---
type: Blazor Component
title: "GridItem"
description: "One cell of a Grid, spanning 1-12 columns per breakpoint (Xs, Sm, Md, Lg, Xl, Xxl)."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Layout.GridItem"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor"
    title: "GridItem Razor source"
---

# GridItem

One cell of a Grid, spanning 1-12 columns per breakpoint (Xs, Sm, Md, Lg, Xl, Xxl).

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Layout`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Layout.GridItem`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `GridItem` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Lg` | `int?` | `null` | No | `-` | `GridItem` | Columns from 1280px; unset inherits Md. |
| `Md` | `int?` | `null` | No | `-` | `GridItem` | Columns from 960px; unset inherits Sm. |
| `Sm` | `int?` | `null` | No | `-` | `GridItem` | Columns from 600px; unset inherits Xs. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Xl` | `int?` | `null` | No | `-` | `GridItem` | Columns from 1920px; unset inherits Lg. |
| `Xs` | `int?` | `null` | No | `-` | `GridItem` | Columns (1-12) at every width; 0 hides. Defaults to 12. |
| `Xxl` | `int?` | `null` | No | `-` | `GridItem` | Columns from 2560px; unset inherits Xl. |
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
    <GridItem Md="4">One third from 960px</GridItem>
</Grid>
```

Configured/composed:

```razor
<Grid>
    <GridItem Xs="12" Sm="6" Lg="3" Xxl="2" ClassName="card">Card</GridItem>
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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [GridItem.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor)
- [GridItem.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Layout/GridItem.razor.css)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Layout only: the component renders plain div elements with no role, so reading and Tab order follow the markup order, not the visual order. Spacer is aria-hidden. Do not use Grid spans or hidden breakpoints to reorder or hide content that keyboard and screen-reader users need.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- An unset breakpoint inherits the next smaller one, and Xs defaults to 12, so Md="6" alone means full width under 960px and half from 960px.
- Values above 12 are treated as 12. 0 or less hides the item (display: none) at that breakpoint and up, until a larger breakpoint sets a span.
- Use it inside Grid; outside a grid the spans have no effect.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
