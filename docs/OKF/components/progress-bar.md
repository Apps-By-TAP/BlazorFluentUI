---
type: Blazor Component
title: "ProgressBar"
description: "A WPF-style progress bar with Value, Minimum, and Maximum, or an indeterminate animation."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.ProgressBar.ProgressBar"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor"
    title: "ProgressBar Razor source"
---

# ProgressBar

A WPF-style progress bar with Value, Minimum, and Maximum, or an indeterminate animation.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.ProgressBar`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.ProgressBar.ProgressBar`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Progress"` | No | `-` | `ProgressBar` | Accessible name used when there is no visible title. |
| `AriaValueText` | `string` | `null` | No | `-` | `ProgressBar` | Spoken value instead of the percentage. |
| `BarHeight` | `int` | `2` | No | `-` | `ProgressBar` | Bar thickness in pixels. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Description` | `string` | `null` | No | `-` | `ProgressBar` | Text under the bar. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsIndeterminate` | `bool` | `false` | No | `-` | `ProgressBar` | Animated bar for work of unknown length; Value is ignored. |
| `Label` | `string` | `null` | No | `-` | `ProgressBar` | Visible label text. |
| `Maximum` | `double` | `100` | No | `-` | `ProgressBar` | End of the Value range. |
| `Minimum` | `double` | `0` | No | `-` | `ProgressBar` | Start of the Value range. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Value` | `double` | `0` | No | `-` | `ProgressBar` | Progress between Minimum and Maximum. |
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
<ProgressBar Label="Uploading" Value="40" />
```

Configured/composed:

```razor
<ProgressBar Label="Uploading files" Value="@done" Minimum="0" Maximum="@total" Description="@($"{done} of {total} files")" AriaValueText="@($"{done} of {total} files")" BarHeight="4" />
```

## Rendered structure

- HTML elements observed in the Razor source: `div`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

No non-scalar supporting types beyond framework primitives.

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [ProgressBar.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor)
- [ProgressBar.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor.cs)
- [ProgressBar.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ProgressBar/ProgressBar.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-BodyDivider`
- `--semanticTextColors-BodySubtext`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The bar is role="progressbar" named by Label (or AriaLabel) and described by Description, with aria-valuemin 0, aria-valuemax 100, aria-valuenow as the percentage, and aria-valuetext when set. Indeterminate bars omit the value. Reduced-motion users get a still bar.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Use the WPF names Value, Minimum, and Maximum; there is no Percent parameter. The value is clamped to the range.
- When IsIndeterminate is true, Value is ignored and aria-valuenow is not set.
- aria-valuenow is the percentage (0-100), not Value; use AriaValueText to say something like "3 of 10 files".
- Label is also the accessible name. Without a Label, set AriaLabel.
- The root uses the fui-progress-bar class so that Bootstrap's .progress-bar styles do not apply.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
