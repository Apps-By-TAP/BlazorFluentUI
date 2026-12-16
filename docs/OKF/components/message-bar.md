---
type: Blazor Component
title: "MessageBar"
description: "A banner for information, success, warning, and error messages, with optional actions and a dismiss button."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.MessageBar.MessageBar"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor"
    title: "MessageBar Razor source"
---

# MessageBar

A banner for information, success, warning, and error messages, with optional actions and a dismiss button.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.MessageBar`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.MessageBar.MessageBar`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Actions` | `RenderFragment` | `null` | No | `-` | `MessageBar` | Buttons or links shown with the message. |
| `CanDismiss` | `bool` | `false` | No | `-` | `MessageBar` | Shows a close button. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `MessageBar` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `DismissButtonAriaLabel` | `string` | `"Close"` | No | `-` | `MessageBar` | Accessible name of the close button. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsMultiline` | `bool` | `true` | No | `-` | `MessageBar` | Wrap text and put actions below it; false keeps one line. |
| `IsOpen` | `bool` | `true` | No | `@bind-IsOpen` | `MessageBar` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `MessageBar` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `MessageBarType` | `MessageBarType` | `MessageBarType.Info` | No | `-` | `MessageBar` | Info, Error, Blocked, SevereWarning, Success, or Warning. |
| `OnDismiss` | `EventCallback` | `default` | No | `-` | `MessageBar` | Invoked when the user closes the component. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Truncated` | `bool` | `false` | No | `-` | `MessageBar` | On one line, cut the text off and add an expand button. |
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
<MessageBar MessageBarType="MessageBarType.Success">Your changes were saved.</MessageBar>
```

Configured/composed:

```razor
<MessageBar MessageBarType="MessageBarType.Error"
            IsMultiline="false"
            Truncated="true"
            CanDismiss="true"
            @bind-IsOpen="showError"
            OnDismiss="ErrorDismissed">
    <ChildContent>The server could not be reached.</ChildContent>
    <Actions>
        <SubmitButton Text="Retry" OnClick="RetryAsync" />
    </Actions>
</MessageBar>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `circle`, `div`, `path`, `span`, `svg`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`
- `MessageBarType`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

No lifecycle method is overridden in this component's Razor/code-behind files; normal ComponentBase parameter assignment and rendering apply.

- `IsOpenChanged` (`EventCallback<bool>`) is invoked with `false`.
- `OnDismiss` (`EventCallback`) is invoked with `no payload`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [MessageBar.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor)
- [MessageBar.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor.cs)
- [MessageBar.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/MessageBar/MessageBar.razor.css)

## Styling and theme tokens

- `--palette-NeutralLighter`
- `--palette-NeutralSecondary`
- `--palette-Orange`
- `--semanticColors-BlockingBackground`
- `--semanticColors-BodyBackground`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-ErrorBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-SuccessBackground`
- `--semanticColors-WarningBackground`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ErrorText`
- `--semanticTextColors-SuccessText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The text is a live region: role="alert" with aria-live="assertive" for Error, Blocked, and SevereWarning; role="status" with aria-live="polite" otherwise. The icon is hidden from screen readers. The dismiss and expand controls are native buttons with accessible names, and the expand button sets aria-expanded.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- The message is ChildContent; there is no Text parameter.
- IsMultiline defaults to true. Truncated only has an effect when IsMultiline is false.
- Dismissing sets IsOpen to false and then runs IsOpenChanged and OnDismiss. With a one-way IsOpen the bar stays hidden until the passed value changes.
- The close button only shows when CanDismiss is true.
- Error, Blocked, and SevereWarning use role="alert"; the others use role="status". A live region rendered together with its text may not be announced by every screen reader; render the bar first and change its content to be sure.
- The type icons are inline SVG, not IconTypes glyphs. The dismiss and expand buttons do use the Fabric icon font.
- Button labels (See more, See less) are English; DismissButtonAriaLabel can be changed.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
