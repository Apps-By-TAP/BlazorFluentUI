---
type: Blazor Component
title: "CounterBadge"
description: "A Badge that shows a number, such as unread items, capped at OverflowCount (shown as 99+) and hidden at zero unless ShowZero is set."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/CounterBadge.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Badge.CounterBadge"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/CounterBadge.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/CounterBadge.razor"
    title: "CounterBadge Razor source"
---

# CounterBadge

A Badge that shows a number, such as unread items, capped at OverflowCount (shown as 99+) and hidden at zero unless ShowZero is set.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Badge`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Badge.CounterBadge`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Appearance` | `BadgeAppearance` | `BadgeAppearance.Filled` | No | `-` | `CounterBadge` | Filled or Ghost; other values render as Filled. |
| `AriaLabel` | `string` | `null` | No | `-` | `CounterBadge` | Accessible name, for example "5 unread messages". |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Color` | `BadgeColor` | `BadgeColor.Brand` | No | `-` | `CounterBadge` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `Count` | `int` | `0` | No | `-` | `CounterBadge` | The number shown. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsDot` | `bool` | `false` | No | `-` | `CounterBadge` | Show a dot instead of the number. |
| `OverflowCount` | `int` | `99` | No | `-` | `CounterBadge` | Largest number shown before "{OverflowCount}+". |
| `Shape` | `BadgeShape` | `BadgeShape.Circular` | No | `-` | `CounterBadge` | Public component parameter; see behavior and gotchas below for component-specific effects. |
| `ShowZero` | `bool` | `false` | No | `-` | `CounterBadge` | Show the badge when Count is 0. |
| `Size` | `BadgeSize` | `BadgeSize.Medium` | No | `-` | `CounterBadge` | Public component parameter; see behavior and gotchas below for component-specific effects. |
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
<CounterBadge Count="@unread" />
```

Configured/composed:

```razor
<CounterBadge Count="@unread" OverflowCount="99" Color="BadgeColor.Danger" Size="BadgeSize.Small" AriaLabel="@($"{unread} unread messages")" />
<CounterBadge Count="@alerts" IsDot="true" AriaLabel="New alerts" />
```

## Rendered structure

- Composed component elements observed in the Razor source: `Badge`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `BadgeAppearance`
- `BadgeColor`
- `BadgeShape`
- `BadgeSize`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

No lifecycle method is overridden in this component's Razor/code-behind files; normal ComponentBase parameter assignment and rendering apply.

No EventCallback parameters are exposed.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- No component-scoped ``.razor.css`` file is associated with this component.
- No direct JavaScript module import is observable in this component source.
- Icons use the Fabric icon font: the host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for them to render.

Source files:

- [CounterBadge.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/CounterBadge.razor)
- [CounterBadge.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/CounterBadge.razor.cs)

## Styling and theme tokens

No CSS custom properties are referenced directly by this component source.

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The badge is a span whose text is read in place. With AriaLabel it becomes role="img" with that name, which replaces the text; use it for dots, icon-only badges and counts that need context. Color alone carries no meaning for screen readers.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Count 0 hides the badge unless ShowZero is true; IsDot also hides at 0.
- Counts above OverflowCount show as "{OverflowCount}+". A negative OverflowCount turns the cap off.
- Only Filled and Ghost appearances are offered; Outline and Tint render as Filled.
- The number is formatted with the current culture.
- Set AriaLabel (for example "5 unread messages"); without it a screen reader hears only the number.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
