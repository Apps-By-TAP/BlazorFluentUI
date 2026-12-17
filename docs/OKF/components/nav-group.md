---
type: Blazor Component
title: "NavGroup"
description: "A collapsible section of a Nav that opens by itself when it contains the current page; groups can be nested."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavGroup.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Nav.NavGroup"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavGroup.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavGroup.razor"
    title: "NavGroup Razor source"
---

# NavGroup

A collapsible section of a Nav that opens by itself when it contains the current page; groups can be nested.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Nav`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Nav.NavGroup`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `NavGroup` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Disabled` | `bool` | `false` | No | `-` | `NavGroup` | Prevents the component action using component logic. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Icon` | `IconTypes` | `IconTypes.None` | No | `-` | `NavGroup` | IconTypes value rendered by the component. |
| `IsExpanded` | `bool` | `false` | No | `@bind-IsExpanded` | `NavGroup` | Whether the group's items are shown. |
| `IsExpandedChanged` | `EventCallback<bool>` | `default` | No | `-` | `NavGroup` | Binding callback paired with IsExpanded; normally supplied by @bind syntax. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Text` | `string` | `null` | No | `-` | `NavGroup` | Header text; also the tooltip and accessible name in the rail. |
<!-- parameters:end -->

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

<!-- cascading-parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `IsCollapsed` | `bool` | `false` | No | `-` | `NavGroup` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `Nav` | `Nav` | `null` | No | `-` | `NavGroup` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `Parent` | `NavGroup` | `null` | No | `-` | `NavGroup` | Public component parameter; see behavior and gotchas below for component-specific effects. |
<!-- cascading-parameters:end -->

## Examples

Minimal:

```razor
<Nav>
    <NavGroup Text="Reports">
        <NavItem Text="Sales" Href="reports/sales" />
    </NavGroup>
</Nav>
```

Configured/composed:

```razor
<Nav>
    <NavGroup Text="Settings" Icon="IconTypes.Settings" @bind-IsExpanded="settingsOpen">
        <NavGroup Text="Notifications">
            <NavItem Text="Email" Href="settings/email" />
        </NavGroup>
    </NavGroup>
</Nav>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `li`, `span`, `ul`.
- Composed component elements observed in the Razor source: `CascadingValue`, `Icon`, `Tooltip`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<bool>`
- `IconTypes`
- `Nav`
- `NavGroup`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnInitialized`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `IsExpandedChanged` (`EventCallback<bool>`) is invoked with `expanded`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- No component-scoped ``.razor.css`` file is associated with this component.
- No direct JavaScript module import is observable in this component source.

Source files:

- [NavGroup.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavGroup.razor)
- [NavGroup.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Nav/NavGroup.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

Nav renders a nav landmark named by AriaLabel holding a list. Items with Href are native links with aria-current="page" on the current page; items without Href, and group headers, are native buttons. Group headers expose aria-expanded and aria-controls. The collapse button is a native button with aria-expanded and CollapseButtonAriaLabel as its name. In the rail, text is visually hidden but remains the accessible name and is also shown in a Tooltip on hover and focus. A focus outline uses FocusBorder.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Use it inside a Nav. The cascading Nav, parent group, and collapsed state are supplied by ancestors and are not attributes.
- When a child starts matching the current page, the group opens and raises IsExpandedChanged(true); it never closes by itself.
- Children stay rendered (with the HTML hidden attribute) while the group is closed, so their highlight and auto-open work without opening it.
- IsExpanded is applied only when the passed value changes; bind it to keep it in step with the user.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
