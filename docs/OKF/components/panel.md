---
type: Blazor Component
title: "Panel"
description: "A sheet that slides in from the right or left edge of the window, with a header, a scrolling body, and a pinned footer."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Panel.Panel"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor"
    title: "Panel Razor source"
---

# Panel

A sheet that slides in from the right or left edge of the window, with a header, a scrolling body, and a pinned footer.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Panel`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Panel.Panel`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Panel"` | No | `-` | `Panel` | Accessible name used when there is no visible title. |
| `CanLightDismiss` | `bool` | `true` | No | `-` | `Panel` | Allows backdrop/outside-click dismissal. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Panel` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `CloseButtonAriaLabel` | `string` | `"Close"` | No | `-` | `Panel` | Accessible name of the close button. |
| `Footer` | `RenderFragment` | `null` | No | `-` | `Panel` | Content pinned under the body, usually action buttons. |
| `Header` | `RenderFragment` | `null` | No | `-` | `Panel` | Header text or named header fragment, according to the declared type. |
| `HeaderText` | `string` | `null` | No | `-` | `Panel` | Header text; Header wins when both are set. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsBlocking` | `bool` | `true` | No | `-` | `Panel` | Blocks the page behind; see behavior below for what else it controls. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `Panel` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `Panel` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `OnDismiss` | `EventCallback` | `default` | No | `-` | `Panel` | Invoked when the user closes the component. |
| `PanelSize` | `PanelSize` | `PanelSize.Small` | No | `-` | `Panel` | Small, Medium, Large, ExtraLarge, or Custom. |
| `Position` | `PanelPosition` | `PanelPosition.Right` | No | `-` | `Panel` | Window edge the panel slides in from. |
| `ShowCloseButton` | `bool` | `true` | No | `-` | `Panel` | Shows an X button in the header. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Width` | `string` | `"340px"` | No | `-` | `Panel` | CSS width used when PanelSize is Custom. |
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
<Panel @bind-IsOpen="open" HeaderText="Filters"><p>Filter options</p></Panel>
```

Configured/composed:

```razor
<Panel @bind-IsOpen="open"
       HeaderText="Edit profile"
       PanelSize="PanelSize.Custom"
       Width="480px"
       Position="PanelPosition.Left"
       IsBlocking="false"
       CanLightDismiss="false"
       OnDismiss="Closed">
    <ChildContent>
        <TextField Label="Display name" @bind-Value="name" />
    </ChildContent>
    <Footer>
        <SubmitButton Text="Save" IsPrimary="true" OnClick="Save" />
    </Footer>
</Panel>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`
- `PanelPosition`
- `PanelSize`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnInitialized`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `IsOpenChanged` (`EventCallback<bool>`) is invoked with `false`.
- `OnDismiss` (`EventCallback`) is invoked with `no payload`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.
- The shared ``js/Overlay.js`` module is imported through the internal ``OverlayInterop`` helper for focus trapping, focus restoration, and page scroll locking.

Source files:

- [Panel.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor)
- [Panel.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor.cs)
- [Panel.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Panel/Panel.razor.css)

## Styling and theme tokens

- `--palette-BlackTranslucent40`
- `--semanticColors-BodyBackground`
- `--semanticColors-BodyDivider`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-FocusBorder`
- `--semanticColors-MenuDivider`
- `--semanticColors-ScrollbarThumb`
- `--semanticColors-ScrollbarTrack`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ButtonText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The panel is a role="dialog" labelled by its header (or AriaLabel), with aria-modal when IsBlocking. Opening moves focus into it; a blocking panel keeps Tab inside; Escape closes it; closing returns focus to the element that had it. The close button is a native button.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Header wins over HeaderText when both are set.
- Width is used only when PanelSize is Custom; the panel is never wider than the window.
- Escape always closes the panel. CanLightDismiss controls clicks outside; IsBlocking controls the dimmed layer, the page scroll lock, and the Tab trap.
- With IsBlocking false and CanLightDismiss true, a transparent layer still covers the page so that an outside click can close the panel.
- OnDismiss runs only when the user closes the panel; setting IsOpen to false from code does not run it.
- There is no closing animation; the panel is removed at once.
- IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
