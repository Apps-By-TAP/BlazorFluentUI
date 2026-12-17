---
type: API Reference
title: Static assets and JavaScript interop
description: Required Razor class library assets, importing components, and runtime failure modes.
tags: [blazor, static-assets, javascript, icons, masking]
status: stable
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: source-paths-and-links
sources:
  - id: assets
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/wwwroot"
    title: Component static assets
---

# Static assets and JavaScript interop

## Host-loaded asset

The host must load [fabric-icons-inline.css](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/wwwroot/css/fabric-icons-inline.css) from `_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`. `Icon` maps `IconTypes.ToString()` directly to an `ms-Icon--{name}` class; a missing stylesheet produces blank icons without a C# error. `Calendar`, `DatePicker`, `ContextualMenu`, `Dialog`, `MessageBar`, and `Panel` use it for their buttons and glyphs; `MessageBar` and toasts draw their status icons as inline SVG.

## Component styles

Component `.razor.css` files reach the browser through the host application's scoped CSS bundle, which imports the library's bundle. Link it in the host page, replacing the name with the host assembly's name:

```html
<link href="MyApp.styles.css" rel="stylesheet" />
```

Without it, components render unstyled and `LightDismiss` has no size, so outside clicks do not close overlays, including the DatePicker calendar and ContextualMenu.


## Dynamically imported modules

| Module | Consumers | Purpose and requirements |
|---|---|---|
| `BlankDropDown.js` | BlankDropDown | Dropdown DOM positioning/measurement. |
| `Calendar.js` | Calendar | Stops arrow and page keys from scrolling and moves focus to the active cell. |
| `Callout.js` | Callout | Anchors the overlay to `TargetID`; the target must exist. |
| `ContextualMenu.js` | ContextualMenu | Places the menu and submenus with fixed positioning next to `TargetID` or the parent item, follows scrolling and resizing, moves focus with the arrow, Home, and End keys, and returns focus on close. |
| `DataGrid.js` | DataGrid (through the internal `DataGridInterop` helper) | Arrow-key cell navigation with one roving tab stop, column resizing by drag, header drag-and-drop reordering, sticky offsets for frozen columns (a `<style>` element in `document.head` per grid), auto-fit measuring, auto page size from the grid height, the column options popup (fixed positioning, Escape and outside click close it), and scrolling to a row. |
| `DatePicker.js` | DatePicker | Flips or right-aligns the popup, moves focus into it, and keeps Tab inside. |
| `DropDown.js` | DropDown (IsEditable only) | Keeps the arrow and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted item into view. |
| `TimePicker.js` | TimePicker | Keeps the arrow, F4, and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted time into view. |
| `FitText.js` | FitText | Measures the element and calls back with bounds. |
| `HyperLinkButton.js` | HyperLinkButton | Registers busy-animation CSS; current code also invokes browser `eval`. |
| `Mask.js` | both TextField variants | Applies a mask by DOM `ID`; missing ID throws after first render. |
| `Modal.js` | Modal | Modal client behavior and sizing. |
| `Overflow.js` | CommandBar, Breadcrumb (through the internal `OverflowInterop` helper) | Measures a hidden copy of the items with a ResizeObserver and reports how many fit; also gives CommandBar its arrow-key toolbar navigation. |
| `Overlay.js` | Dialog, Panel, Popover with `TrapFocus` (through the internal `OverlayInterop` helper) | Moves focus into the surface, keeps Tab inside it, locks page scrolling (counted, so nested overlays work), and returns focus on close. |
| `Popover.js` | Popover | Places the surface with fixed positioning, flips it to the opposite side when there is no room, positions the beak, follows scrolling and resizing, sets `aria-expanded` on the trigger, and reports pointer presses outside the popover for light dismiss. |
| `Tooltip.js` | Tooltip | Places the bubble with fixed positioning, flips it to the opposite side when there is no room, positions the beak, and follows scrolling and resizing. |

The import URLs begin with `./_content/AppsByTAP.BlazorFluentUI.Components/js/`. Static web assets must therefore be enabled and served under the assembly name. JavaScript-dependent behavior does not run during prerendering until an interactive render is available.

## Mask dependency

[Mask.js](../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components/wwwroot/js/Mask.js) loads the bundled `IMask.min.js` on first use, from the same folder, so the host page needs no script tag for it. A mask is only applied on first render. Changing `Mask` or `ID` later does not reinitialize it in current source.

## Failure diagnosis

- Browser 404 under `_content/...`: confirm the component project/package reference and static web asset middleware.
- Blank Fabric icon: confirm the stylesheet link and exact `IconTypes` member.
- JS exception finding an element: supply a stable `ID`/`TargetID` and render the target before opening the component.
- Prerender interop exception: defer opening or masking until the interactive render.
