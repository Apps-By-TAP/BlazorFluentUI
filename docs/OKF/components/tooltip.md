---
type: Blazor Component
title: "Tooltip"
description: "A short description shown next to its child content on hover or keyboard focus."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Tooltip.Tooltip"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor"
    title: "Tooltip Razor source"
---

# Tooltip

A short description shown next to its child content on hover or keyboard focus.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Tooltip`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Tooltip.Tooltip`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Tooltip` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Content` | `string` | `null` | No | `-` | `Tooltip` | Tooltip text. |
| `ContentTemplate` | `RenderFragment` | `null` | No | `-` | `Tooltip` | Rich content; takes precedence over Content. |
| `Disabled` | `bool` | `false` | No | `-` | `Tooltip` | Prevents the component action using component logic. |
| `HideDelay` | `int` | `150` | No | `-` | `Tooltip` | Milliseconds before closing. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `Tooltip` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `Tooltip` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `MaxWidth` | `string` | `"364px"` | No | `-` | `Tooltip` | CSS max-width value. |
| `Placement` | `TooltipPlacement` | `TooltipPlacement.Top` | No | `-` | `Tooltip` | Preferred side or alignment; flips to stay in the window. |
| `ShowDelay` | `int` | `300` | No | `-` | `Tooltip` | Milliseconds before opening. |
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
<Tooltip Content="Save your changes"><SubmitButton Text="Save" /></Tooltip>
```

Configured/composed:

```razor
<Tooltip Placement="TooltipPlacement.Bottom" ShowDelay="0" HideDelay="500" MaxWidth="240px" @bind-IsOpen="helpOpen">
    <ChildContent>
        <IconButton Icon="IconTypes.Settings" ID="settings-button" OnClick="OpenSettings" />
    </ChildContent>
    <ContentTemplate>
        <strong>Settings</strong><br />Theme, language, and notifications.
    </ContentTemplate>
</Tooltip>
```

## Rendered structure

- HTML elements observed in the Razor source: `span`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`
- `TooltipPlacement`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnParametersSetAsync`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `IsOpenChanged` (`EventCallback<bool>`) is invoked with `show`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/Tooltip.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/Tooltip.js`.

Source files:

- [Tooltip.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor)
- [Tooltip.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor.cs)
- [Tooltip.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Tooltip/Tooltip.razor.css)

## Styling and theme tokens

- `--semanticColors-MenuBackground`
- `--semanticColors-MenuDivider`
- `--semanticTextColors-BodyText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The bubble has role="tooltip" and the wrapper span points to it with aria-describedby while it is shown. It opens on hover and on keyboard focus inside the wrapper, stays open while the pointer is over the bubble, and Escape hides it.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Tooltip wraps its ChildContent in an inline-block span; set Style or ClassName to change that wrapper.
- aria-describedby is set on the wrapper span, not on the focusable child inside it, so some screen readers do not read the tooltip with the child. Give icon-only controls their own accessible name.
- ContentTemplate wins over Content. With neither, the tooltip never shows.
- The bubble uses fixed positioning, so ancestors with overflow hidden do not clip it; it follows the host when the page scrolls.
- Touch devices get no tooltip, because there is no hover and tapping does not focus most elements.
- Escape hides the tooltip; the keydown still reaches parent components, so Escape in a Dialog also closes the dialog.
- IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen to keep the parent in step.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
