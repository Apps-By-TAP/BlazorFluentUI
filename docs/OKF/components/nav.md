---
type: Blazor Component
title: "Nav"
description: "Side navigation: NavItem links and collapsible NavGroup sections that highlight the current page, with an optional icon-only rail."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Nav.Nav"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor"
    title: "Nav Razor source"
---

# Nav

Side navigation: NavItem links and collapsible NavGroup sections that highlight the current page, with an optional icon-only rail.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Nav`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Nav.Nav`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Main"` | No | `-` | `Nav` | Accessible name of the nav landmark. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Nav` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `CollapseButtonAriaLabel` | `string` | `"Navigation menu"` | No | `-` | `Nav` | Accessible name and tooltip of the collapse button. |
| `CollapsedWidth` | `string` | `"48px"` | No | `-` | `Nav` | CSS width of the icon rail. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsCollapsed` | `bool` | `false` | No | `@bind-IsCollapsed` | `Nav` | Shows the icon-only rail. |
| `IsCollapsedChanged` | `EventCallback<bool>` | `default` | No | `-` | `Nav` | Binding callback paired with IsCollapsed; normally supplied by @bind syntax. |
| `ShowCollapseButton` | `bool` | `false` | No | `-` | `Nav` | Shows a menu button that toggles IsCollapsed. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Width` | `string` | `"250px"` | No | `-` | `Nav` | CSS width when expanded. |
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
<Nav>
    <NavItem Text="Home" Href="" Match="NavLinkMatch.All" />
    <NavItem Text="Orders" Href="orders" />
</Nav>
```

Configured/composed:

```razor
<Nav @bind-IsCollapsed="railOnly" ShowCollapseButton="true" Width="260px" CollapsedWidth="48px" AriaLabel="Main">
    <NavItem Text="Dashboard" Href="" Match="NavLinkMatch.All" Icon="IconTypes.BulletedListText" />
    <NavGroup Text="Settings" Icon="IconTypes.Settings" @bind-IsExpanded="settingsOpen">
        <NavItem Text="Profile" Href="settings/profile" />
        <NavItem Text="Billing" Href="settings/billing" Disabled="@(!isOwner)" />
    </NavGroup>
</Nav>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `nav`, `path`, `svg`, `ul`.
- Composed component elements observed in the Razor source: `CascadingValue`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `OnInitialized`, `OnParametersSet`.

- `IsCollapsedChanged` (`EventCallback<bool>`) is invoked with `collapsed`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Nav.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor)
- [Nav.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor.cs)
- [Nav.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/Nav.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-BodyBackground`
- `--semanticColors-FocusBorder`
- `--semanticColors-ListItemBackgroundChecked`
- `--semanticColors-ListItemBackgroundHovered`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-DisabledText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Nav renders a nav landmark named by AriaLabel holding a list. Items with Href are native links with aria-current="page" on the current page; items without Href, and group headers, are native buttons. Group headers expose aria-expanded and aria-controls. The collapse button is a native button with aria-expanded and CollapseButtonAriaLabel as its name. In the rail, text is visually hidden but remains the accessible name and is also shown in a Tooltip on hover and focus. A focus outline uses FocusBorder.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Children must be NavItem and NavGroup; they render list items inside the Nav's list, and their styles come from Nav, so they are unstyled on their own.
- IsCollapsed is applied only when the passed value changes, so a one-way value does not undo the user's collapse button. Bind it to follow the button.
- In the rail, item and group text is hidden but stays the accessible name, and shows as a tooltip. An item or group with no Icon shows the first letter of its Text.
- Clicking a group in the rail widens the Nav and opens the group; there is no flyout menu.
- Width and CollapsedWidth are CSS lengths applied to the nav element; the host layout must let it change width for the rail to save space.
- The CSS classes use a side-nav prefix so that they do not collide with Bootstrap's .nav and .nav-link.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
