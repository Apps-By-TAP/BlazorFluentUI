---
type: Blazor Component
title: "Card"
description: "A surface grouping an optional image with header, body and footer areas; it can be clickable or selectable."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Card.Card"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor"
    title: "Card Razor source"
---

# Card

A surface grouping an optional image with header, body and footer areas; it can be clickable or selectable.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Card`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Card.Card`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Appearance` | `CardAppearance` | `CardAppearance.Filled` | No | `-` | `Card` | Filled, FilledAlternative, Outline or Subtle surface. |
| `AriaLabel` | `string` | `null` | No | `-` | `Card` | Accessible name of the card. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Card` | Child markup rendered by the component. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Disabled` | `bool` | `false` | No | `-` | `Card` | Ignores clicks on a clickable or selectable card and dims it. |
| `Footer` | `RenderFragment` | `null` | No | `-` | `Card` | Footer area, usually actions. |
| `Header` | `RenderFragment` | `null` | No | `-` | `Card` | Header text or named header fragment, according to the declared type. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `Image` | `RenderFragment` | `null` | No | `-` | `Card` | Preview area above the content, or to its left when horizontal. |
| `IsSelectable` | `bool` | `false` | No | `-` | `Card` | Clicking toggles IsSelected and shows a check. |
| `IsSelected` | `bool` | `false` | No | `@bind-IsSelected` | `Card` | Current selection state of a selectable card. |
| `IsSelectedChanged` | `EventCallback<bool>` | `default` | No | `-` | `Card` | Binding callback paired with IsSelected; normally supplied by @bind syntax. |
| `OnClick` | `EventCallback<MouseEventArgs>` | `default` | No | `-` | `Card` | Makes the card clickable; invoked on click, Enter or Space. |
| `Orientation` | `GroupDirection` | `GroupDirection.Vertical` | No | `-` | `Card` | Vertical (default) or Horizontal layout of image and content. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Width` | `string` | `null` | No | `-` | `Card` | CSS width value. |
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
<Card>
    <Header>Quarterly report</Header>
    <ChildContent>Revenue grew 12% over the last quarter.</ChildContent>
</Card>
```

Configured/composed:

```razor
<Card Width="320px" Appearance="CardAppearance.Outline" Orientation="GroupDirection.Horizontal" IsSelectable="true" @bind-IsSelected="chosen" AriaLabel="Premium plan">
    <Image><img src="images/premium.png" alt="" /></Image>
    <Header>Premium</Header>
    <ChildContent>Unlimited projects and priority support.</ChildContent>
    <Footer><DefaultButton Text="Details" OnClick="ShowDetails" /></Footer>
</Card>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `span`.
- Composed component elements observed in the Razor source: `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `CardAppearance`
- `EventCallback<bool>`
- `GroupDirection`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

No lifecycle method is overridden in this component's Razor/code-behind files; normal ComponentBase parameter assignment and rendering apply.

- `IsSelectedChanged` (`EventCallback<bool>`) is invoked with `IsSelected`.
- `OnClick` (`EventCallback<MouseEventArgs>`) is invoked with `args`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- Icons use the Fabric icon font: the host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for them to render.

Source files:

- [Card.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor)
- [Card.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor.cs)
- [Card.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Card/Card.razor.css)

## Styling and theme tokens

- `--palette-NeutralLight`
- `--palette-NeutralLighter`
- `--palette-NeutralQuaternaryAlt`
- `--palette-NeutralTertiaryAlt`
- `--palette-ThemeLighter`
- `--palette-ThemeLighterAlt`
- `--palette-ThemePrimary`
- `--semanticColors-BodyBackground`
- `--semanticColors-BodyBackgroundChecked`
- `--semanticColors-BodyBackgroundHovered`
- `--semanticColors-FocusBorder`
- `--semanticColors-InputBorder`
- `--semanticTextColors-BodyText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

A plain card is a div; with AriaLabel it is a role="group" with that name. With OnClick or IsSelectable it is a role="button" tab stop that Enter and Space activate, with aria-pressed when selectable and aria-disabled when Disabled. Without AriaLabel all of its text becomes the buttons name, so name clickable cards. The focus outline uses FocusBorder.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- Setting OnClick or IsSelectable makes the whole card a role="button" tab stop; Enter and Space click it only while the card itself has focus.
- Clicks on buttons or links inside a clickable card also reach the cards OnClick; avoid nesting interactive content in a clickable card, or stop propagation in it.
- IsSelected only shows a check when IsSelectable is true; bind it with @bind-IsSelected.
- Disabled only affects a clickable or selectable card; it dims the card and ignores clicks.
- Width is a CSS string; by default the card fills its container.
- Image is a RenderFragment, not a URL. Images inside it are sized to cover the area.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
