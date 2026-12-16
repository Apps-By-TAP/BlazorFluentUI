# Component Catalog — AppsByTAP.BlazorFluentUI

Detailed API reference for every component in the library.

---

## Button Components

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Button`

All button components inherit from `ButtonBaseParameters` which extends `BaseComponentViewModel`.

### Shared Button Parameters (ButtonBaseParameters)

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Text` | `string` | — | Button label text |
| `IsPrimary` | `bool` | `false` | Primary (filled) vs secondary (outlined) style |
| `OnClick` | `EventCallback<MouseEventArgs>` | — | Click handler |
| `OnClickStopPropagation` | `bool` | `false` | Prevent click from bubbling to parent |
| `Icon` | `IconTypes` | — | Icon displayed before text |
| `Disabled` | `bool` | `false` | Disable the button |
| `ShowIsBusy` | `bool` | `false` | Show a loading spinner in the button |
| `SecondaryText` | `string` | — | Subtitle text (CompoundButton only) |

### DefaultButton

Standard Fluent UI button.

```razor
<DefaultButton Text="Click Me" IsPrimary="true" OnClick="HandleClick" />
<DefaultButton Text="With Icon" Icon="IconTypes.CheckMark" OnClick="HandleClick" />
<DefaultButton Text="Disabled" Disabled="true" />
<DefaultButton Text="Busy" ShowIsBusy="true" OnClick="HandleClick" />
```

### CompoundButton

Button with primary and secondary (subtitle) text.

```razor
<CompoundButton Text="Primary Text" SecondaryText="Secondary description" IsPrimary="true" OnClick="HandleClick" />
```

### IconButton

Shows only an icon, no text.

```razor
<IconButton Icon="IconTypes.Delete" OnClick="HandleDelete" />
<IconButton Icon="IconTypes.Edit" Disabled="true" />
```

### SplitButton

Button with a dropdown for additional options.

```razor
<SplitButton TItem="string" Width="200px"
    ItemsSource="options" @bind-SelectedItem="selectedOption" OnClick="HandleClick" />

@code {
    private List<string> options = new() { "Option A", "Option B", "Option C" };
    private string selectedOption = "";
}
```

### HyperLinkButton

Button styled as a text hyperlink.

```razor
<HyperLinkButton Text="Learn more" OnClick="HandleClick" />
```

### NavButton

Navigation-oriented button.

```razor
<NavButton Text="Go To Settings" OnClick="Navigate" />
```

### PostButton

Button for POST-style actions.

```razor
<PostButton Text="Submit" OnClick="HandleSubmit" />
```

### TemplateButton

Fully templated button with custom child content.

```razor
<TemplateButton OnClick="HandleClick">
    <div style="display:flex;align-items:center;">
        <Icon IconType="IconTypes.Mail" />
        <span>Custom Content</span>
    </div>
</TemplateButton>
```

---

## TextField

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.TextField`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string` | — | Current text value |
| `ValueChanged` | `EventCallback<string>` | — | Two-way binding callback |
| `Label` | `string` | — | Label above the field |
| `IsMultiLine` | `bool` | `false` | Render as textarea |
| `Width` | `string` | — | CSS width (e.g., `"300px"`, `"100%"`) |
| `MaxWidth` | `string` | — | CSS max-width |
| `Height` | `string` | — | CSS height (multiline) |
| `PlaceHolder` | `string` | — | Placeholder text |
| `DisplayBorder` | `bool` | `true` | Show border |
| `Mask` | `string` | — | Input mask pattern (uses IMask.js). `0` = digit, `a` = letter |
| `Type` | `TextFieldType` | `text` | Input type: `text`, `number`, `tel`, `email`, `password` |
| `CharacterLimit` | `int` | — | Max character count (shows counter) |
| `Step` | `string` | — | Step for number type |
| `OnBlur` | `EventCallback<FocusEventArgs>` | — | Fires when field loses focus |
| `Class` | `string` | — | CSS class |

```razor
<!-- Basic text field -->
<TextField Label="Name" @bind-Value="name" PlaceHolder="Enter name" />

<!-- Phone mask -->
<TextField ID="phone" Mask="(000)000-0000" />

<!-- Password -->
<TextField Type="TextFieldType.password" Label="Password" @bind-Value="password" />

<!-- Multi-line with character limit -->
<TextField Label="Notes" IsMultiLine="true" PlaceHolder="Write here" CharacterLimit="500" />

<!-- Controlled width -->
<TextField Label="Code" Width="100px" MaxWidth="200px" />
```

---

## DropDown

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.DropDown`

### DropDown\<T\>

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ItemsSource` | `IList<T>` | — | Items to display |
| `SelectedItem` | `T` | — | Currently selected item |
| `SelectedItemChanged` | `EventCallback<T>` | — | Selection changed callback |
| `SelectedItems` | `IList<T>` | — | Multi-select selected items |
| `SelectedItemsChanged` | `EventCallback<IList<T>>` | — | Multi-select callback |
| `Label` | `string` | — | Label above dropdown |
| `Width` | `string` | `"300px"` | CSS width |
| `IsMultiSelect` | `bool` | `false` | Enable multi-select with checkboxes |
| `IsOpen` | `bool` | `false` | Programmatic open/close |
| `Disabled` | `bool` | `false` | Disable the dropdown |
| `ItemTemplate` | `RenderFragment<T>` | — | Custom item rendering |

```razor
<!-- Simple list of strings -->
<DropDown ItemsSource="fruits" @bind-SelectedItem="selectedFruit" Label="Pick a fruit" />

<!-- With DropDownItem for headers/groups -->
<DropDown ItemsSource="groupedItems" @bind-SelectedItem="selected" Label="Grouped" Width="200px" />

<!-- Multi-select -->
<DropDown ItemsSource="options" @bind-SelectedItem="selected"
    IsMultiSelect="true" @bind-SelectedItems="selectedList" />

<!-- Custom item template -->
<DropDown TItem="Person" ItemsSource="people" @bind-SelectedItem="selectedPerson">
    <ItemTemplate>
        <div>
            <strong>@context.Name</strong>
            <small>@context.Role</small>
        </div>
    </ItemTemplate>
</DropDown>
```

#### DropDownItem\<T\>

Wrapper for items with header support:

```csharp
List<DropDownItem<string>> items = new()
{
    new DropDownItem<string>("Fruits", DropDownItemType.Header),
    new DropDownItem<string>("Apple", DropDownItemType.Item),
    new DropDownItem<string>("Banana", DropDownItemType.Item),
    new DropDownItem<string>("Vegetables", DropDownItemType.Header),
    new DropDownItem<string>("Carrot", DropDownItemType.Item),
};
```

### BlankDropDown

Unstyled dropdown for fully custom rendering.

| Parameter | Type | Description |
|-----------|------|-------------|
| `DisplayInfo` | `RenderFragment` | What shows when closed |
| `Content` | `RenderFragment` | Dropdown content |
| `Disabled` | `bool` | Disable |
| `Width` | `string` | CSS width |

```razor
<BlankDropDown>
    <DisplayInfo>
        <span>Select something</span>
    </DisplayInfo>
    <Content>
        <ul>
            <li @onclick="() => Choose(1)">Option 1</li>
            <li @onclick="() => Choose(2)">Option 2</li>
        </ul>
    </Content>
</BlankDropDown>
```

---

## CheckBox

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.CheckBox`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Label` | `string` | — | Label text |
| `IsChecked` | `bool` | `false` | Checked state (supports `@bind-IsChecked`) |
| `BoxSide` | `BoxSide` | `Start` | `Start` = checkbox left, `End` = checkbox right |
| `OnChanged` | `EventCallback<CheckBoxChangedArgs>` | — | Change event with args |

```razor
<CheckBox Label="Accept terms" @bind-IsChecked="accepted" />
<CheckBox Label="Right-aligned" BoxSide="BoxSide.End" @bind-IsChecked="flag" />
```

---

## CheckboxGroup

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.CheckboxGroup`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ItemsSource` | `IList<T>` | — | Available items |
| `SelectedItems` | `IList<T>` | — | Selected items (supports `@bind-SelectedItems`) |
| `UseToggleSwitches` | `bool` | `false` | Render as toggle switches instead of checkboxes |
| `GroupDirection` | `GroupDirection` | `Vertical` | `Vertical` or `Horizontal` layout |
| `WrapItems` | `bool` | `false` | Wrap items when horizontal |
| `Label` | `string` | — | Group label |

```razor
<CheckboxGroup ItemsSource="options" @bind-SelectedItems="selected"
    Label="Choose toppings" GroupDirection="GroupDirection.Horizontal" />

<CheckboxGroup ItemsSource="prefs" @bind-SelectedItems="selectedPrefs"
    UseToggleSwitches="true" Label="Preferences" />
```

---

## ChoiceGroup

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.ChoiceGroup`

Radio-button-style single-select group. Generic `ChoiceGroup<T>` with `Choice<T>` children.

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `SelectedItem` | `T` | — | Currently selected value |
| `SelectedItemChanged` | `EventCallback<T>` | — | Selection callback |
| `Label` | `string` | — | Group label |
| `GroupDirection` | `GroupDirection` | `Vertical` | Layout direction |
| `Disabled` | `bool` | `false` | Disable all choices |

```razor
<ChoiceGroup T="string" @bind-SelectedItem="selectedSize" Label="Size">
    <Choice Value="@("S")">Small</Choice>
    <Choice Value="@("M")">Medium</Choice>
    <Choice Value="@("L")">Large</Choice>
</ChoiceGroup>
```

---

## Toggle

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Toggle`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Label` | `string` | — | Label text |
| `IsChecked` | `bool` | `false` | Toggle state (supports `@bind-IsChecked`) |
| `LabelIsInline` | `bool` | `false` | Show label beside toggle instead of above |

```razor
<Toggle @bind-IsChecked="enabled" />
<Toggle Label="Notifications" @bind-IsChecked="notificationsOn" />
<Toggle Label="Dark Mode" LabelIsInline="true" @bind-IsChecked="isDark" />
```

NOTE: Use fully-qualified `<AppsByTAP.BlazorFluentUI.Components.Toggle.Toggle />` if there's a naming conflict.

---

## SpinButton

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.SpinButton`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Type` | `SpinButtonType` | `Whole` | `Whole` (int) or `Decimal` |
| `WholeValue` | `int` | — | Integer value (when Type=Whole) |
| `DecimalValue` | `decimal` | — | Decimal value (when Type=Decimal) |
| `MinValue` | `decimal` | — | Minimum allowed value |
| `MaxValue` | `decimal` | — | Maximum allowed value |
| `Suffix` | `string` | — | Unit suffix (e.g., "cm", "px") |
| `Label` | `string` | — | Label text |
| `LabelPosition` | `LabelPosition` | `Above` | `Above`, `Left`, `Right`, `Below` |
| `IncrementAmount` | `decimal` | — | Step size |
| `RoundingPlaces` | `int` | — | Decimal places (Decimal type) |
| `TextFieldWidth` | `string` | — | Width of the numeric input |

```razor
<!-- Integer spinner -->
<SpinButton Label="Quantity" Type="SpinButtonType.Whole" @bind-WholeValue="qty"
    MinValue="0" MaxValue="100" />

<!-- Decimal with suffix -->
<SpinButton Label="Width" Type="SpinButtonType.Decimal" @bind-DecimalValue="width"
    Suffix="cm" RoundingPlaces="2" LabelPosition="LabelPosition.Left" />
```

Supports mouse wheel for increment/decrement.

---

## DatePicker and Calendar

Namespace: `AppsByTAP.BlazorFluentUI.Components.DatePicker`

### Shared Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `SelectedDate` | `DateTime?` | `null` | Chosen date (supports `@bind-SelectedDate`) |
| `DisplayDate` | `DateTime?` | `null` | Month shown (supports `@bind-DisplayDate`) |
| `DisplayDateStart` / `DisplayDateEnd` | `DateTime?` | `null` | Inclusive limits |
| `BlackoutDates` | `IEnumerable<CalendarDateRange>` | `null` | Days that cannot be chosen |
| `FirstDayOfWeek` | `DayOfWeek?` | `null` | Null follows the culture |
| `IsTodayHighlighted` | `bool` | `true` | Mark today |
| `Culture` | `CultureInfo` | `null` | Null uses the current culture |
| `Disabled` | `bool` | `false` | Disable the control |

### DatePicker

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Label` | `string` | — | Label above the box |
| `PlaceHolder` | `string` | `"Select a date"` | Empty-box text |
| `Width` | `string` | `"300px"` | CSS width |
| `SelectedDateFormat` | `DatePickerFormat` | `Long` | `Long` or `Short` |
| `IsDropDownOpen` | `bool` | `false` | Programmatic open/close (supports `@bind-IsDropDownOpen`) |
| `CalendarOpened` / `CalendarClosed` | `EventCallback` | — | Popup events |
| `DateValidationError` | `EventCallback<DatePickerDateValidationErrorEventArgs>` | — | Typed text was refused |

### Calendar

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `DisplayMode` | `CalendarMode` | `Month` | `Month`, `Year`, `Decade` (supports `@bind-DisplayMode`) |
| `OnDateActivated` | `EventCallback<DateTime>` | — | A day was chosen, even if already selected |

### Example

```razor
<DatePicker Label="Appointment"
            DisplayDateStart="DateTime.Today"
            BlackoutDates="holidays"
            @bind-SelectedDate="appointment" />

@code {
    private DateTime? appointment;

    private readonly List<CalendarDateRange> holidays = new()
    {
        new CalendarDateRange(new DateTime(2027, 1, 1)),
        new CalendarDateRange(new DateTime(2027, 12, 24), new DateTime(2027, 12, 26))
    };
}
```

---

## Dialog

Namespace: `AppsByTAP.BlazorFluentUI.Components.Dialog`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `IsOpen` | `bool` | `false` | Open state (supports `@bind-IsOpen`) |
| `Title` / `SubText` | `string` | — | Title and the message under it |
| `ChildContent` / `Footer` | `RenderFragment` | — | Body and action buttons |
| `IsBlocking` | `bool` | `false` | A click outside does not close it (Escape still does) |
| `IsAlert` | `bool` | `false` | `role="alertdialog"` |
| `ShowCloseButton` | `bool` | `false` | X button in the header |
| `MinWidth` / `MaxWidth` | `string` | `"288px"` / `"340px"` | CSS width limits |
| `OnDismiss` | `EventCallback` | — | Escape, X, or outside click |

`IDialogService` (register `builder.Services.AddScoped<IDialogService, DialogService>()` and render one `<DialogHost />`) offers `ConfirmAsync`, `AlertAsync`, and `ShowAsync(DialogOptions)`, each completing with `true` only for the confirm button.

```razor
<Dialog @bind-IsOpen="open" Title="Discard draft?" SubText="Your changes will be lost.">
    <Footer>
        <SubmitButton Text="Discard" IsPrimary="true" OnClick="Discard" />
        <SubmitButton Text="Cancel" OnClick="() => open = false" />
    </Footer>
</Dialog>

@code {
    // Or from code:
    async Task DeleteAsync() { if (await DialogService.ConfirmAsync("Delete?", "This cannot be undone.", "Delete", "Keep")) { /* ... */ } }
}
```

---

## Panel

Namespace: `AppsByTAP.BlazorFluentUI.Components.Panel`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `IsOpen` | `bool` | `false` | Open state (supports `@bind-IsOpen`) |
| `HeaderText` / `Header` | `string` / `RenderFragment` | — | Title; `Header` wins |
| `ChildContent` / `Footer` | `RenderFragment` | — | Scrolling body and pinned footer |
| `PanelSize` | `PanelSize` | `Small` | 340, 644, 940, 1366px, or `Custom` |
| `Width` | `string` | `"340px"` | Used only with `PanelSize.Custom` |
| `Position` | `PanelPosition` | `Right` | `Right` or `Left` |
| `IsBlocking` | `bool` | `true` | Dim and block the page, lock scrolling, trap Tab |
| `CanLightDismiss` | `bool` | `true` | A click outside closes it |
| `ShowCloseButton` | `bool` | `true` | X button in the header |
| `OnDismiss` | `EventCallback` | — | Close button, Escape, or outside click |

---

## ContextualMenu

Namespace: `AppsByTAP.BlazorFluentUI.Components.ContextualMenu`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Items` | `List<ContextualMenuItem>` | — | Entries |
| `ChildContent` | `RenderFragment` | — | Right-clicking it opens the menu at the pointer |
| `IsOpen` | `bool` | `false` | Open state (supports `@bind-IsOpen`) |
| `TargetID` | `string` | — | DOM id of the element it opens next to |
| `Placement` | `ContextualMenuPlacement` | `BottomStart` | Flips to stay in the window |
| `OnItemClick` | `EventCallback<ContextualMenuItem>` | — | After a command is chosen |
| `MinWidth` | `string` | `"180px"` | Minimum menu width |
| `AriaLabel` | `string` | — | Defaults to the target's label |

`ContextualMenuItem` properties: `Key`, `Text`, `SecondaryText`, `Icon`, `ItemType` (`Normal`, `Divider`, `Header`), `Disabled`, `CanCheck`, `IsChecked`, `Href`, `Target`, `SubMenuItems`, `Data`, `OnClick`.

```razor
@* Right-click menu *@
<ContextualMenu Items="items" OnItemClick="Chosen">
    <div tabindex="0">Right-click me</div>
</ContextualMenu>

@* Drop-down menu *@
<button type="button" id="file-menu" @onclick="() => open = !open">File</button>
<ContextualMenu TargetID="file-menu" Items="items" @bind-IsOpen="open" />
```

---

## Tooltip

Namespace: `AppsByTAP.BlazorFluentUI.Components.Tooltip`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment` | — | The element described |
| `Content` / `ContentTemplate` | `string` / `RenderFragment` | — | Tooltip text or markup; template wins |
| `Placement` | `TooltipPlacement` | `Top` | Flips when there is no room |
| `ShowDelay` / `HideDelay` | `int` | `300` / `150` | Milliseconds |
| `IsOpen` | `bool` | `false` | Supports `@bind-IsOpen` |
| `Disabled` | `bool` | `false` | Never show |
| `MaxWidth` | `string` | `"364px"` | Bubble max width |

```razor
<Tooltip Content="Save your changes"><SubmitButton Text="Save" /></Tooltip>
```

---

## MessageBar

Namespace: `AppsByTAP.BlazorFluentUI.Components.MessageBar`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment` | — | The message |
| `MessageBarType` | `MessageBarType` | `Info` | `Info`, `Error`, `Blocked`, `SevereWarning`, `Success`, `Warning` |
| `Actions` | `RenderFragment` | — | Buttons shown with the message |
| `IsMultiline` | `bool` | `true` | `false` keeps one line |
| `Truncated` | `bool` | `false` | One line with an expand button |
| `IsOpen` | `bool` | `true` | Supports `@bind-IsOpen` |
| `CanDismiss` | `bool` | `false` | Close button |
| `OnDismiss` | `EventCallback` | — | User closed the bar |

```razor
<MessageBar MessageBarType="MessageBarType.Error" CanDismiss="true" @bind-IsOpen="showError">
    The server could not be reached.
</MessageBar>
```

---

## CommandBar

Namespace: `AppsByTAP.BlazorFluentUI.Components.CommandBar` (items are `ContextualMenuItem` from `.ContextualMenu`)

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Items` | `List<ContextualMenuItem>` | — | Commands at the start; overflow from the end |
| `OverflowItems` | `List<ContextualMenuItem>` | — | Always in the "…" menu |
| `FarItems` | `List<ContextualMenuItem>` | — | Commands at the end; never overflow |
| `OnItemClick` | `EventCallback<ContextualMenuItem>` | — | After a command runs |
| `AriaLabel` / `OverflowButtonAriaLabel` | `string` | `"Commands"` / `"More commands"` | Accessible names |

Set `IconOnly = true` on an item for an icon button; `Text` is still required (it becomes the accessible name).

---

## Breadcrumb

Namespace: `AppsByTAP.BlazorFluentUI.Components.Breadcrumb`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Items` | `List<BreadcrumbItem>` | — | Path, root first; last is the current page |
| `MaxDisplayedItems` | `int` | `0` | Most steps; 0 shows as many as fit |
| `OverflowIndex` | `int` | `0` | Steps kept before the "…" menu |
| `OnItemClick` | `EventCallback<BreadcrumbItem>` | — | A step was chosen |

`BreadcrumbItem` properties: `Key`, `Text`, `Href`, `OnClick`, `Data`.

---

## SearchBox

Namespace: `AppsByTAP.BlazorFluentUI.Components.SearchBox`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string` | `""` | Text (supports `@bind-Value`, every keystroke) |
| `OnSearch` | `EventCallback<string>` | — | Enter, or after typing pauses |
| `SearchDelay` | `int` | `0` | Milliseconds before searching on its own |
| `OnClear` | `EventCallback` | — | Clear button or Escape |
| `PlaceHolder` | `string` | `"Search"` | Empty-box text |
| `Underlined` / `ShowIcon` / `Disabled` | `bool` | `false` / `true` / `false` | Look and state |

---

## ProgressBar

Namespace: `AppsByTAP.BlazorFluentUI.Components.ProgressBar`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` / `Minimum` / `Maximum` | `double` | `0` / `0` / `100` | Progress and its range |
| `IsIndeterminate` | `bool` | `false` | Moving bar; Value ignored |
| `Label` / `Description` | `string` | — | Text above and below |
| `BarHeight` | `int` | `2` | Pixels |
| `AriaValueText` | `string` | — | Spoken instead of the percentage |

---

## Toast

Namespace: `AppsByTAP.BlazorFluentUI.Components.Toast`. Register `builder.Services.AddScoped<IToastService, ToastService>()` and render one `<ToastHost />`.

`ToastHost` parameters (defaults for every toast): `Position` (`TopRight`), `Timeout` (5 s), `DisableTimeout`, `MaxToastCount` (5, rest queue), `RemoveToastsOnNavigation`, `ShowProgressBar`, `PauseProgressOnHover`, `ExtendedTimeout` (s), `ShowCloseButton`, `CloseButtonContent`, `ShowIcon`, `InfoIcon`/`SuccessIcon`/`WarningIcon`/`ErrorIcon`, `InfoClass`/`SuccessClass`/`WarningClass`/`ErrorClass`/`CustomClass`, `NewestOnTop`, `Width`.

`IToastService`: `ShowInfo`, `ShowSuccess`, `ShowWarning`, `ShowError`, `ShowToast(level, string or RenderFragment)`, `ShowToast<TComponent>(ToastParameters)`, `Close(id)`, `ClearAll`, `ClearToasts(level)`, `ClearCustomToasts`, `ClearQueue`. Each Show method takes an optional `Action<ToastSettings>`; `ToastSettings` has `Title`, `Timeout`, `DisableTimeout`, `ShowProgressBar`, `ShowCloseButton`, `PauseProgressOnHover`, `ExtendedTimeout`, `ShowIcon`, `Icon`, `AdditionalClasses`, `Position`, `OnClick`.

```razor
@inject IToastService ToastService

ToastService.ShowSuccess("Saved.");
ToastService.ShowError("Upload failed.", s => { s.Title = "Error"; s.DisableTimeout = true; });
ToastService.ShowToast<UndoToast>(new ToastParameters().Add("FileName", "Report.docx"));
```

A custom toast component receives `[CascadingParameter] public ToastInstance Toast { get; set; }` and can call `Toast.Close()`.

---

## Tabs

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Tabs`

### Tabs (Container)

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Width` | `string` | — | Container width |
| `Height` | `string` | `"100%"` | Container height |
| `TabContentCanScroll` | `bool` | `false` | Enable scrolling in tab content |
| `DefaultOpenTab` | `int` | — | Index of initially open tab |

### Tab (Child)

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Header` | `string` | — | Tab header text |
| `Color` | `string` | — | Tab indicator color |
| `ChildContent` | `RenderFragment` | — | Tab content |

```razor
<Tabs Width="600px" Height="400px" TabContentCanScroll="true">
    <Tab Header="Overview" Color="Blue">
        <p>Overview content here</p>
    </Tab>
    <Tab Header="Details" Color="Green">
        <p>Details content here</p>
    </Tab>
    <Tab Header="Settings" Color="Orange">
        <p>Settings content here</p>
    </Tab>
</Tabs>
```

Features an animated indicator bar that slides between tabs.

---

## Modal

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Modal`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ShowWindow` | `bool` | `false` | Show/hide (supports `@bind-ShowWindow`) |
| `Header` | `RenderFragment` | — | Header content |
| `Content` | `RenderFragment` | — | Body content |
| `Width` | `string` | `"fit-content"` | Modal width |
| `ShowHeader` | `bool` | `true` | Show header section |
| `CanLightDismiss` | `bool` | `true` | Close on outside click |
| `OnClose` | `EventCallback` | — | Close event |

```razor
<DefaultButton Text="Open Modal" OnClick="() => showModal = true" />

<Modal @bind-ShowWindow="showModal" CanLightDismiss="true">
    <Header>
        <h3>Confirm Action</h3>
    </Header>
    <Content>
        <p>Are you sure?</p>
        <DefaultButton Text="Yes" IsPrimary="true" OnClick="Confirm" />
        <DefaultButton Text="No" OnClick="() => showModal = false" />
    </Content>
</Modal>
```

---

## Callout

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Callout`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `IsOpen` | `bool` | `false` | Show/hide (supports `@bind-IsOpen`) |
| `ChildContent` | `RenderFragment` | — | Callout content |
| `Width` | `string` | `"300px"` | Callout width |
| `ItemsPanelHeight` | `int` | `-1` | Max height (-1 = auto) |
| `Disabled` | `bool` | `false` | Disable |
| `CanLightDismiss` | `bool` | `true` | Close on outside click |
| `TargetID` | `string` | — | ID of element to position relative to |
| `OnOpen` | `EventCallback` | — | Open event |
| `OnClose` | `EventCallback` | — | Close event |

```razor
<DefaultButton ID="calloutTarget" Text="Show Info" OnClick="() => isOpen = !isOpen" />

<Callout @bind-IsOpen="isOpen" TargetID="calloutTarget" Width="250px">
    <p>This is positioned next to the button.</p>
</Callout>
```

---

## Expander

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Expander`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Header` | `RenderFragment` | — | Header content (always visible) |
| `ChildContent` | `RenderFragment` | — | Expandable content |
| `IsOpen` | `bool` | `false` | Expanded state |

```razor
<Expander IsOpen="true">
    <Header>Click to expand</Header>
    <ChildContent>
        <p>Expanded details here</p>
    </ChildContent>
</Expander>
```

---

## Spinner

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Spinner`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Label` | `string` | — | Label text |
| `Position` | `SpinnerLabelPosition` | `Bottom` | `Top`, `Left`, `Right`, `Bottom` |
| `IsLoading` | `bool` | — | Show/hide the spinner |
| `Size` | `SpinnerSize` | — | `Large`, `Medium`, `Small`, `xSmall` |

```razor
<Spinner Label="Loading data..." Size="SpinnerSize.Large" IsLoading="isLoading" />
<Spinner Label="Please wait" Position="SpinnerLabelPosition.Right" Size="SpinnerSize.Small" IsLoading="true" />
```

Also available: `TinySpinner` for embedding inline.

---

## Icon

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Icon`

| Parameter | Type | Description |
|-----------|------|-------------|
| `IconType` | `IconTypes` | The icon to display |

```razor
<Icon IconType="IconTypes.Settings" />
<Icon IconType="IconTypes.Mail" />
<Icon IconType="IconTypes.Delete" />
```

Uses the FabricMDL2Icons font. 60+ icons available including: `AlertSettings`, `Bank`, `Calculator`, `Calendar`, `Cancel`, `CheckMark`, `ChevronDown`, `ChevronUp`, `Delete`, `Edit`, `Filter`, `Mail`, `More`, `Pause`, `Play`, `PowerButton`, `Search`, `Settings`, `Stop`, and many more.

---

## Label

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Label`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Text` | `string` | — | Label text |
| `Disabled` | `bool` | `false` | Disabled style |
| `Hidden` | `bool` | `false` | Visually hidden |
| `Class` | `string` | — | CSS class |
| `Style` | `string` | — | Inline style |
| `ID` | `string` | — | HTML ID |

```razor
<Label Text="Field Label" />
<Label Text="Disabled" Disabled="true" />
```

---

## Persona

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Persona`

Displays a user avatar with initials (auto-generated) and deterministic background color.

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `FirstName` | `string` | — | First name |
| `LastName` | `string` | — | Last name |
| `Title` | `string` | — | Job title or secondary text |
| `UserImage` | `string` | — | Image URL (overrides initials) |
| `Size` | `int` | `50` | Avatar diameter in pixels |
| `BorderRadius` | `int` | `50` | Border radius (50 = circle) |

```razor
<Persona FirstName="John" LastName="Doe" Title="Software Engineer" Size="60" />
<Persona FirstName="Jane" LastName="Smith" UserImage="/images/jane.jpg" />
```

Colors are deterministically assigned from a 20-color palette based on initials.

---

## Chip / ChipSet

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Chip`

### ChipSet

| Parameter | Type | Description |
|-----------|------|-------------|
| `ItemsSource` | `IList<string>` | Items to display as chips |
| `ChipType` | `ChipType` | `Input` (removable) or `Filter` |
| `Label` | `string` | Label before chips |
| `CreateNewItem` | `Func<string, string>` | Factory for creating new items |

### Chip

| Parameter | Type | Description |
|-----------|------|-------------|
| `Text` | `string` | Chip text |
| `ChipType` | `ChipType` | `Input` or `Filter` |
| `OnRemove` | `EventCallback` | Remove handler |
| `OnEdit` | `EventCallback` | Edit handler |

```razor
<ChipSet ItemsSource="tags" ChipType="ChipType.Input" Label="Tags: " CreateNewItem="(s) => s" />
```

---

## FitText

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.FitText`

Dynamically sizes text to fit its container.

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Text` | `string` | — | Text to display (alternative: use ChildContent) |
| `Compressor` | `double` | `1.0` | Size multiplier |
| `Width` | `string` | `"100%"` | Container width |
| `Height` | `string` | `"100%"` | Container height |
| `Alignment` | `Alignment` | `Center` | `Center`, `Left`, `Right` |

```razor
<FitText Text="Auto-sized heading" Width="300px" Height="100px" />

<FitText Width="100%" Compressor="0.8" Alignment="Alignment.Left">
    <h1>This text scales to fit</h1>
</FitText>
```

---

## Forms / ValidationInput

**Namespace:** `AppsByTAP.BlazorFluentUI.Components.Forms`

Use inside an `EditForm` for validation:

```razor
<EditForm Model="@myModel">
    <ValidationInput Value="@myModel.Email" />
</EditForm>
```
