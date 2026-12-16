---
type: Blazor Component
title: "DatePicker"
description: "A WPF-style date input: a text box with a drop-down Calendar, bindable SelectedDate, and EditForm validation."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DatePicker.DatePicker"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor"
    title: "DatePicker Razor source"
---

# DatePicker

A WPF-style date input: a text box with a drop-down Calendar, bindable SelectedDate, and EditForm validation.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DatePicker`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DatePicker.DatePicker`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `BlackoutDates` | `IEnumerable<CalendarDateRange>` | `null` | No | `-` | `DatePicker` | Days and ranges that cannot be chosen. |
| `CalendarClosed` | `EventCallback` | `default` | No | `-` | `DatePicker` | Invoked after the popup closes. |
| `CalendarOpened` | `EventCallback` | `default` | No | `-` | `DatePicker` | Invoked after the popup opens. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Culture` | `CultureInfo` | `null` | No | `-` | `DatePicker` | Names and date patterns; null uses CultureInfo.CurrentCulture. Replaces WPF Language. |
| `DateValidationError` | `EventCallback<DatePickerDateValidationErrorEventArgs>` | `default` | No | `-` | `DatePicker` | Invoked when typed text is refused. |
| `Disabled` | `bool` | `false` | No | `-` | `DatePicker` | Prevents the component action using component logic. |
| `DisplayDate` | `DateTime?` | `null` | No | `@bind-DisplayDate` | `DatePicker` | Month the calendar shows; on DatePicker, used when nothing is selected. |
| `DisplayDateChanged` | `EventCallback<DateTime?>` | `default` | No | `-` | `DatePicker` | Binding callback paired with DisplayDate; normally supplied by @bind syntax. |
| `DisplayDateEnd` | `DateTime?` | `null` | No | `-` | `DatePicker` | Last date that can be chosen (inclusive). |
| `DisplayDateStart` | `DateTime?` | `null` | No | `-` | `DatePicker` | First date that can be chosen (inclusive). |
| `FirstDayOfWeek` | `DayOfWeek?` | `null` | No | `-` | `DatePicker` | First weekday column; null follows the culture. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsDropDownOpen` | `bool` | `false` | No | `@bind-IsDropDownOpen` | `DatePicker` | Current calendar popup state. |
| `IsDropDownOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `DatePicker` | Binding callback paired with IsDropDownOpen; normally supplied by @bind syntax. |
| `IsTodayHighlighted` | `bool` | `true` | No | `-` | `DatePicker` | Marks today in the grid. |
| `Label` | `string` | `null` | No | `-` | `DatePicker` | Visible label text. |
| `PlaceHolder` | `string` | `"Select a date"` | No | `-` | `DatePicker` | Input placeholder text; spelling is part of the public API. |
| `SelectedDate` | `DateTime?` | `null` | No | `@bind-SelectedDate` | `DatePicker` | Current WPF-style selected date; null when nothing is selected. |
| `SelectedDateChanged` | `EventCallback<DateTime?>` | `default` | No | `-` | `DatePicker` | Binding callback paired with SelectedDate; normally supplied by @bind syntax. |
| `SelectedDateExpression` | `Expression<Func<DateTime?>>` | `null` | No | `-` | `DatePicker` | Supplied by @bind-SelectedDate; identifies the field for EditContext validation. |
| `SelectedDateFormat` | `DatePickerFormat` | `DatePickerFormat.Long` | No | `-` | `DatePicker` | Long or short culture date pattern. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Width` | `string` | `"300px"` | No | `-` | `DatePicker` | CSS width value. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `EditContext` | `EditContext` | `null` | No | `-` | `DatePicker` | Supplied by an enclosing EditForm. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<DatePicker Label="Start date" @bind-SelectedDate="startDate" />
```

Configured/composed:

```razor
<EditForm Model="@model">
    <DataAnnotationsValidator />
    <DatePicker Label="Delivery date"
                SelectedDateFormat="DatePickerFormat.Short"
                DisplayDateStart="DateTime.Today"
                BlackoutDates="holidays"
                Culture="culture"
                DateValidationError="ShowDateError"
                @bind-SelectedDate="model.DeliveryDate" />
    <ValidationMessage For="@(() => model.DeliveryDate)" />
</EditForm>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `input`.
- Composed component elements observed in the Razor source: `Calendar`, `Icon`, `Label`, `LightDismiss`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CultureInfo`
- `DatePickerFormat`
- `DateTime?`
- `DayOfWeek?`
- `EditContext`
- `EventCallback<bool>`
- `EventCallback<DatePickerDateValidationErrorEventArgs>`
- `EventCallback<DateTime?>`
- `Expression<Func<DateTime?>>`
- `IEnumerable<CalendarDateRange>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `CalendarClosed` (`EventCallback`) is invoked with `no payload`.
- `CalendarOpened` (`EventCallback`) is invoked with `no payload`.
- `DateValidationError` (`EventCallback<DatePickerDateValidationErrorEventArgs>`) is invoked with `args`.
- `DisplayDateChanged` (`EventCallback<DateTime?>`) is invoked with `date`.
- `IsDropDownOpenChanged` (`EventCallback<bool>`) is invoked with `open`.
- `SelectedDateChanged` (`EventCallback<DateTime?>`) is invoked with `value`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/DatePicker.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/DatePicker.js`.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [DatePicker.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor)
- [DatePicker.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor.cs)
- [DatePicker.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/DatePicker.razor.css)

## Styling and theme tokens

- `--semanticColors-DisabledBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBackground`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticColors-InputFocusBorderAlt`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-ErrorText`
- `--semanticTextColors-InputPlaceholderText`
- `--semanticTextColors-InputText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The text box is labelled by Label (or PlaceHolder) and sets aria-invalid when its field has validation messages. The calendar button exposes aria-expanded. The popup is a role="dialog" that takes focus and keeps Tab inside it. Alt+Down or F4 opens it; Escape or choosing a date closes it and returns focus to the text box. Keys inside the popup are those of Calendar.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind SelectedDate, not Value. It is a DateTime? and is null until a date is chosen.
- Typed text is read when the input changes (Enter or leaving the box). Invalid, out-of-range, or blacked-out text is reverted and raises DateValidationError; it does not add an EditContext validation message.
- Clearing the box sets SelectedDate to null.
- A SelectedDate set from code that is out of range or blacked out is shown as is; it is never rewritten and nothing throws.
- SelectedDateFormat defaults to Long.
- The grid is Gregorian only, and the built-in button and dialog labels are English only.
- Culture formatting on the server needs request localization or an explicit Culture value.
- The popup is absolutely positioned, so an ancestor with overflow hidden or auto can clip it.
- Scrolling the wheel over the backdrop closes the popup.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
