# OKF Update Log

## 2026-12-17 (Card, Badges, Skeleton, Popover, Divider, Accordion)

* **Creation**: Added `Card`, `Badge`, `CounterBadge`, `PresenceBadge`, `Skeleton`, `Popover`, `Divider`, and `Accordion`, bringing component coverage to 78 compiled Razor components. `Popover` opens a header-and-body surface next to its trigger on click, with light dismiss, Escape, and optional `TrapFocus`. `Accordion` groups existing `Expander`s, binds `SelectedIndex`, and can keep several open with `AllowMultipleOpen`.
* **Update**: `Persona` shows `UserImage` (it was documented but never rendered) and gains `Presence` and `IsOutOfOffice`, which place a `PresenceBadge` on the avatar.
* **Update**: `Expander` takes a cascading `ParentAccordion`. Inside an `Accordion` the Accordion decides what a header click does; on its own an Expander behaves as before.
* **Supporting types**: Added `BadgeAppearance`, `BadgeColor`, `BadgeSize`, `BadgeShape`, `BadgeIconPosition`, `PresenceStatus`, `CardAppearance`, `DividerAppearance`, `SkeletonShape`, and `SkeletonAnimation`. `Popover` reuses `TooltipPlacement`; `Card` and `Divider` reuse `GroupDirection`, and `Divider` reuses the DataGrid `HorizontalAlignment`.
* **Setup guidance**: Documented the `Popover.js` module.

## 2026-12-17 (SpinButton and FitText)

* **Update**: `SpinButton` arrows repeat while held: one step on press, then after 400 ms every 60 ms until the limit or release. The arrows are now driven by pointer events, not `OnClick`.
* **Update**: `FitText` refits whenever its own width changes, through a `ResizeObserver`, so it follows a resizing parent and not only window resizes. `FitText.js` gains `Unregister`, and the component now disposes it.
* **Fix**: The FitText demo's resizable container had a width without a unit and its text kept an inline `font-size`; both are corrected in the demo.

## 2026-12-16 (Editable DropDown)

* **Update**: `DropDown<TItem>` gains an editable mode (`IsEditable`, after WPF's `ComboBox.IsEditable`): typing filters the list (`FilterMode`, `ItemText`), `Text` binds the typed text, `ItemsProvider` searches remotely with `SearchDelay`, `AllowCustomValue` with `CreateNewItem` keeps new values, and with `IsMultiSelect` chosen items show as removable chips (`SelectedItemTemplate`), covering tag and people pickers. Without `IsEditable` the component renders and behaves as before.
* **Supporting types**: Added `DropDownFilterMode`.
* **Setup guidance**: Documented the `DropDown.js` module, loaded only in editable mode.
* **Fix**: Multi-select `DropDown` no longer throws when `SelectedItems` is set before `ItemsSource`, and no longer replaces an initial `SelectedItems` with an empty list on first render.

## 2026-12-16 (TimePicker)

* **Creation**: Added `TimePicker` (a `TimeSpan?` `SelectedTime` with typed entry and a drop-down list of times) and `DateTimePicker` (a `DatePicker` and a `TimePicker` bound to one `DateTime?` `SelectedDateTime`), bringing component coverage to 70 compiled Razor components.
* **Supporting types**: Added `TimePickerFormat`, `TimePickerTimeValidationErrorEventArgs`, and `TimePickerTimeValidationErrorReason`.
* **Setup guidance**: Documented the `TimePicker.js` module.
* **Fix**: `NavItem` with `Href=""` renders a link to the app root instead of a button.

## 2026-12-16 (Nav)

* **Creation**: Added `Nav`, `NavGroup`, and `NavItem`, bringing component coverage to 68 compiled Razor components. Items highlight the current page with Blazor `NavLink` matching, groups open by themselves when they hold it, and `IsCollapsed` shrinks the Nav to an icon rail. The demo sidebar now uses `Nav`.

## 2026-12-16 (Slider)

* **Creation**: Added `Slider`, bringing component coverage to 65 compiled Razor components. It binds `WholeValue` or `DecimalValue` like `SpinButton`, and with `IsSelectionRangeEnabled` binds `WholeSelectionStart`/`WholeSelectionEnd` or `DecimalSelectionStart`/`DecimalSelectionEnd`, after WPF's `Slider`.
* **Supporting types**: Added `SliderType` and `TickPlacement`.

## 2026-12-16 (Layout)

* **Creation**: Added the layout primitives `Stack`, `Spacer`, `Grid`, and `GridItem`, bringing component coverage to 64 compiled Razor components. `Stack` follows WPF's `StackPanel` (`Orientation`, `HorizontalAlignment`, `VerticalAlignment`); `Grid` is a responsive 12-column grid whose items set a span per breakpoint (`Xs`, `Sm`, `Md`, `Lg`, `Xl`, `Xxl`).
* **Supporting types**: Added `VerticalAlignment`. `Stack` reuses `GroupDirection` and the DataGrid `HorizontalAlignment` enum.

## 2026-12-16 (DataGrid)

* **Creation**: Added `DataGrid<TItem>` with the `DataGridTextColumn`, `DataGridTemplateColumn`, `DataGridCheckBoxColumn`, and `DataGridSelectColumn` columns, and `DataPager`, bringing component coverage to 60 compiled Razor components. The grid is adapted from Microsoft Fluent UI Blazor's MIT-licensed `FluentDataGrid` (itself based on ASP.NET Core QuickGrid) behind WPF `DataGrid` names; see `THIRD-PARTY-NOTICES.md`.
* **Supporting types**: Added `DataGridColumnBase`, `DataGridSort`, `DataGridItemsProvider`, `DataGridItemsProviderRequest`, `DataGridItemsProviderResult`, `DataGridSortColumn`, `SortDescription`, `DataGridStrings`, `IDataGridAsyncQueryExecutor`, the grid event-argument types, the `DataGridSelectionMode`, `DataGridGridLinesVisibility`, `DataGridHeadersVisibility`, `DataGridRowDetailsVisibilityMode`, `TextWrapping`, and `HorizontalAlignment` enums, and `PaginationState` and `PagerDisplayMode`.
* **Setup guidance**: Documented the `DataGrid.js` module.

## 2026-12-16 (second batch)

* **Fixes**: `ChoiceGroup` no longer loops forever when `SelectedItem` is set before its choices render; `NavigationItem` ignores clicks without a `Url`; `Callout` no longer fails when `TargetID` is missing; TextField masking now loads IMask itself.
* **Creation**: Added `CommandBar`, `Breadcrumb`, `ProgressBar`, `SearchBox`, and `ToastHost` (with `IToastService`), bringing component coverage to 54 compiled Razor components.
* **Supporting types**: Added `BreadcrumbItem`, `IToastService`, `ToastService`, `ToastSettings`, `ToastParameters`, `ToastInstance`, `ToastLevel`, and `ToastPosition`, and `ContextualMenuItem.IconOnly`.
* **Setup guidance**: Documented the optional `IToastService` registration and the `Overflow.js` module.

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
