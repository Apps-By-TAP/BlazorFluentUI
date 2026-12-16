---
type: Blazor Component
title: "CommandBar"
description: "A toolbar of commands that moves the ones that do not fit into an overflow menu."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.CommandBar.CommandBar"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor"
    title: "CommandBar Razor source"
---

# CommandBar

A toolbar of commands that moves the ones that do not fit into an overflow menu.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.CommandBar`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.CommandBar.CommandBar`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Commands"` | No | `-` | `CommandBar` | Accessible name used when there is no visible title. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `FarItems` | `List<ContextualMenuItem>` | `null` | No | `-` | `CommandBar` | Commands at the end of the bar; they never overflow. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Items` | `List<ContextualMenuItem>` | `null` | No | `-` | `CommandBar` | Commands at the start of the bar; they overflow from the end. |
| `OnItemClick` | `EventCallback<ContextualMenuItem>` | `default` | No | `-` | `CommandBar` | Invoked after a command item is chosen and the menu has closed. |
| `OverflowButtonAriaLabel` | `string` | `"More commands"` | No | `-` | `CommandBar` | Accessible name of the overflow button. |
| `OverflowItems` | `List<ContextualMenuItem>` | `null` | No | `-` | `CommandBar` | Commands always in the overflow menu. |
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
<CommandBar Items="commands" OnItemClick="Run" />
```

Configured/composed:

```razor
<CommandBar Items="commands"
            OverflowItems="moreCommands"
            FarItems="viewCommands"
            AriaLabel="File commands"
            OverflowButtonAriaLabel="More file commands"
            OnItemClick="Run" />

@code {
    List<ContextualMenuItem> commands = new()
    {
        new() { Text = "New", Icon = IconTypes.Edit, SubMenuItems = new() { new() { Text = "Email" } } },
        new() { Text = "Filter", Icon = IconTypes.Filter, CanCheck = true },
        new() { ItemType = ContextualMenuItemType.Divider },
        new() { Text = "Delete", Icon = IconTypes.Delete }
    };
    List<ContextualMenuItem> moreCommands = new() { new() { Text = "Move to" } };
    List<ContextualMenuItem> viewCommands = new() { new() { Text = "Settings", Icon = IconTypes.Settings, IconOnly = true } };

    void Run(ContextualMenuItem item) { }
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `span`.
- Composed component elements observed in the Razor source: `ContextualMenu`, `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<ContextualMenuItem>`
- `List<ContextualMenuItem>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnInitialized`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `OnItemClick` (`EventCallback<ContextualMenuItem>`) is invoked with `item`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The shared ``js/Overflow.js`` module is imported through the internal ``OverflowInterop`` helper to measure how many items fit.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [CommandBar.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor)
- [CommandBar.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor.cs)
- [CommandBar.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/CommandBar/CommandBar.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-BodyBackground`
- `--semanticColors-BodyDivider`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-FocusBorder`
- `--semanticColors-MenuHeader`
- `--semanticTextColors-ButtonText`
- `--semanticTextColors-ButtonTextHovered`
- `--semanticTextColors-ButtonTextPressed`
- `--semanticTextColors-DisabledText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The bar is a role="toolbar" with one tab stop: Left and Right move between commands (wrapping), Home and End jump. Commands are native buttons or links; icon-only commands use Text as aria-label. Submenu and overflow buttons expose aria-haspopup and aria-expanded and open with Enter, Space, or Down.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Items, OverflowItems, and FarItems are List<ContextualMenuItem>, the ContextualMenu model; Header items render as text and SecondaryText is not shown in the bar.
- Items overflow from the end; FarItems never overflow, so a bar narrower than its far items clips them.
- Set IconOnly on an item to show only its icon. Text is then the accessible name and tooltip, so it must still be set.
- A check item (CanCheck) is a toggle button with aria-pressed; choosing it flips IsChecked on your item object.
- An item with SubMenuItems opens a ContextualMenu and is never itself a command.
- OnItemClick runs for commands chosen in the bar and in its menus, after the item's own OnClick.
- Width is measured in the browser with a hidden copy of the items; prerendered HTML shows every item until the page is interactive.
- Dividers at the edge of the visible part or of the overflow menu are dropped.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
