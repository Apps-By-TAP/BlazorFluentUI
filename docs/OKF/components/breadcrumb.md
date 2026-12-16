---
type: Blazor Component
title: "Breadcrumb"
description: "A path of links to the current page that folds its middle steps into a menu when they do not fit."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Breadcrumb.Breadcrumb"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor"
    title: "Breadcrumb Razor source"
---

# Breadcrumb

A path of links to the current page that folds its middle steps into a menu when they do not fit.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Breadcrumb`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Breadcrumb.Breadcrumb`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Breadcrumb"` | No | `-` | `Breadcrumb` | Accessible name used when there is no visible title. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Items` | `List<BreadcrumbItem>` | `null` | No | `-` | `Breadcrumb` | The path, root first; the last item is the current page. |
| `MaxDisplayedItems` | `int` | `0` | No | `-` | `Breadcrumb` | Most steps shown; 0 shows as many as fit. |
| `OnItemClick` | `EventCallback<BreadcrumbItem>` | `default` | No | `-` | `Breadcrumb` | Invoked after a command item is chosen and the menu has closed. |
| `OverflowAriaLabel` | `string` | `"More links"` | No | `-` | `Breadcrumb` | Accessible name of the overflow button and menu. |
| `OverflowIndex` | `int` | `0` | No | `-` | `Breadcrumb` | Steps kept before the overflow menu. |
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
<Breadcrumb Items="path" />
```

Configured/composed:

```razor
<Breadcrumb Items="path"
            MaxDisplayedItems="4"
            OverflowIndex="1"
            AriaLabel="Folder path"
            OnItemClick="Navigate" />

@code {
    List<BreadcrumbItem> path = new()
    {
        new() { Text = "Home", Href = "/" },
        new() { Text = "Projects", Key = "projects" },
        new() { Text = "Report" }
    };

    void Navigate(BreadcrumbItem item) { }
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `li`, `nav`, `ol`, `span`.
- Composed component elements observed in the Razor source: `ContextualMenu`, `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<BreadcrumbItem>`
- `List<BreadcrumbItem>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnInitialized`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `OnItemClick` (`EventCallback<BreadcrumbItem>`) is invoked with `item`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The shared ``js/Overflow.js`` module is imported through the internal ``OverflowInterop`` helper to measure how many items fit.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [Breadcrumb.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor)
- [Breadcrumb.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor.cs)
- [Breadcrumb.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Breadcrumb/Breadcrumb.razor.css)

## Styling and theme tokens

- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-FocusBorder`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ButtonTextHovered`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The path is a nav landmark (AriaLabel) with an ordered list. The last step has aria-current="page". The overflow button is a native button with aria-haspopup and aria-expanded that opens a ContextualMenu.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Items is a List<BreadcrumbItem>; steps cannot be declared as markup.
- The last item is always marked aria-current="page" and is never folded.
- Steps with Href render as links; steps without Href render as buttons when the item or the Breadcrumb has a click handler, and as plain text otherwise.
- OnItemClick also runs for link steps, before the browser follows the link.
- Steps before OverflowIndex are never folded, even when they do not fit, unless MaxDisplayedItems is smaller.
- Width is measured in the browser with a hidden copy of the steps; prerendered HTML shows every step until the page is interactive.
- Each step is cut off with an ellipsis after 240px, except the current one; the full text is in its title.
- The root uses the fui-breadcrumb class so that Bootstrap's .breadcrumb styles do not apply.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
