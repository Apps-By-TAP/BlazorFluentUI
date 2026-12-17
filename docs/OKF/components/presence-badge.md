---
type: Blazor Component
title: "PresenceBadge"
description: "A small round icon for a persons availability (PresenceStatus); Persona shows one through its Presence parameter."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Badge.PresenceBadge"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor"
    title: "PresenceBadge Razor source"
---

# PresenceBadge

A small round icon for a persons availability (PresenceStatus); Persona shows one through its Presence parameter.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Badge`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Badge.PresenceBadge`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `null` | No | `-` | `PresenceBadge` | Accessible name; defaults to the status label. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsOutOfOffice` | `bool` | `false` | No | `-` | `PresenceBadge` | Draws the status as a ring. |
| `Size` | `BadgeSize` | `BadgeSize.Medium` | No | `-` | `PresenceBadge` | Diameter; Tiny and ExtraSmall omit the glyph. |
| `Status` | `PresenceStatus` | `PresenceStatus.Available` | No | `-` | `PresenceBadge` | The availability to show. |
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
<PresenceBadge Status="PresenceStatus.Available" />
```

Configured/composed:

```razor
<PresenceBadge Status="PresenceStatus.Busy" IsOutOfOffice="true" Size="BadgeSize.Large" AriaLabel="Busy until 3 PM, out of office" />
```

## Rendered structure

- HTML elements observed in the Razor source: `circle`, `path`, `span`, `svg`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `BadgeSize`
- `PresenceStatus`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- Icons use the Fabric icon font: the host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for them to render.

Source files:

- [PresenceBadge.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor)
- [PresenceBadge.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor.cs)
- [PresenceBadge.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/PresenceBadge.razor.css)

## Styling and theme tokens

- `--palette-Green`
- `--palette-Magenta`
- `--palette-NeutralSecondary`
- `--palette-Red`
- `--palette-Yellow`
- `--semanticColors-BodyBackground`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The badge is role="img" named by AriaLabel or by the status (for example "Busy, out of office"). The SVG inside is hidden. Statuses differ by glyph as well as color, except at the Tiny and ExtraSmall sizes.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Offline, OutOfOffice and Unknown are always drawn as rings; IsOutOfOffice draws the other statuses as rings too.
- Tiny and ExtraSmall draw only the color, without the status glyph.
- The default accessible name is English (for example "Do not disturb"); set AriaLabel to translate it.
- The badge has a body-background fill so that it stays visible when placed over an avatar.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
