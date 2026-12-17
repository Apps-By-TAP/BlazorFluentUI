---
type: Blazor Component
title: "Divider"
description: "A horizontal or vertical line that separates content, with an optional label in the line."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Divider.Divider"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor"
    title: "Divider Razor source"
---

# Divider

A horizontal or vertical line that separates content, with an optional label in the line.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Divider`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Divider.Divider`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Appearance` | `DividerAppearance` | `DividerAppearance.Default` | No | `-` | `Divider` | Line color: Default, Subtle, Brand or Strong. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Divider` | Optional label shown in the line. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ContentAlignment` | `HorizontalAlignment` | `HorizontalAlignment.Center` | No | `-` | `Divider` | Label position: Left, Center or Right. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Inset` | `bool` | `false` | No | `-` | `Divider` | Indents the line from both ends. |
| `Orientation` | `GroupDirection` | `GroupDirection.Horizontal` | No | `-` | `Divider` | Horizontal (default) or Vertical line. |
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
<Divider />
```

Configured/composed:

```razor
<Divider ContentAlignment="HorizontalAlignment.Left" Appearance="DividerAppearance.Brand" Inset="true">Billing</Divider>
<Divider Orientation="GroupDirection.Vertical" />
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `span`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `DividerAppearance`
- `GroupDirection`
- `HorizontalAlignment`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Divider.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor)
- [Divider.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor.cs)
- [Divider.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Divider/Divider.razor.css)

## Styling and theme tokens

- `--palette-NeutralQuaternaryAlt`
- `--palette-NeutralSecondary`
- `--palette-ThemePrimary`
- `--semanticColors-BodyDivider`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The divider is role="separator" with aria-orientation. Its label is read as the separators content.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- ContentAlignment reuses the DataGrid HorizontalAlignment enum: Left, Center or Right; Stretch is treated as Center.
- A vertical Divider stretches to the height of a flex parent; in a block parent give it a height through Style.
- Without ChildContent the line fills the whole length and ContentAlignment has no effect.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
