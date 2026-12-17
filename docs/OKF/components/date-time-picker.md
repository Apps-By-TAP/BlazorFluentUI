---
type: Blazor Component
title: "DateTimePicker"
description: "A DatePicker and a TimePicker side by side bound to one DateTime? SelectedDateTime, with DefaultTime for a date chosen without a time."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DatePicker.DateTimePicker"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor"
    title: "DateTimePicker Razor source"
---

# DateTimePicker

A DatePicker and a TimePicker side by side bound to one DateTime? SelectedDateTime, with DefaultTime for a date chosen without a time.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DatePicker`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DatePicker.DateTimePicker`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `BlackoutDates` | `IEnumerable<CalendarDateRange>` | `null` | No | `-` | `DateTimePicker` | Days and ranges that cannot be chosen. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Culture` | `CultureInfo` | `null` | No | `-` | `DateTimePicker` | Names and date patterns; null uses CultureInfo.CurrentCulture. Replaces WPF Language. |
| `DatePlaceHolder` | `string` | `"Select a date"` | No | `-` | `DateTimePicker` | Placeholder and accessible name of the date box. |
| `DateValidationError` | `EventCallback<DatePickerDateValidationErrorEventArgs>` | `default` | No | `-` | `DateTimePicker` | Passed to the inner DatePicker. |
| `DefaultTime` | `TimeSpan` | `default` | No | `-` | `DateTimePicker` | Time used when a date is chosen without one. |
| `Disabled` | `bool` | `false` | No | `-` | `DateTimePicker` | Prevents the component action using component logic. |
| `DisplayDateEnd` | `DateTime?` | `null` | No | `-` | `DateTimePicker` | Last date that can be chosen (inclusive). |
| `DisplayDateStart` | `DateTime?` | `null` | No | `-` | `DateTimePicker` | First date that can be chosen (inclusive). |
| `FirstDayOfWeek` | `DayOfWeek?` | `null` | No | `-` | `DateTimePicker` | First weekday column; null follows the culture. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Label` | `string` | `null` | No | `-` | `DateTimePicker` | Visible label text. |
| `MaxTime` | `TimeSpan?` | `null` | No | `-` | `DateTimePicker` | Latest time on any day (inclusive). |
| `MinTime` | `TimeSpan?` | `null` | No | `-` | `DateTimePicker` | Earliest time on any day (inclusive). |
| `MinuteIncrement` | `int` | `15` | No | `-` | `DateTimePicker` | Minutes between the times in the list. |
| `SelectedDateFormat` | `DatePickerFormat` | `DatePickerFormat.Short` | No | `-` | `DateTimePicker` | How the date box writes the date; defaults to Short. |
| `SelectedDateTime` | `DateTime?` | `null` | No | `@bind-SelectedDateTime` | `DateTimePicker` | Chosen date and time; null until a date is chosen. |
| `SelectedDateTimeChanged` | `EventCallback<DateTime?>` | `default` | No | `-` | `DateTimePicker` | Binding callback paired with SelectedDateTime; normally supplied by @bind syntax. |
| `SelectedDateTimeExpression` | `Expression<Func<DateTime?>>` | `null` | No | `-` | `DateTimePicker` | Field expression for EditForm validation; supplied by @bind-SelectedDateTime. |
| `SelectedTimeFormat` | `TimePickerFormat` | `TimePickerFormat.Short` | No | `-` | `DateTimePicker` | How the time box writes the time. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TimePlaceHolder` | `string` | `"Select a time"` | No | `-` | `DateTimePicker` | Placeholder and accessible name of the time box. |
| `TimeValidationError` | `EventCallback<TimePickerTimeValidationErrorEventArgs>` | `default` | No | `-` | `DateTimePicker` | Passed to the inner TimePicker. |
| `Width` | `string` | `"360px"` | No | `-` | `DateTimePicker` | CSS width of both boxes together. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `EditContext` | `EditContext` | `null` | No | `-` | `DateTimePicker` | Supplied by an enclosing EditForm. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<DateTimePicker Label="Appointment" @bind-SelectedDateTime="appointment" />
```

Configured/composed:

```razor
<DateTimePicker Label="Delivery window"
                DefaultTime="new TimeSpan(9, 0, 0)"
                DisplayDateStart="DateTime.Today"
                BlackoutDates="holidays"
                MinTime="new TimeSpan(8, 0, 0)"
                MaxTime="new TimeSpan(18, 0, 0)"
                MinuteIncrement="30"
                Width="420px"
                @bind-SelectedDateTime="model.DeliverAt" />
```

## Rendered structure

- HTML elements observed in the Razor source: `div`.
- Composed component elements observed in the Razor source: `DatePicker`, `Label`, `TimePicker`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CultureInfo`
- `DatePickerFormat`
- `DateTime?`
- `DayOfWeek?`
- `EditContext`
- `EventCallback<DatePickerDateValidationErrorEventArgs>`
- `EventCallback<DateTime?>`
- `EventCallback<TimePickerTimeValidationErrorEventArgs>`
- `Expression<Func<DateTime?>>`
- `IEnumerable<CalendarDateRange>`
- `TimePickerFormat`
- `TimeSpan`
- `TimeSpan?`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `DateValidationError` is declared as `EventCallback<DatePickerDateValidationErrorEventArgs>`; no direct InvokeAsync call is observable in this component's source files. A wrapper/base implementation may invoke it, or the current API may be inert.
- `SelectedDateTimeChanged` (`EventCallback<DateTime?>`) is invoked with `value`.
- `TimeValidationError` is declared as `EventCallback<TimePickerTimeValidationErrorEventArgs>`; no direct InvokeAsync call is observable in this component's source files. A wrapper/base implementation may invoke it, or the current API may be inert.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [DateTimePicker.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor)
- [DateTimePicker.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor.cs)
- [DateTimePicker.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DateTimePicker.razor.css)

## Styling and theme tokens

- `--semanticTextColors-ErrorText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The root is a role="group" labelled by Label. The date box and the time box keep the DatePicker and TimePicker keyboard and ARIA behavior; without their own labels they are named by DatePlaceHolder and TimePlaceHolder.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind SelectedDateTime. It is null until a date is chosen.
- Choosing a date keeps the time already shown, or uses DefaultTime (midnight unless set) and shows it in the time box.
- A time chosen before a date waits; SelectedDateTime stays null until a date is chosen.
- Clearing the date sets SelectedDateTime to null but keeps the time box. Clearing the time of a chosen date puts DefaultTime back.
- The DateTimeKind of the bound value is kept when the date or time changes; a value that starts as null gets Unspecified.
- DisplayDateStart and DisplayDateEnd limit the date only, and MinTime and MaxTime limit the time on every day; there is no combined minimum such as "not before now".
- SelectedDateFormat defaults to Short here, not Long as on DatePicker.
- Validation styling for SelectedDateTimeExpression is shown on both boxes; the inner pickers have no expression of their own.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
