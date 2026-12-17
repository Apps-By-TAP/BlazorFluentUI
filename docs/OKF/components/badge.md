---
type: Blazor Component
title: "Badge"
description: "A small label for a status, category or count, in eight colors, four appearances, six sizes and three shapes."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Badge.Badge"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor"
    title: "Badge Razor source"
---

# Badge

A small label for a status, category or count, in eight colors, four appearances, six sizes and three shapes.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Badge`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Badge.Badge`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Appearance` | `BadgeAppearance` | `BadgeAppearance.Filled` | No | `-` | `Badge` | Filled, Ghost, Outline or Tint. |
| `AriaLabel` | `string` | `null` | No | `-` | `Badge` | Accessible name; makes the badge role="img". |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Badge` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Color` | `BadgeColor` | `BadgeColor.Brand` | No | `-` | `Badge` | Meaning of the badge: Brand, Danger, Important, Informative, Severe, Subtle, Success or Warning. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Icon` | `IconTypes?` | `null` | No | `-` | `Badge` | Optional IconTypes glyph shown next to the text. |
| `IconPosition` | `BadgeIconPosition` | `BadgeIconPosition.Before` | No | `-` | `Badge` | Whether the icon sits Before or After the text. |
| `Shape` | `BadgeShape` | `BadgeShape.Circular` | No | `-` | `Badge` | Circular, Rounded or Square corners. |
| `Size` | `BadgeSize` | `BadgeSize.Medium` | No | `-` | `Badge` | Height; Tiny and ExtraSmall are dots without text. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Text` | `string` | `null` | No | `-` | `Badge` | Badge text; ignored when ChildContent is set. |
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
<Badge Text="New" />
```

Configured/composed:

```razor
<Badge Text="Starred" Icon="IconTypes.FavoriteStarFill" Appearance="BadgeAppearance.Tint" Color="BadgeColor.Warning" Size="BadgeSize.Large" Shape="BadgeShape.Rounded" />
<Badge Size="BadgeSize.ExtraSmall" Color="BadgeColor.Danger" AriaLabel="Needs attention" />
```

## Rendered structure

- HTML elements observed in the Razor source: `span`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `BadgeAppearance`
- `BadgeColor`
- `BadgeIconPosition`
- `BadgeShape`
- `BadgeSize`
- `IconTypes?`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- Icons use the Fabric icon font: the host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for them to render.

Source files:

- [Badge.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor)
- [Badge.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor.cs)
- [Badge.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Badge/Badge.razor.css)

## Styling and theme tokens

- `--palette-Green`
- `--palette-NeutralLight`
- `--palette-NeutralPrimary`
- `--palette-NeutralSecondary`
- `--palette-Orange`
- `--palette-Red`
- `--palette-ThemePrimary`
- `--palette-Yellow`
- `--palette-YellowDark`
- `--semanticColors-BodyBackground`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The badge is a span whose text is read in place. With AriaLabel it becomes role="img" with that name, which replaces the text; use it for dots, icon-only badges and counts that need context. Color alone carries no meaning for screen readers.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Tiny and ExtraSmall are dots: they render no text or icon, whatever Text, ChildContent or Icon say.
- ChildContent wins over Text.
- Without AriaLabel the badge text is read as is; an icon-only or dot badge needs AriaLabel to be announced.
- Color sets the meaning; Important and Subtle follow the themes neutral colors, so they invert in the dark theme.
- The badge is inline and never positions itself over another element; place it with your own CSS.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
