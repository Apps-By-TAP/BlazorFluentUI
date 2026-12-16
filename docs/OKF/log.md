# OKF Update Log

## 2026-12-16

* **Update**: `ContextualMenu` now takes `ChildContent` and opens at the pointer on right-click (or Shift+F10 / Menu key).
* **Creation**: Added the `Tooltip`, `MessageBar`, `Panel`, `ContextualMenu`, `Dialog`, and `DialogHost` components and their pages, bringing component coverage to 49 compiled Razor components.
* **Supporting types**: Added `TooltipPlacement`, `MessageBarType`, `PanelSize`, `PanelPosition`, `ContextualMenuItem`, `ContextualMenuItemType`, `ContextualMenuPlacement`, `DialogOptions`, `DialogRequest`, `IDialogService`, and `DialogService`.
* **Setup guidance**: Documented the optional `IDialogService` registration and `DialogHost`, and the new `ContextualMenu.js`, `Overlay.js`, and `Tooltip.js` modules.

## 2026-12-09

* **Creation**: Added the `DatePicker` and `Calendar` components (`SelectedDate`, date limits, `BlackoutDates`, month/year/decade views) and their pages, bringing component coverage to 43 compiled Razor components.
* **Supporting types**: Added `CalendarDateRange`, `CalendarMode`, `DatePickerFormat`, `DatePickerDateValidationErrorEventArgs`, and `DatePickerDateValidationErrorReason`.
* **Setup guidance**: Documented that the host must load its own `{AssemblyName}.styles.css` bundle for component styles.

## 2026-08-14

* **Update**: Added source-verified documentation for `SubmitButton`, bringing component coverage to 41 compiled Razor components.
* **Creation**: Established the OKF v0.2 bundle and dedicated source-linked pages for all 40 Razor components.
* **Verification**: Added compiled-assembly contract, example, link, public-type, and theme-token validation.
* **Breaking change**: Released the corrected public-name baseline as 0.1.0; see the [migration guide](references/migration-0.1.0.md).
* **Theme correction**: Corrected invalid token prefixes and the built-in `GreenLight` value, and documented all 141 runtime variables.
