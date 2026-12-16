---
type: Blazor Component
title: "ToastHost"
description: "Shows the toast notifications raised through IToastService, with configurable position, timeouts, progress bar, queueing, and icons."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Toast.ToastHost"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor"
    title: "ToastHost Razor source"
---

# ToastHost

Shows the toast notifications raised through IToastService, with configurable position, timeouts, progress bar, queueing, and icons.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Toast`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Toast.ToastHost`
- Base type: `ComponentBase`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Notifications"` | No | `-` | `ToastHost` | Accessible name used when there is no visible title. |
| `CloseButtonAriaLabel` | `string` | `"Close"` | No | `-` | `ToastHost` | Accessible name of the close button. |
| `CloseButtonContent` | `RenderFragment` | `null` | No | `-` | `ToastHost` | Replaces the close button icon. |
| `CustomClass` | `string` | `null` | No | `-` | `ToastHost` | Extra CSS classes for custom component toasts. |
| `DisableTimeout` | `bool` | `false` | No | `-` | `ToastHost` | Toasts stay until closed. |
| `ErrorClass` | `string` | `null` | No | `-` | `ToastHost` | Extra CSS classes for error toasts. |
| `ErrorIcon` | `RenderFragment` | `null` | No | `-` | `ToastHost` | Replaces the error icon. |
| `ExtendedTimeout` | `int` | `0` | No | `-` | `ToastHost` | Seconds left after hover ends; 0 resumes the remaining time. |
| `InfoClass` | `string` | `null` | No | `-` | `ToastHost` | Extra CSS classes for info toasts. |
| `InfoIcon` | `RenderFragment` | `null` | No | `-` | `ToastHost` | Replaces the info icon. |
| `MaxToastCount` | `int` | `5` | No | `-` | `ToastHost` | Most toasts on screen; later ones wait in a queue. |
| `NewestOnTop` | `bool` | `true` | No | `-` | `ToastHost` | Shows new toasts first in their stack. |
| `PauseProgressOnHover` | `bool` | `false` | No | `-` | `ToastHost` | Pauses the countdown on hover or focus. |
| `Position` | `ToastPosition` | `ToastPosition.TopRight` | No | `-` | `ToastHost` | Where toasts stack unless a toast sets its own position. |
| `RemoveToastsOnNavigation` | `bool` | `false` | No | `-` | `ToastHost` | Clears toasts and the queue when the location changes. |
| `ShowCloseButton` | `bool` | `true` | No | `-` | `ToastHost` | Shows an X button in the header. |
| `ShowIcon` | `bool` | `true` | No | `-` | `ToastHost` | Shows the search or level icon. |
| `ShowProgressBar` | `bool` | `false` | No | `-` | `ToastHost` | Shows a countdown bar. |
| `SuccessClass` | `string` | `null` | No | `-` | `ToastHost` | Extra CSS classes for success toasts. |
| `SuccessIcon` | `RenderFragment` | `null` | No | `-` | `ToastHost` | Replaces the success icon. |
| `Timeout` | `int` | `5` | No | `-` | `ToastHost` | Seconds before a toast closes. |
| `WarningClass` | `string` | `null` | No | `-` | `ToastHost` | Extra CSS classes for warning toasts. |
| `WarningIcon` | `RenderFragment` | `null` | No | `-` | `ToastHost` | Replaces the warning icon. |
| `Width` | `string` | `"360px"` | No | `-` | `ToastHost` | CSS width value. |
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
@* MainLayout.razor, after builder.Services.AddScoped<IToastService, ToastService>(); *@
<ToastHost />
```

Configured/composed:

```razor
<ToastHost Position="ToastPosition.BottomRight"
           Timeout="8"
           MaxToastCount="3"
           ShowProgressBar="true"
           PauseProgressOnHover="true"
           ExtendedTimeout="2"
           RemoveToastsOnNavigation="true"
           ErrorClass="my-error-toast" />

@inject IToastService ToastService

@code {
    void Saved() => ToastService.ShowSuccess("Saved.");

    void Failed() => ToastService.ShowError("Upload failed.", settings =>
    {
        settings.Title = "Error";
        settings.DisableTimeout = true;
        settings.Position = ToastPosition.TopCenter;
    });
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `span`.
- Composed component elements observed in the Razor source: `CascadingValue`, `DynamicComponent`, `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `ToastPosition`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnInitialized`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

No EventCallback parameters are exposed.

## Rendering, services, and assets

Injected services:

- `IToastService`
- `NavigationManager`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [ToastHost.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor)
- [ToastHost.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor.cs)
- [ToastHost.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Toast/ToastHost.razor.css)

## Styling and theme tokens

- `--palette-NeutralSecondary`
- `--palette-ThemePrimary`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-FocusBorder`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuDivider`
- `--semanticColors-WarningHighlight`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ButtonText`
- `--semanticTextColors-ErrorText`
- `--semanticTextColors-SuccessText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Each position stack is a polite live region named by AriaLabel; Error toasts use role="alert". Toasts never take focus. Close buttons are native buttons. With PauseProgressOnHover, focus inside a toast pauses it like hovering does.

## Exceptions

- Explicit source throw: `InvalidOperationException("ToastHost needs the library's ToastService registered as IToastService.")`.

## Gotchas and current limitations

- Register IToastService before rendering ToastHost, for example builder.Services.AddScoped<IToastService, ToastService>(), and render one ToastHost, usually in the main layout. Only the first ToastHost shows toasts.
- Toasts shown before a ToastHost exists wait (up to 50) and appear when it renders; no exception is thrown.
- The host parameters are defaults. A toast's ToastSettings override them, except MaxToastCount, RemoveToastsOnNavigation, NewestOnTop, Width, the level classes, and CloseButtonContent.
- Timeout and ExtendedTimeout are in seconds, as in Blazored.Toast.
- MaxToastCount defaults to 5; later toasts wait in a queue, which ClearQueue empties.
- PauseProgressOnHover also pauses while keyboard focus is inside the toast.
- OnClick closes the toast before it runs. Plain toasts with OnClick get role="button" and Enter; custom component toasts do not, so give them their own buttons.
- A custom component closes itself through a cascading ToastInstance; ToastParameters names must match its parameters.
- Only Error toasts use role="alert"; the others are announced through the stack's polite live region.
- Toast classes start with fui-toast so that Bootstrap's .toast styles do not apply.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
