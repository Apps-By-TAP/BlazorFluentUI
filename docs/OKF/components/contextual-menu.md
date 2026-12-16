---
type: Blazor Component
title: "ContextualMenu"
description: "A right-click context menu or button drop-down menu, with icons, check items, dividers, headers, links, and submenus."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.ContextualMenu.ContextualMenu"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor"
    title: "ContextualMenu Razor source"
---

# ContextualMenu

A right-click context menu or button drop-down menu, with icons, check items, dividers, headers, links, and submenus.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.ContextualMenu`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.ContextualMenu.ContextualMenu`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `null` | No | `-` | `ContextualMenu` | Accessible name used when there is no visible title. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `ContextualMenu` | Content whose right-click opens the menu at the pointer. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsOpen` | `bool` | `false` | No | `@bind-IsOpen` | `ContextualMenu` | Current overlay/expansion state. |
| `IsOpenChanged` | `EventCallback<bool>` | `default` | No | `-` | `ContextualMenu` | Binding callback paired with IsOpen; normally supplied by @bind syntax. |
| `Items` | `List<ContextualMenuItem>` | `null` | No | `-` | `ContextualMenu` | Menu entries as ContextualMenuItem objects. |
| `MinWidth` | `string` | `"180px"` | No | `-` | `ContextualMenu` | CSS minimum width. |
| `OnItemClick` | `EventCallback<ContextualMenuItem>` | `default` | No | `-` | `ContextualMenu` | Invoked after a command item is chosen and the menu has closed. |
| `Placement` | `ContextualMenuPlacement` | `ContextualMenuPlacement.BottomStart` | No | `-` | `ContextualMenu` | Preferred side or alignment; flips to stay in the window. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `TargetID` | `string` | `null` | No | `-` | `ContextualMenu` | DOM id of the element used for positioning. |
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
<ContextualMenu Items="items" OnItemClick="Chosen">
    <div tabindex="0">Right-click me</div>
</ContextualMenu>
```

Configured/composed:

```razor
<button type="button" id="more-actions" @onclick="() => open = !open">More</button>
<ContextualMenu TargetID="more-actions"
                Items="items"
                @bind-IsOpen="open"
                Placement="ContextualMenuPlacement.BottomEnd"
                MinWidth="220px"
                AriaLabel="More actions"
                OnItemClick="Chosen" />

@code {
    bool open;
    List<ContextualMenuItem> items = new()
    {
        new() { Key = "rename", Text = "Rename", Icon = IconTypes.Edit, SecondaryText = "F2" },
        new() { Key = "wrap", Text = "Word wrap", CanCheck = true, IsChecked = true },
        new() { ItemType = ContextualMenuItemType.Divider },
        new() { Text = "Share", SubMenuItems = new() { new() { Key = "email", Text = "Email" } } },
        new() { Key = "help", Text = "Help", Href = "/help" }
    };

    void Chosen(ContextualMenuItem item) { }
}
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `span`.
- Composed component elements observed in the Razor source: `ContextualMenuItem`, `Icon`, `LightDismiss`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `ContextualMenuPlacement`
- `EventCallback<bool>`
- `EventCallback<ContextualMenuItem>`
- `List<ContextualMenuItem>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `DisposeAsync`, `OnAfterRenderAsync`, `OnParametersSet`.
- After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.
- The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `IsOpenChanged` (`EventCallback<bool>`) is invoked with `false`, `true`.
- `OnItemClick` (`EventCallback<ContextualMenuItem>`) is invoked with `item`.

## Rendering, services, and assets

Injected services:

- `IJSRuntime`

JavaScript modules:

- `./_content/AppsByTAP.BlazorFluentUI.Components/js/ContextualMenu.js`

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor.css`. They are bundled by the Razor class library build.
- Runtime JavaScript module imports: `./_content/AppsByTAP.BlazorFluentUI.Components/js/ContextualMenu.js`.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [ContextualMenu.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor)
- [ContextualMenu.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor.cs)
- [ContextualMenu.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/ContextualMenu/ContextualMenu.razor.css)

## Styling and theme tokens

- `--semanticColors-FocusBorder`
- `--semanticColors-MenuBackground`
- `--semanticColors-MenuDivider`
- `--semanticColors-MenuHeader`
- `--semanticColors-MenuIcon`
- `--semanticColors-MenuItemBackgroundHovered`
- `--semanticColors-MenuItemBackgroundPressed`
- `--semanticColors-ScrollbarThumb`
- `--semanticColors-ScrollbarTrack`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-DisabledText`
- `--semanticTextColors-MenuItemText`
- `--semanticTextColors-MenuItemTextHovered`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Each level is a role="menu" of native buttons (or links) with role="menuitem" or "menuitemcheckbox", aria-checked, aria-haspopup, aria-expanded, and aria-disabled. Opening focuses the first item. Up and Down move (wrapping), Home and End jump, Right opens a submenu, Left or Escape closes it, Escape or Tab closes the menu, and Enter or Space chooses. Focus returns to the element that opened the menu. In a right-click area, Shift+F10 or the Menu key on focused content opens the menu; a menu with no AriaLabel or TargetID is named "Context menu".

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Items is a List<ContextualMenuItem>; menu entries cannot be declared as markup. ChildContent is the right-click area, not the items.
- There are two ways to use it: wrap content in the component to open the menu at the pointer on right-click, or leave ChildContent empty, set TargetID, and control IsOpen from a button.
- Placement and TargetID are ignored for a right-click open. When IsOpen is set from code with no TargetID, the menu opens at the top-left corner of the window.
- Right-click areas replace the browser menu for everything inside them, including text boxes and links. With no items, the browser menu shows as usual.
- The area renders as a div with display: contents, so it does not change layout and Style and ClassName apply to the menu, not the area. Do not wrap table rows or cells directly in server-prerendered markup; put the component inside a cell.
- The menu does not say what was right-clicked. In a list, give each item its own ContextualMenu and capture the item in OnItemClick.
- Keyboard users need focusable content (for example tabindex="0") to open the menu with Shift+F10 or the Menu key.
- Long-press opens the menu in browsers that raise contextmenu for it; iOS Safari does not.
- Choosing a check item flips ContextualMenuItem.IsChecked on your item object; re-render the menu from the same objects to keep the state.
- An item with SubMenuItems opens its submenu and is never itself a command; its OnClick and OnItemClick do not run.
- OnItemClick runs after the menu has closed, after the item's own OnClick.
- Disabled items stay visible and are skipped by the arrow keys; they cannot be chosen.
- SecondaryText is display text only; it does not register a keyboard shortcut.
- The page behind the open menu is covered by a transparent LightDismiss layer, so the first outside click only closes the menu, and the mouse wheel also closes it. A right-click outside closes the menu and is passed on, so another right-click area opens at once.
- IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
