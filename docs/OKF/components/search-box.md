---
type: Blazor Component
title: "SearchBox"
description: "A search text box with a clear button; Enter searches, Escape clears, and SearchDelay searches as you type."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.SearchBox.SearchBox"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor"
    title: "SearchBox Razor source"
---

# SearchBox

A search text box with a clear button; Enter searches, Escape clears, and SearchDelay searches as you type.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.SearchBox`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.SearchBox.SearchBox`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Search"` | No | `-` | `SearchBox` | Accessible name used when there is no visible title. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ClearButtonAriaLabel` | `string` | `"Clear text"` | No | `-` | `SearchBox` | Accessible name of the clear button. |
| `Disabled` | `bool` | `false` | No | `-` | `SearchBox` | Prevents the component action using component logic. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `OnClear` | `EventCallback` | `default` | No | `-` | `SearchBox` | Invoked when the clear button or Escape empties the box. |
| `OnSearch` | `EventCallback<string>` | `default` | No | `-` | `SearchBox` | Invoked with the text on Enter, or after typing pauses when SearchDelay is set. |
| `PlaceHolder` | `string` | `"Search"` | No | `-` | `SearchBox` | Input placeholder text; spelling is part of the public API. |
| `SearchDelay` | `int` | `0` | No | `-` | `SearchBox` | Milliseconds without typing before OnSearch runs; 0 searches only on Enter. |
| `ShowIcon` | `bool` | `true` | No | `-` | `SearchBox` | Shows the search or level icon. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Underlined` | `bool` | `false` | No | `-` | `SearchBox` | Draws only a bottom border. |
| `Value` | `string` | `""` | No | `@bind-Value` | `SearchBox` | The text; changes on every keystroke. |
| `ValueChanged` | `EventCallback<string>` | `default` | No | `-` | `SearchBox` | Binding callback paired with Value; normally supplied by @bind syntax. |
| `Width` | `string` | `null` | No | `-` | `SearchBox` | CSS width value. |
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
<SearchBox @bind-Value="query" OnSearch="SearchAsync" />
```

Configured/composed:

```razor
<SearchBox @bind-Value="filter" PlaceHolder="Filter people" SearchDelay="300" OnSearch="ApplyFilter" OnClear="ResetFilter" Underlined="true" Width="320px" AriaLabel="Filter people" />
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `input`, `span`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<string>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `OnClear` (`EventCallback`) is invoked with `no payload`.
- `OnSearch` (`EventCallback<string>`) is invoked with `_value`, `text`.
- `ValueChanged` (`EventCallback<string>`) is invoked with `_value`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [SearchBox.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor)
- [SearchBox.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor.cs)
- [SearchBox.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/SearchBox/SearchBox.razor.css)

## Styling and theme tokens

- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-DisabledBackground`
- `--semanticColors-DisabledBorder`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBackground`
- `--semanticColors-InputBorder`
- `--semanticColors-InputBorderHovered`
- `--semanticColors-InputFocusBorderAlt`
- `--semanticColors-InputIcon`
- `--semanticColors-InputIconDisabled`
- `--semanticTextColors-ButtonText`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-InputPlaceholderText`
- `--semanticTextColors-InputText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The root has role="search" and the input role="searchbox" with AriaLabel as its name. The clear button is a native button with ClearButtonAriaLabel and returns focus to the input.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Bind Value; it changes on every keystroke. OnSearch is the place for the actual search.
- Inside a form, Enter also submits the form.
- Escape clears the box only when it has text; the key still reaches parent components, so Escape in a Dialog also closes the dialog.
- SearchDelay restarts on every keystroke; Enter searches at once and cancels a waiting delay.
- It is not an InputBase and does not take part in EditForm validation.
- The input is type="text" with role="searchbox", so browsers do not add their own clear button.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
