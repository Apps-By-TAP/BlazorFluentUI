# BlazorFluentUI — Blazor Components for WPF Developers

BlazorFluentUI by [Apps By TAP](https://github.com/Apps-By-TAP) is an open-source Blazor component library for WPF developers moving to the web. Build Blazor Server and WebAssembly applications with familiar WPF-style APIs, strongly typed data binding, and [Fluent UI](https://developer.microsoft.com/en-us/fluentui)-inspired controls and themes.

Use native Razor components with familiar concepts such as `ItemsSource`, `SelectedItem`, and `IsChecked`. Start with the [WPF-to-Blazor migration guide](docs/wpf-to-blazor.md) for examples and component equivalents.

## WPF-Style API Design

This library was **purpose-built for WPF developers transitioning to the web**. It intentionally uses WPF-style parameter names rather than standard Blazor conventions. This makes components feel familiar to developers coming from WPF, Silverlight, or UWP backgrounds.

### Data Binding

Blazor's `@bind-*` syntax connects a component's bindable parameter to its change callback. The parameter names reflect each component's API:

| Components | Parameters | Binding |
|---|---|---|
| **Toggle**, **CheckBox** | `IsChecked` + `IsCheckedChanged` | `@bind-IsChecked="@_value"` |
| **DropDown**, **SplitButton**, **ChoiceGroup** | `SelectedItem` + `SelectedItemChanged` | `@bind-SelectedItem="@_value"` |
| **TextField** | `Value` + `ValueChanged` | `@bind-Value="@_value"` |
| **SpinButton** | `WholeValue` + `WholeValueChanged` or `DecimalValue` + `DecimalValueChanged` | `@bind-WholeValue="@_quantity"` or `@bind-DecimalValue="@_decimal"` |
| **DatePicker**, **Calendar** | `SelectedDate` + `SelectedDateChanged` | `@bind-SelectedDate="@_date"` |
| **BlankDropDown**, **Dialog**, **Panel**, **ContextualMenu**, **Tooltip**, **MessageBar** | `IsOpen` + `IsOpenChanged` | `@bind-IsOpen="@_open"` |
| **SearchBox** | `Value` + `ValueChanged` | `@bind-Value="@_query"` |

### Why the Difference?

Standard Blazor components use `Value`/`ValueChanged`, which works well when the underlying value is a single primitive. But for components like a Toggle or DropDown, `IsChecked` and `SelectedItem` are more semantically meaningful. The library prioritizes developer clarity over Blazor convention.

## Features

- **20+ reusable UI components** — buttons, text fields, dropdowns, modals, toggles, spinners, and more
- **Light and Dark theme support** — a built-in theming system that uses CSS custom properties with full palette, semantic color, and semantic text color tokens
- **Generic components** — `DropDown<T>` and other components support generic type parameters for strongly typed data binding
- **Two-way data binding** — components follow Blazor conventions with `EventCallback` parameters for seamless binding
- **Form validation** — integrates with Blazor's `EditForm` and validation infrastructure
- **Office Fabric icons** — over 100 icons from the Office Fabric icon set are available through the `Icon` component
- **Input masking** — the `TextField` component supports regex-based input masks via JavaScript interop
- **Date selection** — `DatePicker` and `Calendar` with date limits, blackout dates, culture-aware formats, keyboard support, and `EditForm` validation
- **Responsive modal and callout system** — with light-dismiss behavior and automatic z-index layering
- **Overlays with keyboard support** — `Dialog`, `Panel`, `ContextualMenu`, and `Tooltip` move and trap focus, close on Escape, and return focus when they close; `IDialogService` shows confirm and alert dialogs from code

## Components

| Component | Description |
|---|---|
| **Button** | Multiple variants — `DefaultButton`, `CompoundButton`, `IconButton`, `SplitButton`, `NavButton`, `HyperLinkButton`, and more |
| **TextField** | Single-line and multi-line text input with character limits, placeholder text, input masks, and multiple input types |
| **DropDown** | Generic dropdown (`DropDown<T>`) with single and multi-select modes, grouped items with headers, and custom item templates |
| **CheckBox** | Checkbox with configurable label positioning (start or end) |
| **CheckboxGroup** | Groups multiple checkboxes with horizontal or vertical layout; optionally renders as toggle switches |
| **ChoiceGroup** | Radio button group for single-selection scenarios |
| **Toggle** | Binary toggle switch with inline or stacked label |
| **SpinButton** | Numeric spinner for integer or decimal values with configurable suffix and rounding |
| **DatePicker** | Text box with a drop-down calendar: type or pick a date, with limits, blackout dates, and form validation |
| **Calendar** | Always-visible date grid with month, year, and decade views |
| **Modal** | Dialog window with header, close button, light-dismiss support, and configurable width |
| **Callout** | Overlay panel for contextual content |
| **Dialog** | Modal window for short decisions, plus `IDialogService` and `DialogHost` for confirm and alert prompts from code |
| **Panel** | Sheet that slides in from the right or left edge, with a scrolling body and pinned footer |
| **ContextualMenu** | Right-click or button drop-down menu with icons, check items, dividers, headers, links, and submenus |
| **Tooltip** | Short description shown on hover or keyboard focus |
| **CommandBar** | Toolbar of commands that moves what does not fit into a "more" menu |
| **Breadcrumb** | Path of links that folds its middle steps when they do not fit |
| **SearchBox** | Search box with a clear button, Enter to search and optional search-as-you-type |
| **ProgressBar** | WPF-style progress bar (`Value`, `Minimum`, `Maximum`, `IsIndeterminate`) |
| **Toast** | Configurable notifications from code through `IToastService` and `ToastHost`: position, timeouts, progress bar, pause on hover, queueing, custom components |
| **MessageBar** | Banner for info, success, warning, and error messages, with actions and a dismiss button |
| **Expander** | Collapsible section with header and chevron indicator |
| **Tabs** | Tabbed content container with scrollable tab panels |
| **TreeMenu** | Hierarchical menu built from branch components |
| **Icon** | Renders Office Fabric icons by type via the `IconTypes` enum |
| **Label** | Simple text label |
| **Persona** | Displays a user's avatar (initials-based), name, and title |
| **Spinner** | Loading indicator in multiple sizes and label positions |
| **Chip / ChipSet** | Chip input component for tag-like selections |
| **FloatingActionButton** | Floating action button |
| **BottomNavigationBar** | Mobile-style bottom navigation bar |
| **FitText** | Automatically scales text to fit its container |
| **LightDismiss** | Backdrop overlay used internally by modals and dropdowns |

## Quick Start

1. Add a reference to the `AppsByTAP.BlazorFluentUI.Components` project.

2. Register the theme provider in your `Program.cs` or `Startup.cs`:

   ```csharp
   using AppsByTAP.BlazorFluentUI.Components.Theme.Models;
   using AppsByTAP.BlazorFluentUI.Components.Theme.Themes.Light;

   // Scoped keeps each Blazor Server circuit's theme independent.
   builder.Services.AddScoped<IThemeProvider>(_ => new ThemeProvider(new LightThemePalette()));
   ```

   In WebAssembly, a singleton is application-local and may also be used. See [Getting Started](docs/OKF/getting-started.md) for details.

3. Wrap your application content with the `Theme` component in your root layout:

   ```razor
   @using AppsByTAP.BlazorFluentUI.Components.Theme

   <Theme>
       @Body
   </Theme>
   ```

4. Add the required CSS to your `_Host.cshtml` or `index.html`:

   ```html
   <link href="_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css" rel="stylesheet" />
   <!-- Your app's scoped CSS bundle, which includes the component styles -->
   <link href="MyApp.styles.css" rel="stylesheet" />
   ```

5. Use components in your Razor pages:

   ```razor
   @using AppsByTAP.BlazorFluentUI.Components.Button
   @using AppsByTAP.BlazorFluentUI.Components.TextField
   @using AppsByTAP.BlazorFluentUI.Components.DatePicker

   <DefaultButton Text="Click Me" OnClick="HandleClick" IsPrimary="true" />
   <TextField Label="Name" @bind-Value="name" PlaceHolder="Enter your name" />
   <DatePicker Label="Start date" @bind-SelectedDate="startDate" />

   @code {
       private string name = "";
       private DateTime? startDate;
       private Task HandleClick() => Task.CompletedTask;
   }
   ```

## Documentation

The source-verified [OKF knowledge bundle](docs/OKF/index.md) is the canonical documentation for people and coding agents.

- [Getting Started](docs/OKF/getting-started.md) - installation, project setup, services, and assets
- [WPF to Blazor Migration Guide](docs/wpf-to-blazor.md) - component equivalents, binding, and a practical Razor example
- [Component Index](docs/OKF/components/) - a dedicated contract page for every compiled component
- [Theme Reference](docs/OKF/components/theme.md) - palette creation, runtime switching, and all 141 generated CSS variables
- [0.1.0 Migration](docs/OKF/references/migration-0.1.0.md) - corrected public symbol and token names

## Project Structure

```
BlazorFluentUI/
├── AppsByTAP.BlazorFluentUI.PlayGround/
│   ├── AppsByTAP.BlazorFluentUI.Components/   # Core component library (net8.0)
│   │   ├── BaseComponent/                     # Shared base classes
│   │   ├── Button/                            # Button components
│   │   ├── TextField/                         # Text input components
│   │   ├── DropDown/                          # Dropdown components
│   │   ├── DatePicker/                        # DatePicker and Calendar
│   │   ├── CheckBox/                          # Checkbox component
│   │   ├── CheckboxGroup/                     # Checkbox group component
│   │   ├── ChoiceGroup/                       # Radio button group
│   │   ├── Toggle/                            # Toggle switch
│   │   ├── SpinButton/                        # Numeric spinner
│   │   ├── Modal/                             # Modal dialog
│   │   ├── Callout/                           # Callout overlay
│   │   ├── Expander/                          # Collapsible section
│   │   ├── Tabs/                              # Tab container
│   │   ├── TreeMenu/                          # Hierarchical menu
│   │   ├── Icon/                              # Fabric icons
│   │   ├── Label/                             # Text label
│   │   ├── Persona/                           # User profile display
│   │   ├── Spinner/                           # Loading spinner
│   │   ├── Chip/                              # Chip/tag component
│   │   ├── FloatingActionButton/              # FAB component
│   │   ├── BottomNavigationBar/               # Bottom nav bar
│   │   ├── FitText/                           # Auto-fit text
│   │   ├── LightDismiss/                      # Backdrop overlay
│   │   ├── Forms/                             # Form validation support
│   │   ├── Theme/                             # Theming system
│   │   ├── Common/                            # Shared enums and utilities
│   │   └── wwwroot/                           # Static assets (CSS, JS)
│   ├── AppsByTAP.BlazorFluentUI.Components.Tests/  # xunit tests for the date logic
│   └── AppsByTAP.BlazorFluentUI.PlayGround.sln
├── docs/                                      # Documentation
├── LICENSE                                    # MIT License
└── README.md
```

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A Blazor Server or Blazor WebAssembly project

## License

This project is licensed under the [MIT License](LICENSE).
