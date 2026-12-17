---
type: Blazor Component
title: "Skeleton"
description: "Placeholder shapes shown while content loads; wraps the real content and swaps to it when IsLoading is false."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.Skeleton.Skeleton"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor"
    title: "Skeleton Razor source"
---

# Skeleton

Placeholder shapes shown while content loads; wraps the real content and swaps to it when IsLoading is false.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.Skeleton`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.Skeleton.Skeleton`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `Animation` | `SkeletonAnimation` | `SkeletonAnimation.Wave` | No | `-` | `Skeleton` | Wave, Pulse or None. |
| `ChildContent` | `RenderFragment` | `null` | No | `-` | `Skeleton` | The real content, shown once IsLoading is false. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `Height` | `string` | `null` | No | `-` | `Skeleton` | CSS height; 16px rectangle, the width for a circle, 12px per text line. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `IsLoading` | `bool` | `true` | No | `-` | `Skeleton` | True shows the placeholder; false shows ChildContent. |
| `Lines` | `int` | `1` | No | `-` | `Skeleton` | Number of text lines for the Text shape. |
| `LoadingLabel` | `string` | `"Loading"` | No | `-` | `Skeleton` | Visually hidden text read while loading. |
| `Shape` | `SkeletonShape` | `SkeletonShape.Rectangle` | No | `-` | `Skeleton` | Rectangle, Circle or Text. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `Template` | `RenderFragment` | `null` | No | `-` | `Skeleton` | Custom placeholder markup shown instead of Shape. |
| `Width` | `string` | `null` | No | `-` | `Skeleton` | CSS width; 100% by default, 32px for a circle. |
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
<Skeleton Shape="SkeletonShape.Text" Lines="3" />
```

Configured/composed:

```razor
<Skeleton IsLoading="@loading" Animation="SkeletonAnimation.Pulse" LoadingLabel="Loading profile">
    <Template>
        <Skeleton Shape="SkeletonShape.Circle" Width="48px" />
        <Skeleton Shape="SkeletonShape.Text" Lines="2" Width="60%" />
    </Template>
    <ChildContent>
        <Persona FirstName="@user.First" LastName="@user.Last" Title="@user.Role" />
    </ChildContent>
</Skeleton>
```

## Rendered structure

- HTML elements observed in the Razor source: `div`, `span`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `SkeletonAnimation`
- `SkeletonShape`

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

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.

Source files:

- [Skeleton.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor)
- [Skeleton.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor.cs)
- [Skeleton.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/Skeleton/Skeleton.razor.css)

## Styling and theme tokens

- `--palette-NeutralLight`
- `--palette-NeutralLighter`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

While loading, the root has aria-busy="true" and a visually hidden LoadingLabel; the shapes are aria-hidden. Once IsLoading is false only ChildContent is rendered. The animation stops for prefers-reduced-motion.

## Exceptions

No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.

## Gotchas and current limitations

- IsLoading defaults to true, so a Skeleton used on its own is always a placeholder; set it to false to show ChildContent.
- Template wins over Shape. Skeletons nested in a Template take their own Shape, Animation and size.
- Width and Height are CSS strings. A circle defaults to 32px and its Height follows Width unless set.
- Lines only applies to the Text shape; with several lines the last one is 60% wide.
- Animation stops for users who prefer reduced motion.
- LoadingLabel is read by screen readers once per Skeleton; nested Skeletons in a Template are hidden from them.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
