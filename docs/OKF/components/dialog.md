---
type: Blazor Component
title: "Dialog"
description: "A modal window with a title, message, content, and action buttons, with focus trapping and Escape to close."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Dialog.Dialog"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor"
    title: "Dialog Razor source"
---

# Dialog

A modal window with a title, message, content, and action buttons, with focus trapping and Escape to close.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Dialog`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Dialog.Dialog`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Dialog"` | No | `-` | `Dialog` | Accessible name used when there is no visible title. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Dialog` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `CloseButtonAriaLabel` | `string` | `"Close"` | No | `-` | `Dialog` | Accessible name of the close button. |
| `Footer` | `RenderFragment` | `null` | No | `-` | `Dialog` | Content pinned under the body, usually action buttons. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsAlert` | `bool` | `false` | No | `-` | `Dialog` | Uses role="alertdialog". |
| `IsBlocking` | `bool` | `false` | No | `-` | `Dialog` | Blocks the page behind; see behavior below for what else it controls. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `Dialog` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `Dialog` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `MaxWidth` | `string` | `"340px"` | No | `-` | `Dialog` | CSS max-width of the dialog. |
| `MinWidth` | `string` | `"288px"` | No | `-` | `Dialog` | CSS minimum width. |
| `OnDismiss` | `EventCallback` | `default` | No | `-` | `Dialog` | Invoked when the user closes the component. |
| `ShowCloseButton` | `bool` | `false` | No | `-` | `Dialog` | Shows an X button in the header. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `SubText` | `string` | `null` | No | `-` | `Dialog` | Message under the title. |
| `Title` | `string` | `null` | No | `-` | `Dialog` | Dialog title text. |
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
<Dialog @bind-IsOpen="open" Title="Discard draft?" SubText="Your changes will be lost.">
    <Footer>
        <SubmitButton Text="Discard" IsPrimary="true" OnClick="Discard" />
        <SubmitButton Text="Cancel" OnClick="() => open = false" />
    </Footer>
</Dialog>
```

Configured/composed:

```razor
<Dialog @bind-IsOpen="open"
        Title="Rename file"
        SubText="Choose a new name."
        IsBlocking="true"
        ShowCloseButton="true"
        MaxWidth="480px"
        OnDismiss="Cancelled">
    <ChildContent>
        <TextField Label="Name" @bind-Value="name" />
    </ChildContent>
    <Footer>
        <SubmitButton Text="Rename" IsPrimary="true" OnClick="Rename" />
    </Footer>
</Dialog>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `h2`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.
- The shared ``js/Overlay.js`` module is imported through the internal ``OverlayInterop`` helper for focus trapping, focus restoration, and page scroll locking.

Source files:

- [Dialog.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor)
- [Dialog.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor.cs)
- [Dialog.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/Dialog.razor.css)

## Styling and theme tokens

- `--palette-BlackTranslucent40`
- `--semanticColors-BodyBackground`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-FocusBorder`
- `--semanticColors-MenuDivider`
- `--semanticColors-ScrollbarThumb`
- `--semanticColors-ScrollbarTrack`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ButtonText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The dialog is role="dialog" (or role="alertdialog" with IsAlert) with aria-modal, labelled by Title and described by SubText. Opening moves focus into it, Tab stays inside, Escape closes it, and closing returns focus to the element that had it. DialogHost buttons are native buttons.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind IsOpen, not ShowWindow; Dialog is separate from Modal and does not change it.
- Escape always closes the dialog. IsBlocking only stops a click outside from closing it.
- OnDismiss runs only when the user closes the dialog (Escape, the close button, a click outside); setting IsOpen to false from code does not run it.
- Footer content is yours: use native buttons (SubmitButton or button elements) so they work from the keyboard. The div-based DefaultButton cannot be reached with Tab.
- Focus moves to the first element with an autofocus attribute, else the first focusable element, else the dialog itself, and returns to the previously focused element on close.
- Page scrolling is locked while any Dialog or blocking Panel is open.
- IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
