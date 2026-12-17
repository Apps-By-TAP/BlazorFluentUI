# Moving from WPF to Blazor with BlazorFluentUI

BlazorFluentUI by Apps By TAP helps WPF developers build web interfaces using native Razor components and familiar names such as `ItemsSource`, `SelectedItem`, and `IsChecked`. It targets .NET 8 and can be used with Blazor Server or WebAssembly. It does not run XAML: plan to rewrite views in Razor and move desktop-specific integrations to web-compatible services.

## Start a migration

1. Create a .NET 8 Blazor application and add a reference to the component project. Follow [Getting started](OKF/getting-started.md) to register the theme provider, load static assets, and wrap the application in `Theme`.
2. Identify the screens and view-model state to move first. Keep portable business logic in .NET classes and replace desktop-only APIs with services suitable for the browser or server.
3. Rewrite each view as a Razor component, connect its state with Blazor binding, and verify the behavior in the chosen hosting model. Browser permissions, navigation, keyboard handling, and layout can differ from WPF.

## WPF control equivalents

These are starting points, not drop-in replacements. Check each component reference for its exact parameters and limitations.

| WPF concept | BlazorFluentUI starting point | Binding or usage |
|---|---|---|
| TextBox | [TextField](OKF/components/text-field.md) | `@bind-Value` |
| CheckBox | [CheckBox](OKF/components/check-box.md) or [Toggle](OKF/components/toggle.md) | `@bind-IsChecked` |
| ComboBox | [DropDown](OKF/components/drop-down.md) | `ItemsSource` is a `List<TItem>`; use `@bind-SelectedItem` for single selection |
| DatePicker | [DatePicker](OKF/components/date-picker.md) | `@bind-SelectedDate` uses `DateTime?` |
| Button | [DefaultButton](OKF/components/default-button.md) | Handle `OnClick` with a Blazor callback |
| Numeric input | [SpinButton](OKF/components/spin-button.md) | Bind `WholeValue` or `DecimalValue` for the selected mode |

## Replace XAML binding with Razor

In WPF, bindings resolve against a data context and use WPF's property-change mechanisms. In Razor, a component renders from its C# state; `@bind-Property` supplies the matching `PropertyChanged` callback. The following page uses a model directly, which can also be replaced by a suitable view-model instance.

```razor
@page "/migration-example"
@using AppsByTAP.BlazorFluentUI.Components.TextField
@using AppsByTAP.BlazorFluentUI.Components.Toggle
@using AppsByTAP.BlazorFluentUI.Components.DropDown

<TextField Label="Name" @bind-Value="name" />
<Toggle Label="Receive updates" @bind-IsChecked="receiveUpdates" />
<DropDown TItem="string" Label="Department" ItemsSource="@departments"
          @bind-SelectedItem="department" />

<p>@name — @department</p>
<p>Updates enabled: @receiveUpdates</p>

@code {
    private string name = "";
    private bool receiveUpdates;
    private List<string> departments = new() { "Engineering", "Sales", "Support" };
    private string department = "Engineering";
}
```

Add the theme and assets described in [Getting started](OKF/getting-started.md) before using the page. Component events normally trigger a render; when state changes outside Blazor's event flow, dispatch the update to the renderer and request a render as appropriate. WPF `INotifyPropertyChanged` does not by itself establish a Razor binding or guarantee a component re-render.

For selection, the generic argument is `TItem`, and `ItemsSource` expects a `List<TItem>`. For a numeric input, use `@bind-WholeValue` or `@bind-DecimalValue`, not `@bind-Value`. The [architecture and binding guide](OKF/architecture-and-binding.md) explains callbacks and composition, and the [public supporting types](OKF/references/public-types.md) list exact enum and model names.

## Plan for the web

Razor combines HTML-like markup, components, and C# instead of XAML's visual tree. Use CSS and the documented [theme tokens](OKF/components/theme.md) for appearance, and validate layouts at browser sizes. Blazor event callbacks replace WPF routed events and commands where appropriate; existing view-model methods can still contain the application's behavior. Review each control's accessibility and interaction notes, and test keyboard, validation, and interactive behavior in a browser.
