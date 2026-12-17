---
type: API Reference
title: Public supporting types
description: Every public non-component type exposed by the component assembly, including exact enum members and properties.
tags: [blazor, fluent-ui, api-reference, types]
status: stable
reference_id: public-types
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: public-type-and-enum-surface
sources:
  - id: component-assembly
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components"
    title: Component library source
---

# Public supporting types

These types appear in parameters, callbacks, templates, theming, or composition APIs. Names and enum casing are exact.

## `AppsByTAP.BlazorFluentUI.Components.Badge.BadgeAppearance`

Kind: **enum**.

- `Filled`
- `Ghost`
- `Outline`
- `Tint`

## `AppsByTAP.BlazorFluentUI.Components.Badge.BadgeColor`

Kind: **enum**.

- `Brand`
- `Danger`
- `Important`
- `Informative`
- `Severe`
- `Subtle`
- `Success`
- `Warning`

## `AppsByTAP.BlazorFluentUI.Components.Badge.BadgeIconPosition`

Kind: **enum**.

- `Before`
- `After`

## `AppsByTAP.BlazorFluentUI.Components.Badge.BadgeShape`

Kind: **enum**.

- `Circular`
- `Rounded`
- `Square`

## `AppsByTAP.BlazorFluentUI.Components.Badge.BadgeSize`

Kind: **enum**.

- `Tiny`
- `ExtraSmall`
- `Small`
- `Medium`
- `Large`
- `ExtraLarge`

## `AppsByTAP.BlazorFluentUI.Components.Badge.PresenceStatus`

Kind: **enum**.

- `Available`
- `Away`
- `Busy`
- `DoNotDisturb`
- `Offline`
- `OutOfOffice`
- `Unknown`

## `AppsByTAP.BlazorFluentUI.Components.BaseComponent.BaseComponentViewModel`

Kind: **class**.

- `ClassName: string`
- `ID: string`
- `Style: string`

## `AppsByTAP.BlazorFluentUI.Components.BaseComponent.LayerCounter`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.BaseComponent.SelectionType`

Kind: **enum**.

- `Single`
- `Multi`

## `AppsByTAP.BlazorFluentUI.Components.Breadcrumb.BreadcrumbItem`

Kind: **class**.

- `Data: object`
- `Href: string`
- `Key: string`
- `OnClick: Func<BreadcrumbItem, Task>`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.BaseButtonViewModel`

Kind: **class**.

- `SecondaryText: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.ButtonBaseParameters`

Kind: **class**.

- `Disabled: bool`
- `Icon: IconTypes`
- `IsBusy: bool`
- `IsPrimary: bool`
- `OnClick: EventCallback<MouseEventArgs>`
- `OnClickStopPropagation: bool`
- `ShowIsBusy: bool`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.CompoundButtonViewModel`

Kind: **class**.

- `SecondaryText: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.HiddenValue`

Kind: **class**.

- `Name: string`
- `Value: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.HyperLinkButtonViewModel`

Kind: **class**.

- `IsBusyColor1: string`
- `IsBusyColor2: string`
- `JSRuntime: IJSRuntime`
- `TargetType: TargetTypes`
- `Url: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.PostButtonViewModel`

Kind: **class**.

- `Disabled: bool`
- `FormID: string`
- `FormIDChanged: EventCallback<string>`
- `HiddenValues: List<HiddenValue>`
- `IsPrimary: bool`
- `Text: string`
- `Url: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.SplitButtonViewModel`1`

Kind: **class**.

- `CanLightDismiss: bool`
- `DropDownTemplate: RenderFragment<T>`
- `ItemsSource: List<T>`
- `SelectedItem: T`
- `SelectedItemChanged: EventCallback<T>`
- `SelectedItemTemplate: RenderFragment<T>`
- `Width: string`

## `AppsByTAP.BlazorFluentUI.Components.Button.TargetTypes`

Kind: **enum**.

- `Self`
- `Blank`
- `Parent`
- `Top`

## `AppsByTAP.BlazorFluentUI.Components.Button.TemplateButtonViewModel`

Kind: **class**.

- `Border: string`
- `BorderRadius: string`
- `ChildContent: RenderFragment`

## `AppsByTAP.BlazorFluentUI.Components.Card.CardAppearance`

Kind: **enum**.

- `Filled`
- `FilledAlternative`
- `Outline`
- `Subtle`

## `AppsByTAP.BlazorFluentUI.Components.CheckBox.BoxSide`

Kind: **enum**.

- `Start`
- `End`

## `AppsByTAP.BlazorFluentUI.Components.CheckBox.CheckBoxChangedArgs`

Kind: **class**.

- `IsChecked: bool`
- `ViewModel: CheckBoxViewModel`

## `AppsByTAP.BlazorFluentUI.Components.CheckBox.CheckBoxViewModel`

Kind: **class**.

- `BoxSide: BoxSide`
- `IsChecked: bool`
- `IsCheckedChanged: EventCallback<bool>`
- `Label: string`
- `OnChanged: EventCallback<CheckBoxChangedArgs>`

## `AppsByTAP.BlazorFluentUI.Components.Chip.ChipSetViewModel`1`

Kind: **class**.

- `ChipType: ChipType`
- `CreateNewItem: Func<string, T>`
- `ItemsSource: List<T>`
- `ItemsSourceChanged: EventCallback<List<T>>`
- `Label: string`
- `SelectedItem: T`
- `SelectedItems: List<T>`
- `SelectionType: SelectionType`
- `Watermark: string`

## `AppsByTAP.BlazorFluentUI.Components.Chip.ChipType`

Kind: **enum**.

- `Input`
- `Choice`
- `Filter`
- `Action`

## `AppsByTAP.BlazorFluentUI.Components.Chip.ChipViewModel`

Kind: **class**.

- `ChipType: ChipType`
- `GroupIndex: int`
- `OnEdit: EventCallback<string>`
- `OnRemove: EventCallback<string>`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.Common.GroupDirection`

Kind: **enum**.

- `Vertical`
- `Horizontal`

## `AppsByTAP.BlazorFluentUI.Components.Common.LabelPosition`

Kind: **enum**.

- `Above`
- `Left`

## `AppsByTAP.BlazorFluentUI.Components.ContextualMenu.ContextualMenuItem`

Kind: **class**.

- `CanCheck: bool`
- `Data: object`
- `Disabled: bool`
- `HasSubMenu: bool`
- `Href: string`
- `Icon: IconTypes`
- `IconOnly: bool`
- `IsChecked: bool`
- `ItemType: ContextualMenuItemType`
- `Key: string`
- `OnClick: Func<ContextualMenuItem, Task>`
- `SecondaryText: string`
- `SubMenuItems: List<ContextualMenuItem>`
- `Target: string`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.ContextualMenu.ContextualMenuItemType`

Kind: **enum**.

- `Normal`
- `Divider`
- `Header`

## `AppsByTAP.BlazorFluentUI.Components.ContextualMenu.ContextualMenuPlacement`

Kind: **enum**.

- `BottomStart`
- `BottomEnd`
- `TopStart`
- `TopEnd`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridCellClickEventArgs`1`

Kind: **class**.

- `Column: DataGridColumnBase<TItem>`
- `Item: TItem`
- `MouseEventArgs: MouseEventArgs`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridColumnBase`1`

Kind: **class**.

- `CanUserReorder: bool?`
- `CanUserResize: bool?`
- `CanUserSort: bool?`
- `ColumnOptions: RenderFragment`
- `CurrentDisplayIndex: int`
- `CurrentSortDirection: ListSortDirection?`
- `DisplayHeader: string`
- `DisplayIndex: int?`
- `Header: string`
- `HeaderTemplate: RenderFragment<DataGridColumnBase<TItem>>`
- `HorizontalContentAlignment: HorizontalAlignment`
- `IsFiltered: bool`
- `IsHierarchyColumn: bool`
- `IsVisible: bool`
- `MinWidth: string`
- `PlaceholderTemplate: RenderFragment<PlaceholderContext>`
- `ShowCellToolTip: bool`
- `SortBy: DataGridSort<TItem>`
- `SortDirection: ListSortDirection?`
- `SortMemberPath: string`
- `TextWrapping: TextWrapping?`
- `Width: string`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridColumnEventArgs`1`

Kind: **class**.

- `Column: DataGridColumnBase<TItem>`
- `DisplayIndex: int`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridGridLinesVisibility`

Kind: **enum**.

- `All`
- `Horizontal`
- `Vertical`
- `None`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridHeadersVisibility`

Kind: **enum**.

- `Column`
- `None`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridItemsProviderRequest`1`

Kind: **struct**.

- `CancellationToken: CancellationToken`
- `Count: int?`
- `SortColumns: IReadOnlyList<DataGridSortColumn<TItem>>`
- `StartIndex: int`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridItemsProviderResult`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridItemsProviderResult`1`

Kind: **struct**.

- `Items: ICollection<TItem>`
- `TotalItemCount: int`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridItemsProvider`1`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridRowClickEventArgs`1`

Kind: **class**.

- `Item: TItem`
- `MouseEventArgs: MouseEventArgs`
- `RowIndex: int`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridRowDetailsVisibilityMode`

Kind: **enum**.

- `Collapsed`
- `Visible`
- `VisibleWhenSelected`
- `VisibleWhenToggled`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridSelectionChangedEventArgs`1`

Kind: **class**.

- `AddedItems: IReadOnlyList<TItem>`
- `RemovedItems: IReadOnlyList<TItem>`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridSelectionMode`

Kind: **enum**.

- `None`
- `Single`
- `Extended`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridSortColumn`1`

Kind: **class**.

- `Column: DataGridColumnBase<TItem>`
- `Direction: ListSortDirection`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridSort`1`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridSortingEventArgs`1`

Kind: **class**.

- `Column: DataGridColumnBase<TItem>`
- `Handled: bool`
- `IsAddingLevel: bool`
- `NewDirection: ListSortDirection?`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGridStrings`

Kind: **class**.

- `AddToSort: string`
- `Ascending: string`
- `ClearSort: string`
- `ColumnOptionsFormat: string`
- `Descending: string`
- `EmptyText: string`
- `ErrorText: string`
- `Filter: string`
- `LoadingText: string`
- `MoveColumnLeft: string`
- `MoveColumnRight: string`
- `MoveColumnToEnd: string`
- `MoveColumnToStart: string`
- `NarrowColumn: string`
- `No: string`
- `RemoveSort: string`
- `ResetColumnWidths: string`
- `SelectAll: string`
- `SelectRow: string`
- `SortAscending: string`
- `SortClearedAnnouncement: string`
- `SortDescending: string`
- `SortedAnnouncementFormat: string`
- `ToggleChildRows: string`
- `ToggleRowDetails: string`
- `WidenColumn: string`
- `Yes: string`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.HorizontalAlignment`

Kind: **enum**.

- `Left`
- `Center`
- `Right`
- `Stretch`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.IDataGridAsyncQueryExecutor`

Kind: **interface**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.SortDescription`

Kind: **struct**.

- `Direction: ListSortDirection`
- `PropertyName: string`

## `AppsByTAP.BlazorFluentUI.Components.DataGrid.TextWrapping`

Kind: **enum**.

- `NoWrap`
- `Wrap`

## `AppsByTAP.BlazorFluentUI.Components.DataPager.PagerDisplayMode`

Kind: **enum**.

- `FirstLastNumeric`
- `FirstLastPreviousNext`
- `FirstLastPreviousNextNumeric`
- `Numeric`
- `PreviousNext`
- `PreviousNextNumeric`

## `AppsByTAP.BlazorFluentUI.Components.DataPager.PaginationState`

Kind: **class**.

- `CanMoveToNextPage: bool`
- `CanMoveToPreviousPage: bool`
- `ItemCount: int?`
- `ItemCountChanged: EventHandler`
- `LastPageIndex: int?`
- `PageCount: int?`
- `PageIndex: int`
- `PageIndexChanged: EventHandler`
- `PageSize: int`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.CalendarDateRange`

Kind: **class**.

- `End: DateTime`
- `Start: DateTime`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.CalendarMode`

Kind: **enum**.

- `Month`
- `Year`
- `Decade`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.DatePickerDateValidationErrorEventArgs`

Kind: **class**.

- `Reason: DatePickerDateValidationErrorReason`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.DatePickerDateValidationErrorReason`

Kind: **enum**.

- `InvalidFormat`
- `OutOfRange`
- `BlackoutDate`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.DatePickerFormat`

Kind: **enum**.

- `Long`
- `Short`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePickerFormat`

Kind: **enum**.

- `Short`
- `Long`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePickerTimeValidationErrorEventArgs`

Kind: **class**.

- `Reason: TimePickerTimeValidationErrorReason`
- `Text: string`

## `AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePickerTimeValidationErrorReason`

Kind: **enum**.

- `InvalidFormat`
- `OutOfRange`

## `AppsByTAP.BlazorFluentUI.Components.Dialog.DialogOptions`

Kind: **class**.

- `CancelText: string`
- `ConfirmText: string`
- `FocusCancel: bool`
- `IsAlert: bool`
- `IsBlocking: bool`
- `Message: string`
- `Title: string`

## `AppsByTAP.BlazorFluentUI.Components.Dialog.DialogRequest`

Kind: **class**.

- `IsCompleted: bool`
- `Options: DialogOptions`
- `Result: Task<bool>`

## `AppsByTAP.BlazorFluentUI.Components.Dialog.DialogService`

Kind: **class**.

- `DialogsChanged: Action`
- `OpenDialogs: IReadOnlyList<DialogRequest>`

## `AppsByTAP.BlazorFluentUI.Components.Dialog.IDialogService`

Kind: **interface**.

- `DialogsChanged: Action`
- `OpenDialogs: IReadOnlyList<DialogRequest>`

## `AppsByTAP.BlazorFluentUI.Components.Divider.DividerAppearance`

Kind: **enum**.

- `Default`
- `Subtle`
- `Brand`
- `Strong`

## `AppsByTAP.BlazorFluentUI.Components.DropDown.DropDownFilterMode`

Kind: **enum**.

- `Contains`
- `StartsWith`
- `None`

## `AppsByTAP.BlazorFluentUI.Components.DropDown.DropDownItemType`

Kind: **enum**.

- `Item`
- `Header`

## `AppsByTAP.BlazorFluentUI.Components.DropDown.DropDownItem`1`

Kind: **class**.

- `IsSelected: bool`
- `Item: T`
- `Type: DropDownItemType`

## `AppsByTAP.BlazorFluentUI.Components.DropDown.DropDownViewModel`1`

Kind: **class**.

- `AllowCustomValue: bool`
- `CreateNewItem: Func<string, T>`
- `Disabled: bool`
- `EmptyText: string`
- `FilterMode: DropDownFilterMode`
- `IsEditable: bool`
- `IsMultiSelect: bool`
- `IsOpen: bool`
- `IsOpenChanged: EventCallback<bool>`
- `ItemTemplate: RenderFragment<T>`
- `ItemText: Func<T, string>`
- `ItemsProvider: Func<string, CancellationToken, Task<IEnumerable<T>>>`
- `ItemsSource: List<T>`
- `Label: string`
- `LoadingText: string`
- `MaxDropDownHeight: string`
- `OnClickStopPropagation: bool`
- `PlaceHolder: string`
- `RemoveItemAriaLabel: string`
- `SearchDelay: int`
- `SelectedItem: T`
- `SelectedItemChanged: EventCallback<T>`
- `SelectedItemTemplate: RenderFragment<T>`
- `SelectedItems: IEnumerable<T>`
- `SelectedItemsChanged: EventCallback<IEnumerable<T>>`
- `Text: string`
- `TextChanged: EventCallback<string>`
- `Width: string`

## `AppsByTAP.BlazorFluentUI.Components.Expander.ExpanderViewModel`

Kind: **class**.

- `ChildContent: RenderFragment`
- `Header: RenderFragment`
- `IsOpen: bool`
- `IsOpenChanged: EventCallback<bool>`
- `ParentAccordion: Accordion`

## `AppsByTAP.BlazorFluentUI.Components.FitText.Alignment`

Kind: **enum**.

- `Left`
- `Center`
- `Right`

## `AppsByTAP.BlazorFluentUI.Components.Forms.ValidationResult`1`

Kind: **class**.

- `Result: T`
- `Success: bool`
- `ValidationErrorMessage: string`

## `AppsByTAP.BlazorFluentUI.Components.Icon.IconTypes`

Kind: **enum**.

- `None`
- `AlertSettings`
- `AlertSolid`
- `AlignJustify`
- `Bank`
- `BankSolid`
- `BulletedListText`
- `Calculator`
- `Calendar`
- `Cancel`
- `CheckMark`
- `ChevronDown`
- `ChevronUp`
- `ChromeClose`
- `ChromeFullScreen`
- `CirclePause`
- `CirclePauseSolid`
- `CircleStop`
- `CircleStopSolid`
- `ClearFilter`
- `Delete`
- `DrillDown`
- `DrillDownSolid`
- `Edit`
- `EditMirrored`
- `EditSolid12`
- `EditSolidMirrored12`
- `FavoriteStar`
- `FavoriteStarFill`
- `Filter`
- `FilterSolid`
- `IncidentTriangle`
- `Mail`
- `MailSolid`
- `More`
- `MoreVertical`
- `Pause`
- `Play`
- `PlaySolid`
- `PowerButton`
- `ReceiptProcessing`
- `RemoveFilter`
- `Search`
- `Settings`
- `SettingsSync`
- `ShieldAlert`
- `StatusCircleErrorX`
- `Stop`
- `StopSolid`
- `SyncError`
- `SyncStatus`
- `SyncStatusSolid`
- `Uneditable2`
- `Uneditable2Mirrored`
- `UneditableSolid12`
- `UneditableSolidMirrored12`
- `UnsyncOccurence`
- `UserSync`

## `AppsByTAP.BlazorFluentUI.Components.Icon.IconViewModel`

Kind: **class**.

- `IconType: IconTypes`

## `AppsByTAP.BlazorFluentUI.Components.Layout.VerticalAlignment`

Kind: **enum**.

- `Top`
- `Center`
- `Bottom`
- `Stretch`

## `AppsByTAP.BlazorFluentUI.Components.MessageBar.MessageBarType`

Kind: **enum**.

- `Info`
- `Error`
- `Blocked`
- `SevereWarning`
- `Success`
- `Warning`

## `AppsByTAP.BlazorFluentUI.Components.Modal.ModalViewModel`

Kind: **class**.

- `CanLightDismiss: bool`
- `Content: RenderFragment`
- `Header: RenderFragment`
- `OnClose: EventCallback`
- `ShowHeader: bool`
- `ShowWindow: bool`
- `ShowWindowChanged: EventCallback<bool>`
- `Width: string`

## `AppsByTAP.BlazorFluentUI.Components.Panel.PanelPosition`

Kind: **enum**.

- `Right`
- `Left`

## `AppsByTAP.BlazorFluentUI.Components.Panel.PanelSize`

Kind: **enum**.

- `Small`
- `Medium`
- `Large`
- `ExtraLarge`
- `Custom`

## `AppsByTAP.BlazorFluentUI.Components.Persona.PersonaViewModel`

Kind: **class**.

- `BackgroundColor: string`
- `BorderRadius: int`
- `FirstName: string`
- `Initials: string`
- `IsOutOfOffice: bool`
- `LastName: string`
- `Presence: PresenceStatus?`
- `Size: int`
- `Title: string`
- `UserImage: string`

## `AppsByTAP.BlazorFluentUI.Components.Skeleton.SkeletonAnimation`

Kind: **enum**.

- `Wave`
- `Pulse`
- `None`

## `AppsByTAP.BlazorFluentUI.Components.Skeleton.SkeletonShape`

Kind: **enum**.

- `Rectangle`
- `Circle`
- `Text`

## `AppsByTAP.BlazorFluentUI.Components.Slider.SliderType`

Kind: **enum**.

- `Whole`
- `Decimal`

## `AppsByTAP.BlazorFluentUI.Components.Slider.TickPlacement`

Kind: **enum**.

- `None`
- `TopLeft`
- `BottomRight`
- `Both`

## `AppsByTAP.BlazorFluentUI.Components.SpinButton.SpinButtonType`

Kind: **enum**.

- `Whole`
- `Decimal`

## `AppsByTAP.BlazorFluentUI.Components.Spinner.SpinnerLabelPosition`

Kind: **enum**.

- `Top`
- `Bottom`
- `Left`
- `Right`

## `AppsByTAP.BlazorFluentUI.Components.Spinner.SpinnerSize`

Kind: **enum**.

- `Large`
- `Medium`
- `Small`
- `xSmall`

## `AppsByTAP.BlazorFluentUI.Components.Spinner.SpinnerViewModel`

Kind: **class**.

- `IsLoading: bool`
- `IsLoadingChanged: EventCallback<bool>`
- `Label: string`
- `Position: SpinnerLabelPosition`
- `Size: SpinnerSize`

## `AppsByTAP.BlazorFluentUI.Components.TextField.TextFieldType`

Kind: **enum**.

- `text`
- `number`
- `tel`
- `email`
- `password`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Models.IThemeProvider`

Kind: **interface**.

- `Theme: Theme`
- `ThemeChanged: Action<Theme>`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Models.Theme`

Kind: **class**.

- `Palette: IPalette`
- `SemanticColors: ISemanticColors`
- `SemanticTextColors: ISemanticTextColors`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Models.ThemeProvider`

Kind: **class**.

- `Theme: Theme`
- `ThemeChanged: Action<Theme>`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Dark.DarkSemanticColors`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Dark.DarkSemanticTextColors`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Dark.DarkThemePalette`

Kind: **class**.

- `Accent: string`
- `Black: string`
- `BlackTranslucent40: string`
- `Blue: string`
- `BlueDark: string`
- `BlueLight: string`
- `BlueMid: string`
- `Green: string`
- `GreenDark: string`
- `GreenLight: string`
- `Magenta: string`
- `MagentaDark: string`
- `MagentaLight: string`
- `NeutralDark: string`
- `NeutralLight: string`
- `NeutralLighter: string`
- `NeutralLighterAlt: string`
- `NeutralPrimary: string`
- `NeutralPrimaryAlt: string`
- `NeutralQuaternary: string`
- `NeutralQuaternaryAlt: string`
- `NeutralSecondary: string`
- `NeutralSecondaryAlt: string`
- `NeutralTertiary: string`
- `NeutralTertiaryAlt: string`
- `Orange: string`
- `OrangeLight: string`
- `OrangeLighter: string`
- `Purple: string`
- `PurpleDark: string`
- `PurpleLight: string`
- `Red: string`
- `RedDark: string`
- `Teal: string`
- `TealDark: string`
- `TealLight: string`
- `ThemeDark: string`
- `ThemeDarkAlt: string`
- `ThemeDarker: string`
- `ThemeLight: string`
- `ThemeLighter: string`
- `ThemeLighterAlt: string`
- `ThemePrimary: string`
- `ThemeSecondary: string`
- `ThemeTertiary: string`
- `White: string`
- `WhiteTranslucent40: string`
- `Yellow: string`
- `YellowDark: string`
- `YellowLight: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.IPalette`

Kind: **interface**.

- `Accent: string`
- `Black: string`
- `BlackTranslucent40: string`
- `Blue: string`
- `BlueDark: string`
- `BlueLight: string`
- `BlueMid: string`
- `Green: string`
- `GreenDark: string`
- `GreenLight: string`
- `Magenta: string`
- `MagentaDark: string`
- `MagentaLight: string`
- `NeutralDark: string`
- `NeutralLight: string`
- `NeutralLighter: string`
- `NeutralLighterAlt: string`
- `NeutralPrimary: string`
- `NeutralPrimaryAlt: string`
- `NeutralQuaternary: string`
- `NeutralQuaternaryAlt: string`
- `NeutralSecondary: string`
- `NeutralSecondaryAlt: string`
- `NeutralTertiary: string`
- `NeutralTertiaryAlt: string`
- `Orange: string`
- `OrangeLight: string`
- `OrangeLighter: string`
- `Purple: string`
- `PurpleDark: string`
- `PurpleLight: string`
- `Red: string`
- `RedDark: string`
- `Teal: string`
- `TealDark: string`
- `TealLight: string`
- `ThemeDark: string`
- `ThemeDarkAlt: string`
- `ThemeDarker: string`
- `ThemeLight: string`
- `ThemeLighter: string`
- `ThemeLighterAlt: string`
- `ThemePrimary: string`
- `ThemeSecondary: string`
- `ThemeTertiary: string`
- `White: string`
- `WhiteTranslucent40: string`
- `Yellow: string`
- `YellowDark: string`
- `YellowLight: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.ISemanticColors`

Kind: **interface**.

- `AccentButtonBackground: string`
- `BlockingBackground: string`
- `BodyBackground: string`
- `BodyBackgroundChecked: string`
- `BodyBackgroundHovered: string`
- `BodyDivider: string`
- `BodyFrameBackground: string`
- `BodyFrameDivider: string`
- `BodyStandoutBackground: string`
- `ButtonBackground: string`
- `ButtonBackgroundChecked: string`
- `ButtonBackgroundCheckedHovered: string`
- `ButtonBackgroundDisabled: string`
- `ButtonBackgroundHovered: string`
- `ButtonBackgroundPressed: string`
- `ButtonBorder: string`
- `ButtonBorderDisabled: string`
- `DefaultStateBackground: string`
- `DisabledBackground: string`
- `DisabledBorder: string`
- `ErrorBackground: string`
- `FocusBorder: string`
- `InputBackground: string`
- `InputBackgroundChecked: string`
- `InputBackgroundCheckedHovered: string`
- `InputBorder: string`
- `InputBorderHovered: string`
- `InputFocusBorderAlt: string`
- `InputForegroundChecked: string`
- `InputIcon: string`
- `InputIconDisabled: string`
- `InputIconHovered: string`
- `InputPlaceholderBackgroundChecked: string`
- `ListBackground: string`
- `ListHeaderBackgroundHovered: string`
- `ListHeaderBackgroundPressed: string`
- `ListItemBackgroundChecked: string`
- `ListItemBackgroundCheckedHovered: string`
- `ListItemBackgroundHovered: string`
- `ListShadow: string`
- `MenuBackground: string`
- `MenuDivider: string`
- `MenuHeader: string`
- `MenuIcon: string`
- `MenuItemBackgroundHovered: string`
- `MenuItemBackgroundPressed: string`
- `PrimaryButtonBackground: string`
- `PrimaryButtonBackgroundDisabled: string`
- `PrimaryButtonBackgroundHovered: string`
- `PrimaryButtonBackgroundPressed: string`
- `PrimaryButtonBorder: string`
- `SmallInputBorder: string`
- `SuccessBackground: string`
- `VariantBorder: string`
- `VariantBorderHovered: string`
- `WarningBackground: string`
- `WarningHighlight: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.ISemanticTextColors`

Kind: **interface**.

- `AccentButtonText: string`
- `ActionLink: string`
- `ActionLinkHovered: string`
- `BodySubtext: string`
- `BodyText: string`
- `BodyTextChecked: string`
- `ButtonText: string`
- `ButtonTextChecked: string`
- `ButtonTextCheckedHovered: string`
- `ButtonTextDisabled: string`
- `ButtonTextHovered: string`
- `ButtonTextPressed: string`
- `DisabledBodySubtext: string`
- `DisabledBodyText: string`
- `DisabledSubtext: string`
- `DisabledText: string`
- `ErrorText: string`
- `InputPlaceholderText: string`
- `InputText: string`
- `InputTextHovered: string`
- `Link: string`
- `LinkHovered: string`
- `ListText: string`
- `MenuItemText: string`
- `MenuItemTextHovered: string`
- `PrimaryButtonText: string`
- `PrimaryButtonTextDisabled: string`
- `PrimaryButtonTextHovered: string`
- `PrimaryButtonTextPressed: string`
- `SuccessText: string`
- `WarningText: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Light.LightSemanticTextColors`

Kind: **class**.

- `AccentButtonText: string`
- `ActionLink: string`
- `ActionLinkHovered: string`
- `BodySubtext: string`
- `BodyText: string`
- `BodyTextChecked: string`
- `ButtonText: string`
- `ButtonTextChecked: string`
- `ButtonTextCheckedHovered: string`
- `ButtonTextDisabled: string`
- `ButtonTextHovered: string`
- `ButtonTextPressed: string`
- `DisabledBodySubtext: string`
- `DisabledBodyText: string`
- `DisabledSubtext: string`
- `DisabledText: string`
- `ErrorText: string`
- `InputPlaceholderText: string`
- `InputText: string`
- `InputTextHovered: string`
- `Link: string`
- `LinkHovered: string`
- `ListText: string`
- `MenuItemText: string`
- `MenuItemTextHovered: string`
- `PrimaryButtonText: string`
- `PrimaryButtonTextDisabled: string`
- `PrimaryButtonTextHovered: string`
- `PrimaryButtonTextPressed: string`
- `SuccessText: string`
- `WarningText: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Light.LightThemePalette`

Kind: **class**.

- `Accent: string`
- `Black: string`
- `BlackTranslucent40: string`
- `Blue: string`
- `BlueDark: string`
- `BlueLight: string`
- `BlueMid: string`
- `Green: string`
- `GreenDark: string`
- `GreenLight: string`
- `Magenta: string`
- `MagentaDark: string`
- `MagentaLight: string`
- `NeutralDark: string`
- `NeutralLight: string`
- `NeutralLighter: string`
- `NeutralLighterAlt: string`
- `NeutralPrimary: string`
- `NeutralPrimaryAlt: string`
- `NeutralQuaternary: string`
- `NeutralQuaternaryAlt: string`
- `NeutralSecondary: string`
- `NeutralSecondaryAlt: string`
- `NeutralTertiary: string`
- `NeutralTertiaryAlt: string`
- `Orange: string`
- `OrangeLight: string`
- `OrangeLighter: string`
- `Purple: string`
- `PurpleDark: string`
- `PurpleLight: string`
- `Red: string`
- `RedDark: string`
- `Teal: string`
- `TealDark: string`
- `TealLight: string`
- `ThemeDark: string`
- `ThemeDarkAlt: string`
- `ThemeDarker: string`
- `ThemeLight: string`
- `ThemeLighter: string`
- `ThemeLighterAlt: string`
- `ThemePrimary: string`
- `ThemeSecondary: string`
- `ThemeTertiary: string`
- `White: string`
- `WhiteTranslucent40: string`
- `Yellow: string`
- `YellowDark: string`
- `YellowLight: string`

## `AppsByTAP.BlazorFluentUI.Components.Theme.Themes.LightSemanticColors`

Kind: **class**.

- `AccentButtonBackground: string`
- `BlockingBackground: string`
- `BodyBackground: string`
- `BodyBackgroundChecked: string`
- `BodyBackgroundHovered: string`
- `BodyDivider: string`
- `BodyFrameBackground: string`
- `BodyFrameDivider: string`
- `BodyStandoutBackground: string`
- `ButtonBackground: string`
- `ButtonBackgroundChecked: string`
- `ButtonBackgroundCheckedHovered: string`
- `ButtonBackgroundDisabled: string`
- `ButtonBackgroundHovered: string`
- `ButtonBackgroundPressed: string`
- `ButtonBorder: string`
- `ButtonBorderDisabled: string`
- `DefaultStateBackground: string`
- `DisabledBackground: string`
- `DisabledBorder: string`
- `ErrorBackground: string`
- `FocusBorder: string`
- `InputBackground: string`
- `InputBackgroundChecked: string`
- `InputBackgroundCheckedHovered: string`
- `InputBorder: string`
- `InputBorderHovered: string`
- `InputFocusBorderAlt: string`
- `InputForegroundChecked: string`
- `InputIcon: string`
- `InputIconDisabled: string`
- `InputIconHovered: string`
- `InputPlaceholderBackgroundChecked: string`
- `ListBackground: string`
- `ListHeaderBackgroundHovered: string`
- `ListHeaderBackgroundPressed: string`
- `ListItemBackgroundChecked: string`
- `ListItemBackgroundCheckedHovered: string`
- `ListItemBackgroundHovered: string`
- `ListShadow: string`
- `MenuBackground: string`
- `MenuDivider: string`
- `MenuHeader: string`
- `MenuIcon: string`
- `MenuItemBackgroundHovered: string`
- `MenuItemBackgroundPressed: string`
- `PrimaryButtonBackground: string`
- `PrimaryButtonBackgroundDisabled: string`
- `PrimaryButtonBackgroundHovered: string`
- `PrimaryButtonBackgroundPressed: string`
- `PrimaryButtonBorder: string`
- `ScrollbarThumb: string`
- `ScrollbarTrack: string`
- `SmallInputBorder: string`
- `SuccessBackground: string`
- `VariantBorder: string`
- `VariantBorderHovered: string`
- `WarningBackground: string`
- `WarningHighlight: string`

## `AppsByTAP.BlazorFluentUI.Components.Toast.IToastService`

Kind: **interface**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastInstance`

Kind: **class**.

- `Id: Guid`
- `Level: ToastLevel?`

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastLevel`

Kind: **enum**.

- `Info`
- `Success`
- `Warning`
- `Error`

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastParameters`

Kind: **class**.

- `Count: int`
- `Item: object`

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastPosition`

Kind: **enum**.

- `TopLeft`
- `TopCenter`
- `TopRight`
- `BottomLeft`
- `BottomCenter`
- `BottomRight`

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastService`

Kind: **class**.

No declared public properties, events, or enum members.

## `AppsByTAP.BlazorFluentUI.Components.Toast.ToastSettings`

Kind: **class**.

- `AdditionalClasses: string`
- `DisableTimeout: bool?`
- `ExtendedTimeout: int?`
- `Icon: RenderFragment`
- `OnClick: Func<Task>`
- `PauseProgressOnHover: bool?`
- `Position: ToastPosition?`
- `ShowCloseButton: bool?`
- `ShowIcon: bool?`
- `ShowProgressBar: bool?`
- `Timeout: int?`
- `Title: string`

## `AppsByTAP.BlazorFluentUI.Components.Tooltip.TooltipPlacement`

Kind: **enum**.

- `Top`
- `Bottom`
- `Left`
- `Right`

## `AppsByTAP.BlazorFluentUI.Components.TreeMenu.BranchItem`1`

Kind: **class**.

- `IsExpandable: bool`
- `RootItem: T`

## `AppsByTAP.BlazorFluentUI.Components.TreeMenu.Branch`1`

Kind: **class**.

- `ID: string`
- `IsExpandable: bool`
- `Items: List<BranchItem<T>>`
- `Parent: Branch<T>`
- `RootItem: T`

## `AppsByTAP.BlazorFluentUI.Components._Imports`

Kind: **class**.

No declared public properties, events, or enum members.
