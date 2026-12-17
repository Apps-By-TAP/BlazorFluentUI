---
type: Blazor Component
title: "NavItem"
description: "A Nav link highlighted when its Href matches the current page; without Href it is a button that runs OnClick."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavItem.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Nav.NavItem"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavItem.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavItem.razor"
    title: "NavItem Razor source"
---

# NavItem

A Nav link highlighted when its Href matches the current page; without Href it is a button that runs OnClick.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Nav`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Nav.NavItem`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `NavItem` | Replaces Text in the expanded Nav. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Disabled` | `bool` | `false` | No | `-` | `NavItem` | Prevents the component action using component logic. |
| `Href` | `string` | `null` | No | `-` | `NavItem` | Address to go to; "" is the app root. Null makes the item a button. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Icon` | `IconTypes` | `IconTypes.None` | No | `-` | `NavItem` | IconTypes value rendered by the component. |
| `Match` | `NavLinkMatch` | `NavLinkMatch.Prefix` | No | `-` | `NavItem` | Prefix (default) or All, as Blazor's NavLink. |
| `OnClick` | `EventCallback<MouseEventArgs>` | `default` | No | `-` | `NavItem` | Invoked when the item is clicked, before any navigation. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Text` | `string` | `null` | No | `-` | `NavItem` | Link text; also the tooltip and accessible name in the rail. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Group` | `NavGroup` | `null` | No | `-` | `NavItem` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `IsCollapsed` | `bool` | `false` | No | `-` | `NavItem` | Public component parameter; see behavior and gotchas below for component-specific effects. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<Nav>
    <NavItem Text="Orders" Href="orders" />
</Nav>
```

Configured/composed:

```razor
<Nav>
    <NavItem Text="Inbox" Href="mail/inbox" Icon="IconTypes.Mail" Match="NavLinkMatch.All" ClassName="inbox-link" />
    <NavItem Text="Sign out" Icon="IconTypes.PowerButton" OnClick="SignOutAsync" />
</Nav>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `li`, `span`.
- Composed component elements observed in the Razor source: `Icon`, `Tooltip`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `IconTypes`
- `NavGroup`
- `NavLinkMatch`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnInitialized`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `OnClick` (`EventCallback<MouseEventArgs>`) is invoked with `e`.

## Rendering, services, and assets

Injected services:

- `NavigationManager`

JavaScript modules:

None.

Static asset contract:

- No component-scoped ``.razor.css`` file is associated with this component.
- No direct JavaScript module import is observable in this component source.

Source files:

- [NavItem.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavItem.razor)
- [NavItem.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavItem.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Nav renders a nav landmark named by AriaLabel holding a list. Items with Href are native links with aria-current="page" on the current page; items without Href, and group headers, are native buttons. Group headers expose aria-expanded and aria-controls. The collapse button is a native button with aria-expanded and CollapseButtonAriaLabel as its name. In the rail, text is visually hidden but remains the accessible name and is also shown in a Tooltip on hover and focus. A focus outline uses FocusBorder.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Match defaults to NavLinkMatch.Prefix, as Blazor's NavLink, so an item with Href="" matches every page. Give a home link Match="NavLinkMatch.All".
- Matching ignores the query string, the fragment, letter case, and a trailing slash.
- A disabled item renders as a disabled button, is never highlighted, and does not navigate.
- ChildContent replaces Text in the expanded Nav only; Text is still the tooltip and accessible name in the rail, so set both.
- Named NavItem, not NavLink, so it does not clash with Blazor's NavLink.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
