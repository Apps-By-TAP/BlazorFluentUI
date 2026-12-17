---
type: Blazor Component
title: "DropDown<TItem>"
description: "A generic single- or multi-select dropdown with optional item templates and grouped DropDownItem data; IsEditable turns it into a type-to-filter combobox, and with IsMultiSelect a tag or people picker."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DropDown.DropDown`1"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor"
generic_parameters: ["TItem"]
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor"
    title: "DropDown Razor source"
---

# DropDown<TItem>

A generic single- or multi-select dropdown with optional item templates and grouped DropDownItem data; IsEditable turns it into a type-to-filter combobox, and with IsMultiSelect a tag or people picker.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DropDown`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DropDown.DropDown<TItem>`
- Base type: `DropDownViewModel<TItem>`
- Intended level: consumer-facing component.

### Generic type parameters

- `TItem`

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AllowCustomValue` | `bool` | `false` | No | `-` | `DropDownViewModel<TItem>` | Editable: keeps typed text that matches no item. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `CreateNewItem` | `Func<string, TItem>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Editable: turns typed text into a new item when AllowCustomValue is true. |
| `Disabled` | `bool` | `false` | No | `-` | `DropDownViewModel<TItem>` | Prevents the component action using component logic. |
| `EmptyText` | `string` | `"No matches"` | No | `-` | `DropDownViewModel<TItem>` | Editable: shown when no item matches. |
| `FilterMode` | `DropDownFilterMode` | `DropDownFilterMode.Contains` | No | `-` | `DropDownViewModel<TItem>` | Editable: Contains (default), StartsWith, or None. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsEditable` | `bool` | `false` | No | `-` | `DropDownViewModel<TItem>` | Shows a text box that filters the list as you type (WPF ComboBox.IsEditable). |
| `IsMultiSelect` | `bool` | `false` | No | `-` | `DropDownViewModel<TItem>` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `DropDownViewModel<TItem>` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `DropDownViewModel<TItem>` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `ItemTemplate` | `RenderFragment<TItem>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Template used to render an item. |
| `ItemText` | `Func<TItem, string>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Editable: text shown for and matched against an item; null uses ToString(). |
| `ItemsProvider` | `Func<string, CancellationToken, Task<IEnumerable<TItem>>>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Editable: loads items for the typed text; replaces ItemsSource filtering. |
| `ItemsSource` | `List<TItem>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Items rendered by the component. |
| `Label` | `string` | `null` | No | `-` | `DropDownViewModel<TItem>` | Visible label text. |
| `LoadingText` | `string` | `"Loading…"` | No | `-` | `DropDownViewModel<TItem>` | Editable: shown while ItemsProvider runs. |
| `MaxDropDownHeight` | `string` | `"250px"` | No | `-` | `DropDownViewModel<TItem>` | Editable: largest list height as a CSS length. |
| `OnClickStopPropagation` | `bool` | `true` | No | `-` | `DropDownViewModel<TItem>` | Controls Blazor click event propagation. |
| `PlaceHolder` | `string` | `null` | No | `-` | `DropDownViewModel<TItem>` | Editable: placeholder and, without a Label, accessible name of the text box. |
| `RemoveItemAriaLabel` | `string` | `"Remove {0}"` | No | `-` | `DropDownViewModel<TItem>` | Editable multi-select: chip remove button name; {0} is the item text. |
| `SearchDelay` | `int` | `250` | No | `-` | `DropDownViewModel<TItem>` | Editable: milliseconds after typing stops before ItemsProvider runs. |
| `SelectedItem` | `TItem` | `null` | No | `@bind-SelectedItem` | `DropDownViewModel<TItem>` | Current single selected item. |
| `SelectedItemChanged` | `EventCallback<TItem>` | `default` | No | `-` | `DropDownViewModel<TItem>` | Binding callback paired with SelectedItem; normally supplied by @bind syntax. |
| `SelectedItemTemplate` | `RenderFragment<TItem>` | `null` | No | `-` | `DropDownViewModel<TItem>` | Editable multi-select: content of each chip. |
| `SelectedItems` | `IEnumerable<TItem>` | `null` | No | `@bind-SelectedItems` | `DropDownViewModel<TItem>` | Current multi-selection. |
| `SelectedItemsChanged` | `EventCallback<IEnumerable<TItem>>` | `default` | No | `-` | `DropDownViewModel<TItem>` | Binding callback paired with SelectedItems; normally supplied by @bind syntax. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Text` | `string` | `null` | No | `@bind-Text` | `DropDownViewModel<TItem>` | Editable: the text in the box; changes on every keystroke. |
| `TextChanged` | `EventCallback<string>` | `default` | No | `-` | `DropDownViewModel<TItem>` | Binding callback paired with Text; normally supplied by @bind syntax. |
| `Width` | `string` | `"300px"` | No | `-` | `DropDownViewModel<TItem>` | CSS width value. |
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
<DropDown TItem="string" Label="Color" ItemsSource="@colors" @bind-SelectedItem="color" />
```

Configured/composed:

```razor
<DropDown TItem="string" Label="Tags" ItemsSource="@tags" IsMultiSelect="true" @bind-SelectedItems="selectedTags" ItemTemplate="@RenderTag" Width="420px" />

<DropDown TItem="Person" IsEditable="true" IsMultiSelect="true" Label="Invite" PlaceHolder="Search people"
          ItemsProvider="SearchPeopleAsync" ItemText="p => p.Name" @bind-SelectedItems="invited">
    <ItemTemplate><Persona FirstName="@context.First" LastName="@context.Last" Title="@context.Role" Size="32" /></ItemTemplate>
    <SelectedItemTemplate>@context.First</SelectedItemTemplate>
</DropDown>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `input`, `path`, `span`, `svg`.
- Composed component elements observed in the Razor source: `AppsByTAP`, `BlankDropDown`, `CheckBox`, `Content`, `DisplayInfo`, `TItem`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `DropDownFilterMode`
- `EventCallback<bool>`
- `EventCallback<IEnumerable<TItem>>`
- `EventCallback<string>`
- `EventCallback<TItem>`
- `Func<string, CancellationToken, Task<IEnumerable<TItem>>>`
- `Func<string, TItem>`
- `Func<TItem, string>`
- `IEnumerable<TItem>`
- `List<TItem>`
- `RenderFragment<TItem>`
- `TItem`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnInitializedAsync`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `IsOpenChanged` (`EventCallback<bool>`) is invoked with `value`.
- `SelectedItemChanged` (`EventCallback<TItem>`) is invoked with `default`, `item`, `selectedItem.Item`.
- `SelectedItemsChanged` (`EventCallback<IEnumerable<TItem>>`) is invoked with `SelectedItems`.
- `TextChanged` (`EventCallback<string>`) is invoked with `text`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/DropDown.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/DropDown.js`.
- ``js/DropDown.js`` is imported only when IsEditable is true: it keeps the arrow and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted item into view.

Source files:

- [DropDown.Editable.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.Editable.cs)
- [DropDown.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor)
- [DropDown.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor.cs)
- [DropDown.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DropDown/DropDown.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-DisabledBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBackground`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticColors-InputFocusBorderAlt`
- `--semanticColors-ListItemBackgroundChecked`
- `--semanticColors-ListItemBackgroundHovered`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuItemBackgroundHovered`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-InputPlaceholderText`
- `--semanticTextColors-InputText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Without IsEditable the drop-down is the BlankDropDown button and panel: inspect the rendered markup before assuming ARIA roles or keyboard behavior. With IsEditable the text box is an ARIA 1.2 combobox labelled by Label (or PlaceHolder), with aria-expanded, aria-controls pointing at a role="listbox" (aria-multiselectable in multi-select mode), and aria-activedescendant for the highlighted option. Options are role="option" with aria-selected; loading and empty messages are role="status". Keys: Down or Up open the list and move the highlight; Alt+Down opens and Alt+Up closes; Enter picks; Escape closes and restores the text; Backspace in an empty multi-select box removes the last chip. Focus stays in the text box; chip remove buttons are native buttons named by RemoveItemAriaLabel.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Use @bind-SelectedItem for single selection and @bind-SelectedItems for multi-selection.
- ItemsSource is List<T>, not IEnumerable<T>.
- Grouped headers require DropDownItem<T> values; ordinary T items are all selectable.
- The component hard-codes the inner BlankDropDown panel height to 250px.
- IsEditable (WPF ComboBox.IsEditable) renders a text box that filters the list as you type instead of the BlankDropDown button. Everything below applies to editable mode only; without IsEditable the component behaves as before.
- Editable: Text holds the text in the box and changes on every keystroke. In single-select mode leaving the box selects the item whose text matches exactly (ignoring case); otherwise the text reverts, or with AllowCustomValue it is kept (SelectedItem is cleared, or set to CreateNewItem(text) when CreateNewItem is supplied).
- Editable: ItemText chooses the text shown and matched (default ToString()). FilterMode is Contains by default; None keeps every item and only moves the highlight. Group headers are shown only while nothing is typed.
- Editable: ItemsProvider replaces ItemsSource filtering. It is called after SearchDelay milliseconds (default 250) with the typed text and a CancellationToken that is cancelled when a newer search starts; its results are listed as they come. Exceptions other than cancellation are not caught.
- Editable multi-select: chosen items show as chips with native remove buttons (named by RemoveItemAriaLabel). Clicking a listed item toggles it, Backspace in an empty box removes the last chip, and with AllowCustomValue and CreateNewItem a comma or Enter adds the typed text. A custom item is not added to ItemsSource.
- Editable: the list height is MaxDropDownHeight (default 250px); the non-editable panel keeps its fixed 250px.
- Editable: Enter with the list open picks the highlighted item and does not submit a surrounding form; in single-select mode with the list closed it commits the text and the form can submit.
- Editable: the chips are drawn by DropDown itself, not by the Chip component, so that they can be removed with the keyboard.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
