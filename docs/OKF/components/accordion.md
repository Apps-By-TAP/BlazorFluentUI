---
type: Blazor Component
title: "Accordion"
description: "A group of Expanders where opening one closes the others, with a bindable SelectedIndex and an option to keep several open."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Accordion.Accordion"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor"
    title: "Accordion Razor source"
---

# Accordion

A group of Expanders where opening one closes the others, with a bindable SelectedIndex and an option to keep several open.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Accordion`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Accordion.Accordion`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AllowCollapseAll` | `bool` | `true` | No | `-` | `Accordion` | When false, the last open Expander stays open when clicked. |
| `AllowMultipleOpen` | `bool` | `false` | No | `-` | `Accordion` | Lets several Expanders stay open. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Accordion` | The Expanders, in order. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `SelectedIndex` | `int` | `-1` | No | `@bind-SelectedIndex` | `Accordion` | Index of the open Expander, or -1. |
| `SelectedIndexChanged` | `EventCallback<int>` | `default` | No | `-` | `Accordion` | Binding callback paired with SelectedIndex; normally supplied by @bind syntax. |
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
<Accordion>
    <Expander><Header>Shipping</Header><ChildContent><p>Two working days.</p></ChildContent></Expander>
    <Expander><Header>Returns</Header><ChildContent><p>Within 30 days.</p></ChildContent></Expander>
</Accordion>
```

Configured/composed:

```razor
<Accordion @bind-SelectedIndex="openSection" AllowMultipleOpen="false" AllowCollapseAll="false" ClassName="faq">
    <Expander><Header>Shipping</Header><ChildContent><p>Two working days.</p></ChildContent></Expander>
    <Expander @bind-IsOpen="returnsOpen"><Header>Returns</Header><ChildContent><p>Within 30 days.</p></ChildContent></Expander>
</Accordion>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`.
- Composed component elements observed in the Razor source: `CascadingValue`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<int>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `OnAfterRenderAsync`, `OnParametersSetAsync`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.

- `SelectedIndexChanged` (`EventCallback<int>`) is invoked with `selected`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Accordion.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor)
- [Accordion.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor.cs)
- [Accordion.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Accordion/Accordion.razor.css)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The Accordion adds a plain div and no roles; keyboard and screen-reader behavior are those of its Expanders, whose headers are clickable markup without keyboard or aria-expanded support.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Children must be Expanders; their order sets their index. Expanders added or removed later take the index of their position in the order they registered.
- Inside an Accordion an Expanders header click is decided by the Accordion; the Expanders IsOpen and IsOpenChanged still work and are raised for every Expander the Accordion opens or closes.
- SelectedIndex is -1 when nothing is open. With AllowMultipleOpen it is the Expander opened last, or the first open one.
- Setting SelectedIndex from code opens that Expander; in single mode it also closes the others, and -1 closes all.
- AllowCollapseAll false keeps the last open Expander open when it is clicked; it does not open one at first, so also set SelectedIndex.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
