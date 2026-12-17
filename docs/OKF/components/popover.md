---
type: Blazor Component
title: "Popover"
description: "A surface with a header and body that opens next to its trigger on click and can hold interactive content."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Popover.Popover"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor"
    title: "Popover Razor source"
---

# Popover

A surface with a header and body that opens next to its trigger on click and can hold interactive content.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Popover`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Popover.Popover`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `null` | No | `-` | `Popover` | Accessible name of the surface when there is no Header. |
| `Body` | `RenderFragment` | `null` | No | `-` | `Popover` | Content of the surface; may be interactive. |
| `CanLightDismiss` | `bool` | `true` | No | `-` | `Popover` | Allows backdrop/outside-click dismissal. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Popover` | The trigger; a click toggles the popover. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Disabled` | `bool` | `false` | No | `-` | `Popover` | Ignores trigger clicks and closes an open popover. |
| `Header` | `RenderFragment` | `null` | No | `-` | `Popover` | Heading of the surface; also its accessible name. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `Popover` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `Popover` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `OnClose` | `EventCallback` | `default` | No | `-` | `Popover` | Invoked after the popover closes. |
| `OnOpen` | `EventCallback` | `default` | No | `-` | `Popover` | Invoked after the popover opens. |
| `Placement` | `TooltipPlacement` | `TooltipPlacement.Bottom` | No | `-` | `Popover` | Preferred side of the trigger; flips when there is no room. |
| `ShowBeak` | `bool` | `true` | No | `-` | `Popover` | Draws an arrow pointing at the trigger. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TrapFocus` | `bool` | `false` | No | `-` | `Popover` | Moves focus inside on open and keeps Tab inside. |
| `Width` | `string` | `null` | No | `-` | `Popover` | CSS width of the surface; by default it fits its content up to 360px. |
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
<Popover>
    <ChildContent><DefaultButton Text="Details" /></ChildContent>
    <Header>Order 10482</Header>
    <Body>Shipped on 12 December.</Body>
</Popover>
```

Configured/composed:

```razor
<Popover @bind-IsOpen="settingsOpen" Placement="TooltipPlacement.Right" Width="280px" TrapFocus="true" CanLightDismiss="false" OnClose="SaveSettings">
    <ChildContent><DefaultButton Text="Settings" /></ChildContent>
    <Header>Notifications</Header>
    <Body>
        <Toggle @bind-IsChecked="emailOn" />
        <DefaultButton Text="Done" IsPrimary="true" OnClick="() => settingsOpen = false" />
    </Body>
</Popover>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `span`.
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
- `OnClose` is declared as `EventCallback`; no direct InvokeAsync call is observable in this component's source files. A wrapper/base implementation may invoke it, or the current API may be inert.
- `OnOpen` is declared as `EventCallback`; no direct InvokeAsync call is observable in this component's source files. A wrapper/base implementation may invoke it, or the current API may be inert.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/Popover.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/Popover.js`.
- ``js/Popover.js`` places the surface with fixed positioning, flips it when there is no room, follows scrolling, sets aria-expanded on the trigger, and reports pointer presses outside for light dismiss. With TrapFocus, the shared ``js/Overlay.js`` module is imported through the internal ``OverlayInterop`` helper.

Source files:

- [Popover.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor)
- [Popover.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor.cs)
- [Popover.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Popover/Popover.razor.css)

## Styling and theme tokens

- `--semanticColors-FocusBorder`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuDivider`
- `--semanticTextColors-BodyText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The first focusable element in the trigger gets aria-haspopup="dialog", aria-expanded and aria-controls. The surface is role="dialog" labelled by the Header (or AriaLabel). Escape closes the newest open popover and returns focus to the trigger. The trigger needs a focusable element (the library's div-based buttons are not) to be opened from the keyboard. With TrapFocus, focus moves into the surface and Tab stays inside until it closes. Without TrapFocus, Tab from the trigger reaches the surface next, because it follows the trigger in the markup.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- ChildContent is the trigger; clicking it toggles the popover. The trigger is wrapped in inline-block elements. aria-haspopup and aria-expanded go on the first focusable element in it; the library's div-based buttons are not focusable, so use a native button or focusable element when keyboard users must open the popover.
- Placement reuses the Tooltip TooltipPlacement enum and defaults to Bottom.
- Escape closes the newest open popover, one at a time when they are nested, and returns focus to the trigger. It acts when focus is in the popover, on its trigger, or on the page body (as after clicking one of the library's div-based buttons), and not when focus is elsewhere. While it is open, keydown events from inside it do not reach parent components, so Escape does not also close a surrounding Dialog.
- CanLightDismiss (true by default) closes it on a pointer press outside; with it false only the trigger, Escape or IsOpen close it.
- Focus stays on the trigger when it opens unless TrapFocus is true; then focus moves inside and Tab stays inside until it closes.
- The surface uses fixed positioning, so ancestors with overflow hidden do not clip it, but an ancestor with a CSS transform does move it.
- IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen to keep the parent in step.
- OnOpen and OnClose run for every change, including one made through IsOpen.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
