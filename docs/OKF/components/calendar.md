---
type: Blazor Component
title: "Calendar"
description: "A WPF-style date grid with month, year, and decade views, date limits, and blackout dates."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DatePicker.Calendar"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor"
    title: "Calendar Razor source"
---

# Calendar

A WPF-style date grid with month, year, and decade views, date limits, and blackout dates.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DatePicker`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DatePicker.Calendar`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `BlackoutDates` | `IEnumerable<CalendarDateRange>` | `null` | No | `-` | `Calendar` | Days and ranges that cannot be chosen. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Culture` | `CultureInfo` | `null` | No | `-` | `Calendar` | Names and date patterns; null uses CultureInfo.CurrentCulture. Replaces WPF Language. |
| `Disabled` | `bool` | `false` | No | `-` | `Calendar` | Prevents the component action using component logic. |
| `DisplayDate` | `DateTime?` | `null` | No | `@bind-DisplayDate` | `Calendar` | Month the calendar shows; on DatePicker, used when nothing is selected. |
| `DisplayDateChanged` | `EventCallback<DateTime?>` | `default` | No | `-` | `Calendar` | Binding callback paired with DisplayDate; normally supplied by @bind syntax. |
| `DisplayDateEnd` | `DateTime?` | `null` | No | `-` | `Calendar` | Last date that can be chosen (inclusive). |
| `DisplayDateStart` | `DateTime?` | `null` | No | `-` | `Calendar` | First date that can be chosen (inclusive). |
| `DisplayMode` | `CalendarMode` | `CalendarMode.Month` | No | `@bind-DisplayMode` | `Calendar` | Month, year, or decade view. |
| `DisplayModeChanged` | `EventCallback<CalendarMode>` | `default` | No | `-` | `Calendar` | Binding callback paired with DisplayMode; normally supplied by @bind syntax. |
| `FirstDayOfWeek` | `DayOfWeek?` | `null` | No | `-` | `Calendar` | First weekday column; null follows the culture. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsTodayHighlighted` | `bool` | `true` | No | `-` | `Calendar` | Marks today in the grid. |
| `OnDateActivated` | `EventCallback<DateTime>` | `default` | No | `-` | `Calendar` | Invoked when the user chooses a day, even one already selected. |
| `SelectedDate` | `DateTime?` | `null` | No | `@bind-SelectedDate` | `Calendar` | Current WPF-style selected date; null when nothing is selected. |
| `SelectedDateChanged` | `EventCallback<DateTime?>` | `default` | No | `-` | `Calendar` | Binding callback paired with SelectedDate; normally supplied by @bind syntax. |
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
<Calendar @bind-SelectedDate="date" />
```

Configured/composed:

```razor
<Calendar @bind-SelectedDate="date" @bind-DisplayDate="month" @bind-DisplayMode="mode" DisplayDateStart="DateTime.Today" DisplayDateEnd="DateTime.Today.AddMonths(3)" BlackoutDates="booked" FirstDayOfWeek="DayOfWeek.Monday" OnDateActivated="Chosen" />
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `span`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CalendarMode`
- `CultureInfo`
- `DateTime?`
- `DayOfWeek?`
- `EventCallback<CalendarMode>`
- `EventCallback<DateTime?>`
- `EventCallback<DateTime>`
- `IEnumerable<CalendarDateRange>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `DisplayDateChanged` (`EventCallback<DateTime?>`) is invoked with `_focusDate`, `day`.
- `DisplayModeChanged` (`EventCallback<CalendarMode>`) is invoked with `mode`.
- `OnDateActivated` (`EventCallback<DateTime>`) is invoked with `day`.
- `SelectedDateChanged` (`EventCallback<DateTime?>`) is invoked with `day`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/Calendar.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/Calendar.js`.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [Calendar.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor)
- [Calendar.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor.cs)
- [Calendar.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DatePicker/Calendar.razor.css)

## Styling and theme tokens

- `--palette-ThemeLighter`
- `--palette-ThemePrimary`
- `--semanticColors-DisabledBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-ListItemBackgroundHovered`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuDivider`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-PrimaryButtonText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Days, months, and years are native buttons inside a role="grid" with a roving tabindex, full-date labels, aria-selected, aria-current on today, and aria-disabled on blocked dates. Keys: arrows move by one cell; Home and End go to the start and end of the month, year, or decade; Page Up and Page Down change the period (Shift changes the year in the month view); Ctrl+Up zooms out and Ctrl+Down zooms in; Enter or Space chooses.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind SelectedDate, not Value. It is a DateTime? and the component emits dates with no time.
- Days outside DisplayDateStart/DisplayDateEnd are shown disabled; WPF hides them.
- A SelectedDate set from code that is out of range or blacked out is shown as is; it is never rewritten and nothing throws.
- Parameter changes drive the view only when the passed value changes, so a one-way DisplayDate or DisplayMode does not undo user navigation.
- OnDateActivated also fires when the user chooses the day that is already selected.
- The grid is Gregorian only. Cultures that default to another calendar are switched to their Gregorian calendar.
- Previous/next button labels are English only.
- Today is the clock of the process running the component, which is the server on Blazor Server.
- There is no multiple selection, week numbers, or Today button.
- C# that imports both System.Globalization and this namespace must qualify the name Calendar.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
