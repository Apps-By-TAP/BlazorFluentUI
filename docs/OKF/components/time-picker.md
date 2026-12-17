---
type: Blazor Component
title: "TimePicker"
description: "A time-of-day input: a text box that reads typed times such as 2pm or 14:30 and a drop-down list of times, with a bindable TimeSpan? SelectedTime and EditForm validation."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePicker"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor"
    title: "TimePicker Razor source"
---

# TimePicker

A time-of-day input: a text box that reads typed times such as 2pm or 14:30 and a drop-down list of times, with a bindable TimeSpan? SelectedTime and EditForm validation.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DatePicker`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePicker`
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
| `ClockButtonAriaLabel` | `string` | `"Choose time"` | No | `-` | `TimePicker` | Accessible name of the clock button. |
| `Culture` | `CultureInfo` | `null` | No | `-` | `TimePicker` | Culture for reading and writing times; null uses the current culture. |
| `Disabled` | `bool` | `false` | No | `-` | `TimePicker` | Prevents the component action using component logic. |
| `DropDownClosed` | `EventCallback` | `default` | No | `-` | `TimePicker` | Invoked after the list closes. |
| `DropDownOpened` | `EventCallback` | `default` | No | `-` | `TimePicker` | Invoked after the list opens. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsDropDownOpen` | `bool` | `false` | No | `@bind-IsDropDownOpen` | `TimePicker` | Whether the list of times is open. |
| `IsDropDownOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `TimePicker` | Binding callback paired with IsDropDownOpen; normally supplied by @bind syntax. |
| `Label` | `string` | `null` | No | `-` | `TimePicker` | Visible label text. |
| `MaxTime` | `TimeSpan?` | `null` | No | `-` | `TimePicker` | Latest time that can be chosen (inclusive). |
| `MinTime` | `TimeSpan?` | `null` | No | `-` | `TimePicker` | Earliest time that can be chosen (inclusive). |
| `MinuteIncrement` | `int` | `15` | No | `-` | `TimePicker` | Minutes between the times in the list. |
| `PlaceHolder` | `string` | `"Select a time"` | No | `-` | `TimePicker` | Input placeholder text; spelling is part of the public API. |
| `SelectedTime` | `TimeSpan?` | `null` | No | `@bind-SelectedTime` | `TimePicker` | Chosen time of day; null when empty. |
| `SelectedTimeChanged` | `EventCallback<TimeSpan?>` | `default` | No | `-` | `TimePicker` | Binding callback paired with SelectedTime; normally supplied by @bind syntax. |
| `SelectedTimeExpression` | `Expression<Func<TimeSpan?>>` | `null` | No | `-` | `TimePicker` | Field expression for EditForm validation; supplied by @bind-SelectedTime. |
| `SelectedTimeFormat` | `TimePickerFormat` | `TimePickerFormat.Short` | No | `-` | `TimePicker` | Short (hours and minutes) or Long (with seconds), in the culture's pattern. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TimeValidationError` | `EventCallback<TimePickerTimeValidationErrorEventArgs>` | `default` | No | `-` | `TimePicker` | Invoked with the text and reason when typed text is rejected. |
| `Width` | `string` | `"160px"` | No | `-` | `TimePicker` | CSS width value. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `EditContext` | `EditContext` | `null` | No | `-` | `TimePicker` | Supplied by an enclosing EditForm. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<TimePicker Label="Start time" @bind-SelectedTime="startTime" />
```

Configured/composed:

```razor
<EditForm Model="@model">
    <DataAnnotationsValidator />
    <TimePicker Label="Meeting"
                MinTime="new TimeSpan(9, 0, 0)"
                MaxTime="new TimeSpan(17, 0, 0)"
                MinuteIncrement="30"
                SelectedTimeFormat="TimePickerFormat.Long"
                Culture="culture"
                TimeValidationError="ShowTimeError"
                @bind-SelectedTime="model.MeetingTime" />
    <ValidationMessage For="@(() => model.MeetingTime)" />
</EditForm>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `input`, `path`, `svg`.
- Composed component elements observed in the Razor source: `Label`, `LightDismiss`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CultureInfo`
- `EditContext`
- `EventCallback<bool>`
- `EventCallback<TimePickerTimeValidationErrorEventArgs>`
- `EventCallback<TimeSpan?>`
- `Expression<Func<TimeSpan?>>`
- `TimePickerFormat`
- `TimeSpan?`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `DropDownClosed` (`EventCallback`) is invoked with `no payload`.
- `DropDownOpened` (`EventCallback`) is invoked with `no payload`.
- `IsDropDownOpenChanged` (`EventCallback<bool>`) is invoked with `open`.
- `SelectedTimeChanged` (`EventCallback<TimeSpan?>`) is invoked with `value`.
- `TimeValidationError` (`EventCallback<TimePickerTimeValidationErrorEventArgs>`) is invoked with `new TimePickerTimeValidationErrorEventArgs(text, reason`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/TimePicker.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/TimePicker.js`.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.
- ``js/TimePicker.js`` keeps the arrow, F4, and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted time into view.

Source files:

- [TimePicker.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor)
- [TimePicker.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor.cs)
- [TimePicker.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/TimePicker.razor.css)

## Styling and theme tokens

- `--semanticColors-DisabledBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBackground`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticColors-InputFocusBorderAlt`
- `--semanticColors-ListItemBackgroundChecked`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuItemBackgroundHovered`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-ErrorText`
- `--semanticTextColors-InputPlaceholderText`
- `--semanticTextColors-InputText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The text box is an ARIA 1.2 combobox labelled by Label (or PlaceHolder), with aria-expanded, aria-controls pointing at a role="listbox", aria-activedescendant for the highlighted option, and aria-invalid when its field has validation messages. Options are role="option" with aria-selected. Keys: Down or Up open the list and move the highlight; Alt+Down or F4 open it; Alt+Up, Escape, and Tab close it; Enter picks the highlighted time; typing moves the highlight to the first time that starts with the text. Focus never leaves the text box. The clock button has ClockButtonAriaLabel as its name and is not a Tab stop.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind SelectedTime, not Value. It is a TimeSpan? time of day (whole days and fractions of a second are dropped) and is null until a time is chosen.
- Typed text is read on Enter, on leaving the box, or on a click outside. Culture formats are tried first, then forms such as 2pm, 2:30 p.m., 1430, and 14:30:15. Invalid or out-of-range text is reverted and raises TimeValidationError; it does not add an EditContext validation message.
- Clearing the box sets SelectedTime to null.
- MinuteIncrement only spaces the drop-down list (lined up from midnight); typed times can be any minute.
- MinTime and MaxTime do not wrap past midnight; a night shift such as 22:00-06:00 cannot be expressed.
- The 12- or 24-hour clock comes from Culture (or the current culture); there is no separate switch. Culture formatting on the server needs request localization or an explicit Culture value.
- A SelectedTime set from code outside MinTime/MaxTime is shown as is; it is never rewritten.
- Focus stays in the text box while the list is open; the clock button is not a Tab stop. Enter with the list open picks the highlighted time and does not submit a surrounding form; with the list closed Enter submits the form after committing the text.
- The popup is absolutely positioned, so an ancestor with overflow hidden or auto can clip it.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
