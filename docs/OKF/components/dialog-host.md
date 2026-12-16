---
type: Blazor Component
title: "DialogHost"
description: "Renders the confirm and alert dialogs requested through IDialogService; place one in the main layout."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Dialog.DialogHost"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor"
    title: "DialogHost Razor source"
---

# DialogHost

Renders the confirm and alert dialogs requested through IDialogService; place one in the main layout.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Dialog`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Dialog.DialogHost`
- Base type: `ComponentBase`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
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
@* MainLayout.razor, after builder.Services.AddScoped<IDialogService, DialogService>(); *@
<DialogHost />
```

Configured/composed:

```razor
@inject IDialogService DialogService

<SubmitButton Text="Delete" OnClick="DeleteAsync" />

@code {
    async Task DeleteAsync()
    {
        bool confirmed = await DialogService.ShowAsync(new DialogOptions
        {
            Title = "Delete item?",
            Message = "This cannot be undone.",
            ConfirmText = "Delete",
            CancelText = "Keep",
            FocusCancel = true
        });
    }
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`.
- Composed component elements observed in the Razor source: `Dialog`, `Footer`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

No non-scalar supporting types beyond framework primitives.

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnInitialized`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

No EventCallback parameters are exposed.

## Rendering, services, and assets

Injected services:

- `IDialogService`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [DialogHost.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor)
- [DialogHost.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Dialog/DialogHost.razor.css)

## Styling and theme tokens

- `--semanticColors-ButtonBackground`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-ButtonBorder`
- `--semanticColors-FocusBorder`
- `--semanticColors-PrimaryButtonBackground`
- `--semanticColors-PrimaryButtonBackgroundHovered`
- `--semanticColors-PrimaryButtonBackgroundPressed`
- `--semanticColors-PrimaryButtonBorder`
- `--semanticTextColors-ButtonText`
- `--semanticTextColors-ButtonTextHovered`
- `--semanticTextColors-ButtonTextPressed`
- `--semanticTextColors-PrimaryButtonText`
- `--semanticTextColors-PrimaryButtonTextHovered`
- `--semanticTextColors-PrimaryButtonTextPressed`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The dialog is role="dialog" (or role="alertdialog" with IsAlert) with aria-modal, labelled by Title and described by SubText. Opening moves focus into it, Tab stays inside, Escape closes it, and closing returns focus to the element that had it. DialogHost buttons are native buttons.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Register IDialogService before rendering DialogHost, for example builder.Services.AddScoped<IDialogService, DialogService>(). Use scoped on Blazor Server so each circuit has its own dialogs.
- IDialogService.ShowAsync, ConfirmAsync, and AlertAsync throw InvalidOperationException when no DialogHost is rendered.
- When the last DialogHost is removed, dialogs still open complete with false.
- Dialogs stack: each new request is shown above the earlier ones, and each completes on its own.
- Escape and a click outside (when DialogOptions.IsBlocking is false) complete the dialog with false. IsBlocking defaults to true for service dialogs.
- AlertAsync shows only the confirm button and uses role="alertdialog".
- Button labels default to English OK and Cancel.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
