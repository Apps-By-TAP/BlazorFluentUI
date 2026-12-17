---
type: Blazor Component
title: "Slider"
description: "A WPF-style slider for one whole or decimal value, or a start and end with IsSelectionRangeEnabled, with ticks, snapping, and vertical layout."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Slider.Slider"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor"
    title: "Slider Razor source"
---

# Slider

A WPF-style slider for one whole or decimal value, or a start and end with IsSelectionRangeEnabled, with ticks, snapping, and vertical layout.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Slider`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Slider.Slider`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `DecimalSelectionEnd` | `double` | `0` | No | `@bind-DecimalSelectionEnd` | `Slider` | Upper value of a Decimal range. |
| `DecimalSelectionEndChanged` | `EventCallback<double>` | `default` | No | `-` | `Slider` | Binding callback paired with DecimalSelectionEnd; normally supplied by @bind syntax. |
| `DecimalSelectionStart` | `double` | `0` | No | `@bind-DecimalSelectionStart` | `Slider` | Lower value of a Decimal range. |
| `DecimalSelectionStartChanged` | `EventCallback<double>` | `default` | No | `-` | `Slider` | Binding callback paired with DecimalSelectionStart; normally supplied by @bind syntax. |
| `DecimalValue` | `double` | `0` | No | `@bind-DecimalValue` | `Slider` | Value of a Decimal slider. |
| `DecimalValueChanged` | `EventCallback<double>` | `default` | No | `-` | `Slider` | Binding callback paired with DecimalValue; normally supplied by @bind syntax. |
| `DecimalValueExpression` | `Expression<Func<double>>` | `null` | No | `-` | `Slider` | Field expression for EditForm validation; supplied by @bind-DecimalValue. |
| `Disabled` | `bool` | `false` | No | `-` | `Slider` | Prevents the component action using component logic. |
| `Height` | `string` | `"200px"` | No | `-` | `Slider` | Length of a vertical slider. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IncrementAmount` | `double` | `1` | No | `-` | `Slider` | Step for the arrow keys and dragging; 0 or less uses 1 (Whole) or 0.1 (Decimal). |
| `IsDirectionReversed` | `bool` | `false` | No | `-` | `Slider` | Puts the minimum on the right, or at the top when vertical. |
| `IsSelectionRangeEnabled` | `bool` | `false` | No | `-` | `Slider` | Shows two thumbs bound to the *SelectionStart and *SelectionEnd parameters. |
| `IsSnapToTickEnabled` | `bool` | `false` | No | `-` | `Slider` | Stops the thumb only on tick marks. |
| `Label` | `string` | `null` | No | `-` | `Slider` | Visible label text. |
| `LabelPosition` | `LabelPosition` | `LabelPosition.Above` | No | `-` | `Slider` | Above (default) or Left of the slider. |
| `MaxValue` | `double` | `100` | No | `-` | `Slider` | Highest value. |
| `MinValue` | `double` | `0` | No | `-` | `Slider` | Lowest value. |
| `Orientation` | `GroupDirection` | `GroupDirection.Horizontal` | No | `-` | `Slider` | Horizontal (default) or Vertical. |
| `RoundingPlaces` | `int` | `1` | No | `-` | `Slider` | Decimal places kept by a Decimal slider. |
| `SelectionEndAriaLabel` | `string` | `"end"` | No | `-` | `Slider` | Added to Label to name the end thumb. |
| `SelectionStartAriaLabel` | `string` | `"start"` | No | `-` | `Slider` | Added to Label to name the start thumb. |
| `ShowValue` | `bool` | `false` | No | `-` | `Slider` | Shows the value or range next to the slider. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TickFrequency` | `double` | `1` | No | `-` | `Slider` | Distance between tick marks. |
| `TickPlacement` | `TickPlacement` | `TickPlacement.None` | No | `-` | `Slider` | Where tick marks are drawn; None draws none. |
| `Type` | `SliderType` | `SliderType.Whole` | No | `-` | `Slider` | Selects the component input/behavior mode. |
| `WholeSelectionEnd` | `int` | `0` | No | `@bind-WholeSelectionEnd` | `Slider` | Upper value of a Whole range. |
| `WholeSelectionEndChanged` | `EventCallback<int>` | `default` | No | `-` | `Slider` | Binding callback paired with WholeSelectionEnd; normally supplied by @bind syntax. |
| `WholeSelectionStart` | `int` | `0` | No | `@bind-WholeSelectionStart` | `Slider` | Lower value of a Whole range. |
| `WholeSelectionStartChanged` | `EventCallback<int>` | `default` | No | `-` | `Slider` | Binding callback paired with WholeSelectionStart; normally supplied by @bind syntax. |
| `WholeValue` | `int` | `0` | No | `@bind-WholeValue` | `Slider` | Value of a Whole slider. |
| `WholeValueChanged` | `EventCallback<int>` | `default` | No | `-` | `Slider` | Binding callback paired with WholeValue; normally supplied by @bind syntax. |
| `WholeValueExpression` | `Expression<Func<int>>` | `null` | No | `-` | `Slider` | Field expression for EditForm validation; supplied by @bind-WholeValue. |
| `Width` | `string` | `"300px"` | No | `-` | `Slider` | Length of a horizontal slider. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `EditContext` | `EditContext` | `null` | No | `-` | `Slider` | Supplied by an enclosing EditForm. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<Slider Label="Volume" @bind-WholeValue="volume" />
```

Configured/composed:

```razor
<Slider Label="Price"
        IsSelectionRangeEnabled="true"
        MinValue="0" MaxValue="500" IncrementAmount="10"
        TickFrequency="50" TickPlacement="TickPlacement.BottomRight"
        ShowValue="true" Width="100%"
        @bind-WholeSelectionStart="priceFrom"
        @bind-WholeSelectionEnd="priceTo" />
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `input`, `span`.
- Composed component elements observed in the Razor source: `Label`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EditContext`
- `EventCallback<double>`
- `EventCallback<int>`
- `Expression<Func<double>>`
- `Expression<Func<int>>`
- `GroupDirection`
- `LabelPosition`
- `SliderType`
- `TickPlacement`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `DecimalSelectionEndChanged` (`EventCallback<double>`) is invoked with `DecimalSelectionEnd`.
- `DecimalSelectionStartChanged` (`EventCallback<double>`) is invoked with `DecimalSelectionStart`.
- `DecimalValueChanged` (`EventCallback<double>`) is invoked with `DecimalValue`.
- `WholeSelectionEndChanged` (`EventCallback<int>`) is invoked with `WholeSelectionEnd`.
- `WholeSelectionStartChanged` (`EventCallback<int>`) is invoked with `WholeSelectionStart`.
- `WholeValueChanged` (`EventCallback<int>`) is invoked with `WholeValue`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Slider.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor)
- [Slider.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor.cs)
- [Slider.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Slider/Slider.razor.css)

## Styling and theme tokens

- `--palette-ThemeDarkAlt`
- `--palette-ThemePrimary`
- `--semanticColors-BodyBackground`
- `--semanticColors-DisabledBorder`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ErrorText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Each thumb is a native input type="range", so arrow keys, Home, End, PageUp, PageDown, touch, and screen-reader value announcements come from the browser. A single slider is labelled by Label and sets aria-invalid when its field has validation messages; aria-valuetext carries the culture-formatted value. In range mode the slider is a role="group" labelled by Label and each thumb is named Label plus SelectionStartAriaLabel or SelectionEndAriaLabel (English "start" and "end" by default). Vertical sliders set aria-orientation. The focused thumb shows a FocusBorder outline.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind WholeValue or DecimalValue according to Type, as SpinButton; there is no Value parameter. Range mode binds WholeSelectionStart/WholeSelectionEnd or DecimalSelectionStart/DecimalSelectionEnd instead, after WPF's SelectionStart/SelectionEnd.
- MinValue and MaxValue default to 0 and 100 (WPF's Maximum defaults to 10). They are swapped when given in the wrong order.
- Values change continuously while dragging, on every input event; there is no separate change-on-release event.
- A value set from code is shown clamped and snapped, but the bound value is not rewritten until the user moves the thumb.
- The step is IncrementAmount, or TickFrequency when IsSnapToTickEnabled is true. A Whole slider rounds the step to a whole number of at least 1. The last step stops short of MaxValue when the range is not a multiple of the step.
- In range mode a thumb stops at the other thumb instead of passing it; the two values can be equal.
- Only the thumbs take the pointer; clicking the track does not move a thumb.
- PageUp and PageDown move by the browser's default amount; there is no LargeChange.
- WholeValueExpression/DecimalValueExpression give EditForm validation in single-value mode only.
- TickFrequency defaults to 1, as WPF, but ticks are drawn only when TickPlacement is not None, and not at all when there would be more than 200.
- Vertical layout uses CSS writing-mode on the range input and needs a current browser (Chrome 124, Firefox 120, Safari 17.4 or later).

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
