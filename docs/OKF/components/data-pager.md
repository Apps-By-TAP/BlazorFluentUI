---
type: Blazor Component
title: "DataPager"
description: "Page navigation and an optional page-size picker for a PaginationState shared with a DataGrid, as Silverlight's DataPager."
resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "AppsByTAP.BlazorFluentUI.Components.DataPager.DataPager"
component_source: "AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor"
generic_parameters: []
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor"
    title: "DataPager Razor source"
---

# DataPager

Page navigation and an optional page-size picker for a PaginationState shared with a DataGrid, as Silverlight's DataPager.

## Contract

- Namespace: `AppsByTAP.BlazorFluentUI.Components.DataPager`
- Compiled type: `AppsByTAP.BlazorFluentUI.Components.DataPager.DataPager`
- Base type: `BaseComponentViewModel`
- Intended level: consumer-facing component.

### Generic type parameters

None.

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

<!-- parameters:start -->
| Name | Type | Default | Required | Binding | Declared by | Notes |
|---|---|---|---|---|---|---|
| `AriaLabel` | `string` | `"Pagination"` | No | `-` | `DataPager` | Accessible name used when there is no visible title. |
| `AutoEllipsis` | `bool` | `false` | No | `-` | `DataPager` | Shows â€¦ on outer numbered buttons when more pages exist. |
| `ClassName` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Additional CSS class string inherited from the library base type. |
| `DisplayMode` | `PagerDisplayMode` | `PagerDisplayMode.FirstLastPreviousNextNumeric` | No | `-` | `DataPager` | Month, year, or decade view. |
| `FirstPageAriaLabel` | `string` | `"First page"` | No | `-` | `DataPager` | Accessible name of the first-page button. |
| `ID` | `string` | `""` | No | `-` | `BaseComponentViewModel` | DOM id; required by masking features. |
| `LastPageAriaLabel` | `string` | `"Last page"` | No | `-` | `DataPager` | Accessible name of the last-page button. |
| `NextPageAriaLabel` | `string` | `"Next page"` | No | `-` | `DataPager` | Accessible name of the next-page button. |
| `NumericButtonCount` | `int` | `5` | No | `-` | `DataPager` | Most numbered page buttons shown at once. |
| `PageAriaLabelFormat` | `string` | `"Page {0}"` | No | `-` | `DataPager` | Accessible name of a numbered button; {0} is the page. |
| `PageIndexChanged` | `EventCallback<int>` | `default` | No | `-` | `DataPager` | Invoked after the user moves to another page, with the zero-based index; not a binding pair. |
| `PageLabelFormat` | `string` | `"Page {0} of {1}"` | No | `-` | `DataPager` | Page label format: {0} page, {1} page count. |
| `PageSizeLabel` | `string` | `"Rows per page"` | No | `-` | `DataPager` | Label of the page-size picker. |
| `PageSizeOptions` | `IEnumerable<int>` | `null` | No | `-` | `DataPager` | Page sizes offered in a picker; null hides it. |
| `PreviousPageAriaLabel` | `string` | `"Previous page"` | No | `-` | `DataPager` | Accessible name of the previous-page button. |
| `Source` | `PaginationState` | `null` | Yes | `-` | `DataPager` | The PaginationState shared with a DataGrid. |
| `Style` | `string` | `""` | No | `-` | `BaseComponentViewModel` | Inline CSS appended to the component root. |
| `SummaryFormat` | `string` | `"{0}–{1} of {2}"` | No | `-` | `DataPager` | Summary format: {0} first, {1} last, {2} count. |
| `SummaryTemplate` | `RenderFragment<PaginationState>` | `null` | No | `-` | `DataPager` | Replaces the item summary. |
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
<DataPager Source="paging" />
```

Configured/composed:

```razor
<DataPager Source="paging" DisplayMode="PagerDisplayMode.FirstLastPreviousNextNumeric" NumericButtonCount="7"
           AutoEllipsis="true" PageSizeOptions="pageSizes" PageIndexChanged="OnPageChanged">
    <SummaryTemplate>@context.ItemCount rows</SummaryTemplate>
</DataPager>
```

## Rendered structure

- HTML elements observed in the Razor source: `button`, `div`, `nav`, `span`.
- Composed component elements observed in the Razor source: `DropDown`, `Icon`.
- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.

## Associated types

- `EventCallback<int>`
- `IEnumerable<int>`
- `PagerDisplayMode`
- `PaginationState`
- `RenderFragment<PaginationState>`

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

- Lifecycle methods implemented by this component: `Dispose`, `OnParametersSet`.
- The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.

- `PageIndexChanged` (`EventCallback<int>`) is invoked with `Source.PageIndex`.

## Rendering, services, and assets

Injected services:

None.

JavaScript modules:

None.

Static asset contract:

- CSS isolation inputs: `AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor.css`. They are bundled by the Razor class library build.
- No direct JavaScript module import is observable in this component source.
- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.

Source files:

- [DataPager.razor](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor)
- [DataPager.razor.cs](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor.cs)
- [DataPager.razor.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/DataPager/DataPager.razor.css)

## Styling and theme tokens

- `--palette-ThemePrimary`
- `--semanticColors-ButtonBackgroundHovered`
- `--semanticColors-ButtonBackgroundPressed`
- `--semanticColors-FocusBorder`
- `--semanticTextColors-BodySubtext`
- `--semanticTextColors-BodyText`
- `--semanticTextColors-ButtonText`
- `--semanticTextColors-DisabledText`

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

The pager is a nav landmark named by AriaLabel. Every control is a native button with an accessible name; the current page has aria-current="page", and unavailable buttons are disabled. The "Page x of y" label is a polite live region.

## Exceptions

- Explicit source throw: `InvalidOperationException($"{nameof(DataPager)} requires a {nameof(Source)}.")`.

## Gotchas and current limitations

- Renders nothing until Source.ItemCount is known, which happens after the linked grid first loads (or after you call SetItemCountAsync yourself).
- Several pagers and one grid can share a PaginationState.
- PageSizeOptions renders the library DropDown; choosing a size keeps the first visible item on screen.
- AutoEllipsis shows "â€¦" on the outer numbered buttons; they still go to the page they stand for.

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
