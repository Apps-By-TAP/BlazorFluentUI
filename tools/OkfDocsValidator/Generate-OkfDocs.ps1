param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
)

$ErrorActionPreference = 'Stop'
$validatorProject = Join-Path $RepositoryRoot 'tools\OkfDocsValidator\OkfDocsValidator.csproj'
$json = dotnet run --no-build -c Release --project $validatorProject -- inventory --repo-root $RepositoryRoot
if ($LASTEXITCODE -ne 0) { throw 'Could not read the compiled component inventory.' }
$inventory = $json | ConvertFrom-Json
$okfRoot = Join-Path $RepositoryRoot 'docs\OKF'
$componentsRoot = Join-Path $okfRoot 'components'
$referencesRoot = Join-Path $okfRoot 'references'
[IO.Directory]::CreateDirectory($componentsRoot) | Out-Null
[IO.Directory]::CreateDirectory($referencesRoot) | Out-Null
$utf8 = New-Object Text.UTF8Encoding($false)

function Write-Utf8([string]$Path, [string]$Content) {
    $normalized = $Content.Replace("`r`n", "`n").Replace("`r", "`n")
    $next = $normalized.TrimEnd() + "`n"
    if ((Test-Path $Path) -and [IO.File]::ReadAllText($Path) -ceq $next) { return }
    [IO.File]::WriteAllText($Path, $next, $utf8)
}

function Get-Slug($component) {
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.Forms.TextField') { return 'forms-text-field' }
    $slug = [regex]::Replace($component.name, '(?<=[a-z0-9])(?=[A-Z])', '-')
    return $slug.ToLowerInvariant()
}

function Get-Description([string]$FullName) {
    switch -Wildcard ($FullName) {
        '*.BottomNavigationBar.BottomNavigationBar' { 'A visual container that fixes navigation items into a horizontal bottom bar.' }
        '*.BottomNavigationBar.NavigationItem' { 'A clickable bottom-navigation entry that renders an icon or image and navigates to a URL.' }
        '*.Button.BaseButton' { 'The shared WPF-style button implementation used by several public button variants.' }
        '*.Button.CompoundButton' { 'A button variant with primary text and a secondary descriptive line.' }
        '*.Button.DefaultButton' { 'The standard primary or secondary action button wrapper.' }
        '*.Button.HyperLinkButton' { 'An anchor-based button with target selection and optional busy animation.' }
        '*.Button.IconButton' { 'A compact icon-only clickable control.' }
        '*.Button.NavButton' { 'A BaseButton wrapped in an anchor when Href is provided.' }
        '*.Button.PostButton' { 'A native form-posting button that submits hidden name/value fields to a URL.' }
        '*.Button.SubmitButton' { 'A native HTML submit button for Blazor forms with shared button styling, icon, disabled, click, and busy-state parameters.' }
        '*.Button.SplitButton*' { 'A generic primary action plus callout menu for choosing an item.' }
        '*.Button.TemplateButton' { 'A button-like container whose visual content is supplied by a RenderFragment.' }
        '*.Breadcrumb.Breadcrumb' { 'A path of links to the current page that folds its middle steps into a menu when they do not fit.' }
        '*.CommandBar.CommandBar' { 'A toolbar of commands that moves the ones that do not fit into an overflow menu.' }
        '*.Callout.Callout' { 'A positioned overlay anchored to a target element ID with optional light dismiss.' }
        '*.CheckboxGroup.CheckboxGroup*' { 'A generic data-driven group that renders each item as a CheckBox or Toggle.' }
        '*.CheckBox.CheckBox' { 'A WPF-style binary check control with configurable box placement.' }
        '*.ContextualMenu.ContextualMenu' { 'A right-click context menu or button drop-down menu, with icons, check items, dividers, headers, links, and submenus.' }
        '*.Chip.Chip' { 'A single chip with input, choice, filter, or action presentation.' }
        '*.Chip.ChipSet*' { 'A generic collection of editable/selectable chips with optional new-item creation.' }
        '*.ChoiceGroup.Choice`1' { 'A radio-style child option that must be hosted by a matching ChoiceGroup<T>.' }
        '*.ChoiceGroup.ChoiceGroup*' { 'A generic single-selection radio group using cascading coordination with Choice children.' }
        '*.Dialog.Dialog' { 'A modal window with a title, message, content, and action buttons, with focus trapping and Escape to close.' }
        '*.Dialog.DialogHost' { 'Renders the confirm and alert dialogs requested through IDialogService; place one in the main layout.' }
        '*.DropDown.BlankDropDown' { 'A low-level dropdown shell with templated display and panel content.' }
        '*.DropDown.DropDown*' { 'A generic single- or multi-select dropdown with optional item templates and grouped DropDownItem data; IsEditable turns it into a type-to-filter combobox, and with IsMultiSelect a tag or people picker.' }
        '*.DatePicker.Calendar' { 'A WPF-style date grid with month, year, and decade views, date limits, and blackout dates.' }
        '*.DatePicker.DatePicker' { 'A WPF-style date input: a text box with a drop-down Calendar, bindable SelectedDate, and EditForm validation.' }
        '*.Expander.Expander' { 'A collapsible header/body container with bindable open state.' }
        '*.FitText.FitText' { 'A JavaScript-assisted text container that scales content to fit configured bounds.' }
        '*.FloatingActionButton.FloatingActionButton' { 'A floating action surface that can render an image, icon, text content, or a combination.' }
        '*.Forms.TextField' { 'An InputBase<string>-derived text field for EditForm validation and optional masking.' }
        '*.Icon.Icon' { 'A wrapper for the bundled Office Fabric icon font using IconTypes.' }
        '*.Label.Label' { 'A styled label element with hidden and disabled states.' }
        '*.LightDismiss.LightDismiss' { 'A fixed backdrop layer that closes its owning overlay when clicked.' }
        '*.MessageBar.MessageBar' { 'A banner for information, success, warning, and error messages, with optional actions and a dismiss button.' }
        '*.Modal.Modal' { 'A JavaScript-assisted modal with header/content fragments and optional light dismissal.' }
        '*.Panel.Panel' { 'A sheet that slides in from the right or left edge of the window, with a header, a scrolling body, and a pinned footer.' }
        '*.ProgressBar.ProgressBar' { 'A WPF-style progress bar with Value, Minimum, and Maximum, or an indeterminate animation.' }
        '*.Persona.Persona' { 'A user identity display with initials or image, name, title, and configurable sizing.' }
        '*.SearchBox.SearchBox' { 'A search text box with a clear button; Enter searches, Escape clears, and SearchDelay searches as you type.' }
        '*.SpinButton.SpinButton' { 'A whole-number or decimal input with buttons and mouse-wheel increment/decrement behavior.' }
        '*.Spinner.TinySpinner' { 'A compact spinner variant that shares the Spinner parameter contract but omits label markup.' }
        '*.Spinner.Spinner' { 'A loading indicator with size and label-position options.' }
        '*.Tabs.Tab' { 'A child tab page registered with a parent Tabs component through a cascading parameter.' }
        '*.Tabs.Tabs' { 'A tab header and content host with an index-based initial selection.' }
        '*.TextField.TextField' { 'The standalone WPF-style text input with binding, masking, input types, and character limits.' }
        '*.TextField.ValidationInput' { 'A minimal InputBase<string> input that participates in EditForm validation.' }
        '*.DataGrid.DataGrid?1' { 'A read-only data grid with WPF-style properties: sorting, single or extended selection, paging, virtualization, a remote items provider, column resizing, reordering and freezing, row details, and hierarchical rows.' }
        '*.DataGrid.DataGridTextColumn*' { 'A DataGrid column that shows the formatted text of a bound value, as WPF''s DataGridTextColumn.' }
        '*.DataGrid.DataGridTemplateColumn*' { 'A DataGrid column whose cells are any Razor content, as WPF''s DataGridTemplateColumn.' }
        '*.DataGrid.DataGridCheckBoxColumn*' { 'A read-only DataGrid column that shows a bound bool as a check box.' }
        '*.DataGrid.DataGridSelectColumn*' { 'A DataGrid column of check boxes that select rows, with select-all in Extended mode.' }
        '*.DataPager.DataPager' { 'Page navigation and an optional page-size picker for a PaginationState shared with a DataGrid, as Silverlight''s DataPager.' }
        '*.Theme.Theme' { 'The application theme boundary that emits palette and semantic CSS custom properties.' }
        '*.Toggle.Toggle' { 'A WPF-style binary toggle switch with bindable IsChecked state.' }
        '*.Toast.ToastHost' { 'Shows the toast notifications raised through IToastService, with configurable position, timeouts, progress bar, queueing, and icons.' }
        '*.Tooltip.Tooltip' { 'A short description shown next to its child content on hover or keyboard focus.' }
        '*.TreeMenu.BranchComponent*' { 'The recursive branch renderer used internally by TreeMenu<T>.' }
        '*.TreeMenu.TreeMenu*' { 'A generic virtualized hierarchical menu with lazy child loading and selection.' }
        '*.Layout.Stack' { 'Lays its children out in a row or a column with even spacing and alignment, as WPF''s StackPanel.' }
        '*.Layout.Spacer' { 'An empty gap: a fixed Size, or all free space when used without one inside a Stack.' }
        '*.Layout.Grid' { 'A responsive 12-column grid; each GridItem sets how many columns it spans at each breakpoint.' }
        '*.Layout.GridItem' { 'One cell of a Grid, spanning 1-12 columns per breakpoint (Xs, Sm, Md, Lg, Xl, Xxl).' }
        '*.Slider.Slider' { 'A WPF-style slider for one whole or decimal value, or a start and end with IsSelectionRangeEnabled, with ticks, snapping, and vertical layout.' }
        '*.Nav.Nav' { 'Side navigation: NavItem links and collapsible NavGroup sections that highlight the current page, with an optional icon-only rail.' }
        '*.Nav.NavGroup' { 'A collapsible section of a Nav that opens by itself when it contains the current page; groups can be nested.' }
        '*.Nav.NavItem' { 'A Nav link highlighted when its Href matches the current page; without Href it is a button that runs OnClick.' }
        '*.DatePicker.TimePicker' { 'A time-of-day input: a text box that reads typed times such as 2pm or 14:30 and a drop-down list of times, with a bindable TimeSpan? SelectedTime and EditForm validation.' }
        '*.DatePicker.DateTimePicker' { 'A DatePicker and a TimePicker side by side bound to one DateTime? SelectedDateTime, with DefaultTime for a date chosen without a time.' }
        '*.Badge.Badge' { 'A small label for a status, category or count, in eight colors, four appearances, six sizes and three shapes.' }
        '*.Badge.CounterBadge' { 'A Badge that shows a number, such as unread items, capped at OverflowCount (shown as 99+) and hidden at zero unless ShowZero is set.' }
        '*.Badge.PresenceBadge' { 'A small round icon for a persons availability (PresenceStatus); Persona shows one through its Presence parameter.' }
        '*.Card.Card' { 'A surface grouping an optional image with header, body and footer areas; it can be clickable or selectable.' }
        '*.Divider.Divider' { 'A horizontal or vertical line that separates content, with an optional label in the line.' }
        '*.Skeleton.Skeleton' { 'Placeholder shapes shown while content loads; wraps the real content and swaps to it when IsLoading is false.' }
        '*.Popover.Popover' { 'A surface with a header and body that opens next to its trigger on click and can hold interactive content.' }
        '*.Accordion.Accordion' { 'A group of Expanders where opening one closes the others, with a bindable SelectedIndex and an option to keep several open.' }
        default { 'A BlazorFluentUI component.' }
    }
}

function Get-Gotchas([string]$FullName) {
    switch -Wildcard ($FullName) {
        '*.BottomNavigationBar.BottomNavigationBar' { @('This component only lays out ChildContent; it does not manage active selection.', 'Class is named `Class`, not `ClassName`.') }
        '*.BottomNavigationBar.NavigationItem' { @('Icon is the corrected 0.1.0 parameter name; the former `ICon` spelling was removed.', 'ImageUrl takes visual precedence over Icon; ActiveImageUrl is used only when IsActive is true.', 'A click calls NavigationManager.NavigateTo(Url); without a Url the click does nothing.') }
        '*.Button.BaseButton' { @('The clickable root is a div, not a native button; keyboard activation and native disabled semantics are not provided.', 'ShowIsBusy controls temporary internal IsBusy state; IsBusy itself is not a parameter.', 'OnClickInternal is async void, so consumer callback failures cannot be awaited by the caller.') }
        '*.Button.CompoundButton' { @('Inherited Icon, ShowIsBusy, and OnClickStopPropagation are not forwarded by the current wrapper markup.', 'SecondaryText is the only additional parameter over ButtonBaseParameters.') }
        '*.Button.DefaultButton' { @('Although SecondaryText is inherited, DefaultButton does not forward it to its inner BaseButton.', 'The rendered clickable element comes from BaseButton and is not a native button.') }
        '*.Button.HyperLinkButton' { @('Busy CSS is registered only on first render when ShowIsBusy is already true.', 'The component imports a JS module and also calls eval to append a style element.', 'TargetType defaults to Self; the backing target string remains null until the setter runs, which behaves like the browser default.') }
        '*.Button.IconButton' { @('This is a div-based control without native button keyboard/disabled semantics.', 'It does not inherit the common button Text, IsPrimary, or ShowIsBusy parameters.') }
        '*.Button.NavButton' { @('Href null/empty changes whether an anchor wrapper is rendered.', 'SecondaryText is inherited but is not forwarded to the inner BaseButton.') }
        '*.Button.PostButton' { @('Submitting navigates away using a native form post; OnClick is not available.', 'HiddenValues is rendered directly as hidden inputs and should be treated as untrusted input when values come from users.') }
        '*.Button.SubmitButton' { @('The root is a native `<button type="submit">`; inside an EditForm or HTML form it initiates form submission in addition to invoking OnClick.', 'OnClickStopPropagation affects Blazor event bubbling but does not prevent the browser default submit action; the component exposes no prevent-default parameter.', 'ShowIsBusy tracks only the inherited OnClick callback. It does not track EditForm.OnValidSubmit or OnSubmit work unless that work is also awaited by OnClick.', 'OnClickInternal is inherited async void, so the renderer cannot await it and callback exceptions do not flow through a returned Task.', 'Disabled is applied as the native disabled attribute and also suppresses inherited click handling.', 'Unlike BaseButton, SubmitButton has no SecondaryText parameter and renders a native keyboard-operable button.') }
        '*.Button.SplitButton*' { @('TItem must be supplied and ItemsSource must be non-null before opening the menu.', 'SelectedItemTemplate and DropDownTemplate are required for meaningful generic rendering.', 'Selection closes the callout and invokes SelectedItemChanged.') }
        '*.Button.TemplateButton' { @('The root is button-like markup rather than a native button.', 'ChildContent controls presentation; Text and Icon inherited from the base contract are not rendered.') }
        '*.Breadcrumb.Breadcrumb' { @('Items is a List<BreadcrumbItem>; steps cannot be declared as markup.', 'The last item is always marked aria-current="page" and is never folded.', 'Steps with Href render as links; steps without Href render as buttons when the item or the Breadcrumb has a click handler, and as plain text otherwise.', 'OnItemClick also runs for link steps, before the browser follows the link.', 'Steps before OverflowIndex are never folded, even when they do not fit, unless MaxDisplayedItems is smaller.', 'Width is measured in the browser with a hidden copy of the steps; prerendered HTML shows every step until the page is interactive.', 'Each step is cut off with an ellipsis after 240px, except the current one; the full text is in its title.', 'The root uses the fui-breadcrumb class so that Bootstrap''s .breadcrumb styles do not apply.') }
        '*.Callout.Callout' { @('TargetID should identify an existing DOM element for JS positioning; when it is missing the callout keeps its default position instead of failing.', 'IsOpen invokes OnOpen/OnClose from its setter; parameter setters with side effects produce Blazor analyzer warnings.', 'No focus trap or Escape-key behavior is implemented by the component.') }
        '*.CheckboxGroup.CheckboxGroup*' { @('This is data-driven through ItemsSource; it does not accept ChildContent.', 'Items are matched by Equals and duplicate/equal values cannot be selected independently.', 'UseToggleSwitches changes the child component but preserves SelectedItems binding.') }
        '*.CheckBox.CheckBox' { @('The placement parameter is named BoxSide, not LabelSide.', 'Both @bind-IsChecked and OnChanged can fire for one user action.', 'The visual control is div-based and does not provide native checkbox keyboard behavior.') }
        '*.ContextualMenu.ContextualMenu' { @('Items is a List<ContextualMenuItem>; menu entries cannot be declared as markup. ChildContent is the right-click area, not the items.', 'There are two ways to use it: wrap content in the component to open the menu at the pointer on right-click, or leave ChildContent empty, set TargetID, and control IsOpen from a button.', 'Placement and TargetID are ignored for a right-click open. When IsOpen is set from code with no TargetID, the menu opens at the top-left corner of the window.', 'Right-click areas replace the browser menu for everything inside them, including text boxes and links. With no items, the browser menu shows as usual.', 'The area renders as a div with display: contents, so it does not change layout and Style and ClassName apply to the menu, not the area. Do not wrap table rows or cells directly in server-prerendered markup; put the component inside a cell.', 'The menu does not say what was right-clicked. In a list, give each item its own ContextualMenu and capture the item in OnItemClick.', 'Keyboard users need focusable content (for example tabindex="0") to open the menu with Shift+F10 or the Menu key.', 'Long-press opens the menu in browsers that raise contextmenu for it; iOS Safari does not.', 'Choosing a check item flips ContextualMenuItem.IsChecked on your item object; re-render the menu from the same objects to keep the state.', 'An item with SubMenuItems opens its submenu and is never itself a command; its OnClick and OnItemClick do not run.', 'OnItemClick runs after the menu has closed, after the item''s own OnClick.', 'Disabled items stay visible and are skipped by the arrow keys; they cannot be chosen.', 'SecondaryText is display text only; it does not register a keyboard shortcut.', 'The page behind the open menu is covered by a transparent LightDismiss layer, so the first outside click only closes the menu, and the mouse wheel also closes it. A right-click outside closes the menu and is passed on, so another right-click area opens at once.', 'IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.') }
        '*.CommandBar.CommandBar' { @('Items, OverflowItems, and FarItems are List<ContextualMenuItem>, the ContextualMenu model; Header items render as text and SecondaryText is not shown in the bar.', 'Items overflow from the end; FarItems never overflow, so a bar narrower than its far items clips them.', 'Set IconOnly on an item to show only its icon. Text is then the accessible name and tooltip, so it must still be set.', 'A check item (CanCheck) is a toggle button with aria-pressed; choosing it flips IsChecked on your item object.', 'An item with SubMenuItems opens a ContextualMenu and is never itself a command.', 'OnItemClick runs for commands chosen in the bar and in its menus, after the item''s own OnClick.', 'Width is measured in the browser with a hidden copy of the items; prerendered HTML shows every item until the page is interactive.', 'Dividers at the edge of the visible part or of the overflow menu are dropped.') }
        '*.Chip.Chip' { @('ChipType.Choice is the corrected 0.1.0 enum member; `Choise` was removed.', 'OnRemove and OnEdit carry the generated or supplied ID value rather than Text or a chip model.', 'Choice/filter state is managed by ChipSet; standalone use does not supply group coordination.') }
        '*.Chip.ChipSet*' { @('CreateNewItem must be supplied before the input-creation path is used.', 'The implementation writes child component parameters from outside the child and currently produces BL0005 warnings.', 'SelectionType.Single and Multi update different selection properties; no SelectedItemChanged/SelectedItemsChanged callbacks are exposed.') }
        '*.ChoiceGroup.Choice`1' { @('Choice<T> throws during initialization when it is not inside a ChoiceGroup<T> of the same T.', 'Parent is cascading state and must not be set as a normal attribute.', 'IsSelectedChanged can be used, but group selection should normally bind ChoiceGroup.SelectedItem.') }
        '*.ChoiceGroup.ChoiceGroup*' { @('ChildContent must contain Choice<T> children using the same T.', 'A user selection invokes both SelectedItemChanged and SelectionChanged. Setting SelectedItem from the parent reports SelectedItemChanged only when the value actually changes.', 'A Choice whose Value equals SelectedItem shows as selected even when it renders after SelectedItem was set.', 'The internal child notification path uses async void.') }
        '*.Dialog.Dialog' { @('Bind IsOpen, not ShowWindow; Dialog is separate from Modal and does not change it.', 'Escape always closes the dialog. IsBlocking only stops a click outside from closing it.', 'OnDismiss runs only when the user closes the dialog (Escape, the close button, a click outside); setting IsOpen to false from code does not run it.', 'Footer content is yours: use native buttons (SubmitButton or button elements) so they work from the keyboard. The div-based DefaultButton cannot be reached with Tab.', 'Focus moves to the first element with an autofocus attribute, else the first focusable element, else the dialog itself, and returns to the previously focused element on close.', 'Page scrolling is locked while any Dialog or blocking Panel is open.', 'IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.') }
        '*.Dialog.DialogHost' { @('Register IDialogService before rendering DialogHost, for example builder.Services.AddScoped<IDialogService, DialogService>(). Use scoped on Blazor Server so each circuit has its own dialogs.', 'IDialogService.ShowAsync, ConfirmAsync, and AlertAsync throw InvalidOperationException when no DialogHost is rendered.', 'When the last DialogHost is removed, dialogs still open complete with false.', 'Dialogs stack: each new request is shown above the earlier ones, and each completes on its own.', 'Escape and a click outside (when DialogOptions.IsBlocking is false) complete the dialog with false. IsBlocking defaults to true for service dialogs.', 'AlertAsync shows only the confirm button and uses role="alertdialog".', 'Button labels default to English OK and Cancel.') }
        '*.DropDown.BlankDropDown' { @('DisplayInfo and Content are separate named fragments.', 'The JS module is imported for positioning/measurement behavior.', 'IsOpen has callback side effects and OnClickStopPropagation defaults to true.') }
        '*.DropDown.DropDown*' { @('Use @bind-SelectedItem for single selection and @bind-SelectedItems for multi-selection.', 'ItemsSource is List<T>, not IEnumerable<T>.', 'Grouped headers require DropDownItem<T> values; ordinary T items are all selectable.', 'The component hard-codes the inner BlankDropDown panel height to 250px.', 'IsEditable (WPF ComboBox.IsEditable) renders a text box that filters the list as you type instead of the BlankDropDown button. Everything below applies to editable mode only; without IsEditable the component behaves as before.', 'Editable: Text holds the text in the box and changes on every keystroke. In single-select mode leaving the box selects the item whose text matches exactly (ignoring case); otherwise the text reverts, or with AllowCustomValue it is kept (SelectedItem is cleared, or set to CreateNewItem(text) when CreateNewItem is supplied).', 'Editable: ItemText chooses the text shown and matched (default ToString()). FilterMode is Contains by default; None keeps every item and only moves the highlight. Group headers are shown only while nothing is typed.', 'Editable: ItemsProvider replaces ItemsSource filtering. It is called after SearchDelay milliseconds (default 250) with the typed text and a CancellationToken that is cancelled when a newer search starts; its results are listed as they come. Exceptions other than cancellation are not caught.', 'Editable multi-select: chosen items show as chips with native remove buttons (named by RemoveItemAriaLabel). Clicking a listed item toggles it, Backspace in an empty box removes the last chip, and with AllowCustomValue and CreateNewItem a comma or Enter adds the typed text. A custom item is not added to ItemsSource.', 'Editable: the list height is MaxDropDownHeight (default 250px); the non-editable panel keeps its fixed 250px.', 'Editable: Enter with the list open picks the highlighted item and does not submit a surrounding form; in single-select mode with the list closed it commits the text and the form can submit.', 'Editable: the chips are drawn by DropDown itself, not by the Chip component, so that they can be removed with the keyboard.') }
        '*.DatePicker.Calendar' { @('Bind SelectedDate, not Value. It is a DateTime? and the component emits dates with no time.', 'Days outside DisplayDateStart/DisplayDateEnd are shown disabled; WPF hides them.', 'A SelectedDate set from code that is out of range or blacked out is shown as is; it is never rewritten and nothing throws.', 'Parameter changes drive the view only when the passed value changes, so a one-way DisplayDate or DisplayMode does not undo user navigation.', 'OnDateActivated also fires when the user chooses the day that is already selected.', 'The grid is Gregorian only. Cultures that default to another calendar are switched to their Gregorian calendar.', 'Previous/next button labels are English only.', 'Today is the clock of the process running the component, which is the server on Blazor Server.', 'There is no multiple selection, week numbers, or Today button.', 'C# that imports both System.Globalization and this namespace must qualify the name Calendar.') }
        '*.DatePicker.DatePicker' { @('Bind SelectedDate, not Value. It is a DateTime? and is null until a date is chosen.', 'Typed text is read when the input changes (Enter or leaving the box). Invalid, out-of-range, or blacked-out text is reverted and raises DateValidationError; it does not add an EditContext validation message.', 'Clearing the box sets SelectedDate to null.', 'A SelectedDate set from code that is out of range or blacked out is shown as is; it is never rewritten and nothing throws.', 'SelectedDateFormat defaults to Long.', 'The grid is Gregorian only, and the built-in button and dialog labels are English only.', 'Culture formatting on the server needs request localization or an explicit Culture value.', 'The popup is absolutely positioned, so an ancestor with overflow hidden or auto can clip it.', 'Scrolling the wheel over the backdrop closes the popup.') }
        '*.Expander.Expander' { @('The correct two-way binding is @bind-IsOpen.', 'On its own, a header click raises IsOpenChanged about 200 ms after the Expander opens or closes.', 'Header is clickable markup without built-in keyboard/ARIA expansion semantics.', 'Inside an Accordion the cascading ParentAccordion decides what a header click does and opens or closes the other Expanders; IsOpenChanged is then raised at once. ParentAccordion is supplied by the Accordion and is not an attribute.') }
        '*.FitText.FitText' { @('The FitText JS module must be available from the Razor class library static assets.', 'The text refits whenever the element width changes, including when a parent resizes, through a ResizeObserver; height changes are ignored.', 'Style is applied after the computed font size, so an inline font-size in Style overrides the fit.', 'Compressor participates in the calculated font size; invalid or zero values can produce unusable output.', 'SetElementBounds is JS-invokable async void.') }
        '*.FloatingActionButton.FloatingActionButton' { @('BottomNavigationIsVisible changes bottom offset rather than observing a navigation component automatically.', 'The clickable root is not a native button.', 'ImageUrl, Icon, and ChildContent may all render; choose deliberately to avoid duplicate visuals.') }
        '*.Forms.TextField' { @('This is distinct from Components.TextField.TextField and inherits InputBase<string>.', 'CustomValidation and ValidationResult<T> are the corrected 0.1.0 names.', 'Mask requires a non-empty ID and throws ArgumentNullException after first render otherwise.', 'Default validation rejects null, empty, and whitespace-only values.') }
        '*.Icon.Icon' { @('The Fabric icon stylesheet must be linked by the host application.', 'IconTypes member names map directly to bundled ms-Icon CSS class names, including legacy spellings.', 'The icon is presentation-only and has no accessible label parameter.') }
        '*.Label.Label' { @('Hidden uses component styling rather than conditional removal.', 'This component does not associate itself with an input through a for parameter.') }
        '*.LightDismiss.LightDismiss' { @('Layer is allocated from a process-local counter when not supplied.', 'Clicking the backdrop invokes OnClose and updates IsOpenChanged.', 'It supplies no focus management or Escape-key handling.') }
        '*.MessageBar.MessageBar' { @('The message is ChildContent; there is no Text parameter.', 'IsMultiline defaults to true. Truncated only has an effect when IsMultiline is false.', 'Dismissing sets IsOpen to false and then runs IsOpenChanged and OnDismiss. With a one-way IsOpen the bar stays hidden until the passed value changes.', 'The close button only shows when CanDismiss is true.', 'Error, Blocked, and SevereWarning use role="alert"; the others use role="status". A live region rendered together with its text may not be announced by every screen reader; render the bar first and change its content to be sure.', 'The type icons are inline SVG, not IconTypes glyphs. The dismiss and expand buttons do use the Fabric icon font.', 'Button labels (See more, See less) are English; DismissButtonAriaLabel can be changed.') }
        '*.Modal.Modal' { @('The Modal JS module is required for client behavior.', 'ShowWindow is the bindable visibility property.', 'CanLightDismiss controls backdrop clicks only; no focus trap is implemented.', 'Width is inserted as CSS and defaults to fit-content.') }
        '*.Panel.Panel' { @('Header wins over HeaderText when both are set.', 'Width is used only when PanelSize is Custom; the panel is never wider than the window.', 'Escape always closes the panel. CanLightDismiss controls clicks outside; IsBlocking controls the dimmed layer, the page scroll lock, and the Tab trap.', 'With IsBlocking false and CanLightDismiss true, a transparent layer still covers the page so that an outside click can close the panel.', 'OnDismiss runs only when the user closes the panel; setting IsOpen to false from code does not run it.', 'There is no closing animation; the panel is removed at once.', 'IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen so closing from inside is seen by the parent.') }
        '*.ProgressBar.ProgressBar' { @('Use the WPF names Value, Minimum, and Maximum; there is no Percent parameter. The value is clamped to the range.', 'When IsIndeterminate is true, Value is ignored and aria-valuenow is not set.', 'aria-valuenow is the percentage (0-100), not Value; use AriaValueText to say something like "3 of 10 files".', 'Label is also the accessible name. Without a Label, set AriaLabel.', 'The root uses the fui-progress-bar class so that Bootstrap''s .progress-bar styles do not apply.') }
        '*.Persona.Persona' { @('BorderRadius is a percentage of the avatar size (50 is a circle), not a CSS string.', 'UserImage is an image URL shown instead of the initials; it is cropped to fill the avatar and is decorative (empty alt), so the name stays the accessible text.', 'Initials are derived from FirstName/LastName; there is no Initials parameter.', 'Presence is null by default; set a PresenceStatus to show a PresenceBadge at the avatars bottom-right, sized from Size. IsOutOfOffice draws it as a ring.', 'ID, ClassName and Style are inherited but not applied to the rendered markup.') }
        '*.SearchBox.SearchBox' { @('Bind Value; it changes on every keystroke. OnSearch is the place for the actual search.', 'Inside a form, Enter also submits the form.', 'Escape clears the box only when it has text; the key still reaches parent components, so Escape in a Dialog also closes the dialog.', 'SearchDelay restarts on every keystroke; Enter searches at once and cancels a waiting delay.', 'It is not an InputBase and does not take part in EditForm validation.', 'The input is type="text" with role="searchbox", so browsers do not add their own clear button.') }
        '*.SpinButton.SpinButton' { @('Bind WholeValue or DecimalValue according to SpinButtonType; there is no Value parameter.', 'SpinButtonType members are Whole and Decimal.', 'OnIncrement and OnDecrement are declared but their invocations are commented out in current source.', 'Parsing uses current-culture double parsing and a permissive regex.', 'Holding an arrow steps once on press, then repeats after 400 ms and every 60 ms until the limit or release; the arrows respond to pointer events, not keyboard keys.') }
        '*.Spinner.TinySpinner' { @('TinySpinner inherits Label and Position but does not render label markup.', 'SpinnerSize.xSmall intentionally begins with a lowercase x.', 'IsLoading is bindable even though consumers usually set it one-way.') }
        '*.Spinner.Spinner' { @('SpinnerSize.xSmall intentionally begins with a lowercase x.', 'IsLoading false hides the wrapper with display:none.', 'Parameter setters compute CSS class state and produce analyzer warnings.') }
        '*.Tabs.Tab' { @('Tab must be nested in Tabs or it throws ArgumentNullException during initialization.', 'The public label parameter is Header, not Name.', 'Parent is an internal cascading parameter and cannot be assigned by normal markup.') }
        '*.Tabs.Tabs' { @('DefaultOpenTab is a zero-based index and is applied as children register.', 'There is no public ActivePage parameter; active state is managed internally.', 'TabContentCanScroll only changes the content container overflow behavior.') }
        '*.TextField.TextField' { @('TextFieldType members are lowercase: text, number, tel, email, password.', 'Mask requires ID and throws ArgumentNullException on first render otherwise.', 'CharacterLimit truncates/blocks input according to component logic; it is not an HTML maxlength passthrough.', 'This component is not InputBase and does not integrate with EditForm field validation automatically.') }
        '*.TextField.ValidationInput' { @('ValidationInput inherits InputBase<string>; use it inside EditForm with a value expression produced by @bind-Value.', 'It always renders type=text and rejects blank values.', 'It is distinct from the richer Forms.TextField validation component.') }
        '*.DataGrid.DataGrid?1' { @('Set ItemsSource or ItemsProvider, not both; ChildItemsSource works with ItemsSource only.', 'ItemsSource is re-read when the reference changes or an INotifyCollectionChanged source raises CollectionChanged. After changing a plain List in place, call RefreshAsync (WPF''s Items.Refresh()).', 'Editing is not built in (the grid is read-only); put inputs in a DataGridTemplateColumn.', 'EnableRowVirtualization, AutoPageSize, and IsHeaderSticky need a grid height, for example Style="height: 400px". Virtualization switches to table layout, where star and Auto widths share space evenly.', 'RowHeight is the expected height; Virtualize measures real rows, so borders and wrapped text are tolerated.', 'Selection compares rows by ItemKey (default: the item). Set ItemKey when items are re-created on each load, such as with an ItemsProvider. With an ItemsProvider, Shift-ranges and select-all cover the loaded rows only.', 'RowDetailsVisibilityMode defaults to VisibleWhenToggled (expand buttons); WPF''s own default is VisibleWhenSelected.', 'Sorting first raises Sorting; Handled cancels it. Shift+click always adds a sort level, as in WPF. Changing the sort moves a paged grid to its first page.', 'Column widths set by the user are kept per column instance until ResetColumnWidthsAsync; they are not persisted.', 'Frozen columns (FrozenColumnCount, FrozenEndColumnCount) count visible columns in display order and cannot be moved.', 'Column components must be direct content of the grid (or inside fragments it renders); they render nothing themselves.', 'HandleLoadingError returning false or null rethrows the exception.') }
        '*.DataGrid.DataGridTextColumn*' { @('Binding is an expression, Binding="x => x.Name"; TValue must match its type exactly, for example TValue="decimal" for a decimal property.', 'Header defaults to the property''s [Display(Name)], then [DisplayName], then the property name.', 'StringFormat accepts a format such as "C2" or a composite format such as "{0:N0} kg". Enums use their [Display(Name)].', 'The column sorts by the bound value (with Comparer when set). A Binding that is not a simple member access still sorts in memory but cannot be described to a server through GetSortDescriptions.') }
        '*.DataGrid.DataGridTemplateColumn*' { @('Without SortBy or SortMemberPath the column cannot sort.', 'Controls in a cell also select the row when clicked; stop propagation in the template if that is unwanted.', 'Set CellText to give ShowCellToolTip text.') }
        '*.DataGrid.DataGridCheckBoxColumn*' { @('Read-only; the check box cannot be clicked. Use a DataGridTemplateColumn for editing.', 'Content is centered unless HorizontalContentAlignment is set to something other than Left.', 'Binding must be a bool property; nullable bool needs a DataGridTextColumn or template column.') }
        '*.DataGrid.DataGridSelectColumn*' { @('Uses the grid''s selection: SelectionMode None hides the boxes, Single makes them behave like radio buttons, Extended toggles rows independently.', 'Select-all appears in Extended mode only and selects all of ItemsSource (flattened hierarchy included) or the loaded rows of an ItemsProvider.', 'Width defaults to 48px and the column cannot be resized.') }
        '*.DataPager.DataPager' { @('Renders nothing until Source.ItemCount is known, which happens after the linked grid first loads (or after you call SetItemCountAsync yourself).', 'Several pagers and one grid can share a PaginationState.', 'PageSizeOptions renders the library DropDown; choosing a size keeps the first visible item on screen.', 'AutoEllipsis shows "…" on the outer numbered buttons; they still go to the page they stand for.') }
        '*.Theme.Theme' { @('ThemeProvider() defaults to DarkThemePalette, not light.', 'Dark semantic branching is selected with `palette is DarkThemePalette`; a dark custom IPalette that does not derive from DarkThemePalette is treated as light.', 'The component subscribes to ThemeChanged but does not unsubscribe, so repeated disposal can retain handlers.', 'The component adds a wrapper div and global :root/body styles.') }
        '*.Toggle.Toggle' { @('Use @bind-IsChecked; there is no Value parameter.', 'The IsChecked setter invokes IsCheckedChanged and produces a Blazor analyzer warning.', 'The visual switch is div-based and has no native checkbox keyboard semantics.') }
        '*.Toast.ToastHost' { @('Register IToastService before rendering ToastHost, for example builder.Services.AddScoped<IToastService, ToastService>(), and render one ToastHost, usually in the main layout. Only the first ToastHost shows toasts.', 'Toasts shown before a ToastHost exists wait (up to 50) and appear when it renders; no exception is thrown.', 'The host parameters are defaults. A toast''s ToastSettings override them, except MaxToastCount, RemoveToastsOnNavigation, NewestOnTop, Width, the level classes, and CloseButtonContent.', 'Timeout and ExtendedTimeout are in seconds, as in Blazored.Toast.', 'MaxToastCount defaults to 5; later toasts wait in a queue, which ClearQueue empties.', 'PauseProgressOnHover also pauses while keyboard focus is inside the toast.', 'OnClick closes the toast before it runs. Plain toasts with OnClick get role="button" and Enter; custom component toasts do not, so give them their own buttons.', 'A custom component closes itself through a cascading ToastInstance; ToastParameters names must match its parameters.', 'Only Error toasts use role="alert"; the others are announced through the stack''s polite live region.', 'Toast classes start with fui-toast so that Bootstrap''s .toast styles do not apply.') }
        '*.Tooltip.Tooltip' { @('Tooltip wraps its ChildContent in an inline-block span; set Style or ClassName to change that wrapper.', 'aria-describedby is set on the wrapper span, not on the focusable child inside it, so some screen readers do not read the tooltip with the child. Give icon-only controls their own accessible name.', 'ContentTemplate wins over Content. With neither, the tooltip never shows.', 'The bubble uses fixed positioning, so ancestors with overflow hidden do not clip it; it follows the host when the page scrolls.', 'Touch devices get no tooltip, because there is no hover and tapping does not focus most elements.', 'Escape hides the tooltip; the keydown still reaches parent components, so Escape in a Dialog also closes the dialog.', 'IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen to keep the parent in step.') }
        '*.TreeMenu.BranchComponent*' { @('BranchComponent<T> is recursive infrastructure and must receive a cascading TreeMenu<T>.', 'The current missing-parent exception message incorrectly refers to ChoiceGroup.', 'Child loading and selection notifications include async void paths.') }
        '*.TreeMenu.TreeMenu*' { @('Items, GetItems, and BranchDisplay are required for a useful tree.', 'GetItems receives an ItemsProviderRequest plus the parent item and must return BranchItem<T> values.', 'Branch<T>.Equals uses a generated ID while GetHashCode is not overridden.', 'There is no nested ChildContent API.') }
        '*.Layout.Stack' { @('Orientation is a GroupDirection (Vertical or Horizontal) and defaults to Vertical, as WPF''s StackPanel.', 'HorizontalAlignment is the DataGrid namespace''s enum (Left, Center, Right, Stretch); add @using AppsByTAP.BlazorFluentUI.Components.DataGrid or qualify it. VerticalAlignment is Layout.VerticalAlignment.', 'Both alignments default to Stretch. Along the stacking direction Stretch behaves as the start, because flexbox cannot stretch a gap.', 'Spacing is a CSS length string such as "8px" or "1rem", not a number.', 'Children are not wrapped in extra elements; give a child its own width or flex style to size it.') }
        '*.Layout.Spacer' { @('Without Size the spacer grows to fill free space, which only has an effect inside a flex container such as a Stack.', 'Size is applied to both width and height so the same spacer works in either orientation.') }
        '*.Layout.Grid' { @('Put GridItem children directly inside Grid; any other child takes a single column.', 'Spacing is a CSS length string used for both row and column gaps.', 'The grid is CSS grid. Items fill rows from the start; there is no justify or offset option, so leave an empty GridItem to make a gap.', 'Breakpoints follow the window width, not the grid''s own width: Xs under 600px, Sm 600px, Md 960px, Lg 1280px, Xl 1920px, Xxl 2560px.') }
        '*.Layout.GridItem' { @('An unset breakpoint inherits the next smaller one, and Xs defaults to 12, so Md="6" alone means full width under 960px and half from 960px.', 'Values above 12 are treated as 12. 0 or less hides the item (display: none) at that breakpoint and up, until a larger breakpoint sets a span.', 'Use it inside Grid; outside a grid the spans have no effect.') }
        '*.Slider.Slider' { @('Bind WholeValue or DecimalValue according to Type, as SpinButton; there is no Value parameter. Range mode binds WholeSelectionStart/WholeSelectionEnd or DecimalSelectionStart/DecimalSelectionEnd instead, after WPF''s SelectionStart/SelectionEnd.', 'MinValue and MaxValue default to 0 and 100 (WPF''s Maximum defaults to 10). They are swapped when given in the wrong order.', 'Values change continuously while dragging, on every input event; there is no separate change-on-release event.', 'A value set from code is shown clamped and snapped, but the bound value is not rewritten until the user moves the thumb.', 'The step is IncrementAmount, or TickFrequency when IsSnapToTickEnabled is true. A Whole slider rounds the step to a whole number of at least 1. The last step stops short of MaxValue when the range is not a multiple of the step.', 'In range mode a thumb stops at the other thumb instead of passing it; the two values can be equal.', 'Only the thumbs take the pointer; clicking the track does not move a thumb.', 'PageUp and PageDown move by the browser''s default amount; there is no LargeChange.', 'WholeValueExpression/DecimalValueExpression give EditForm validation in single-value mode only.', 'TickFrequency defaults to 1, as WPF, but ticks are drawn only when TickPlacement is not None, and not at all when there would be more than 200.', 'Vertical layout uses CSS writing-mode on the range input and needs a current browser (Chrome 124, Firefox 120, Safari 17.4 or later).') }
        '*.Nav.Nav' { @('Children must be NavItem and NavGroup; they render list items inside the Nav''s list, and their styles come from Nav, so they are unstyled on their own.', 'IsCollapsed is applied only when the passed value changes, so a one-way value does not undo the user''s collapse button. Bind it to follow the button.', 'In the rail, item and group text is hidden but stays the accessible name, and shows as a tooltip. An item or group with no Icon shows the first letter of its Text.', 'Clicking a group in the rail widens the Nav and opens the group; there is no flyout menu.', 'Width and CollapsedWidth are CSS lengths applied to the nav element; the host layout must let it change width for the rail to save space.', 'The CSS classes use a side-nav prefix so that they do not collide with Bootstrap''s .nav and .nav-link.') }
        '*.Nav.NavGroup' { @('Use it inside a Nav. The cascading Nav, parent group, and collapsed state are supplied by ancestors and are not attributes.', 'When a child starts matching the current page, the group opens and raises IsExpandedChanged(true); it never closes by itself.', 'Children stay rendered (with the HTML hidden attribute) while the group is closed, so their highlight and auto-open work without opening it.', 'IsExpanded is applied only when the passed value changes; bind it to keep it in step with the user.') }
        '*.Nav.NavItem' { @('Match defaults to NavLinkMatch.Prefix, as Blazor''s NavLink, so an item with Href="" matches every page. Give a home link Match="NavLinkMatch.All".', 'Matching ignores the query string, the fragment, letter case, and a trailing slash.', 'A disabled item renders as a disabled button, is never highlighted, and does not navigate.', 'ChildContent replaces Text in the expanded Nav only; Text is still the tooltip and accessible name in the rail, so set both.', 'Named NavItem, not NavLink, so it does not clash with Blazor''s NavLink.') }
        '*.DatePicker.TimePicker' { @('Bind SelectedTime, not Value. It is a TimeSpan? time of day (whole days and fractions of a second are dropped) and is null until a time is chosen.', 'Typed text is read on Enter, on leaving the box, or on a click outside. Culture formats are tried first, then forms such as 2pm, 2:30 p.m., 1430, and 14:30:15. Invalid or out-of-range text is reverted and raises TimeValidationError; it does not add an EditContext validation message.', 'Clearing the box sets SelectedTime to null.', 'MinuteIncrement only spaces the drop-down list (lined up from midnight); typed times can be any minute.', 'MinTime and MaxTime do not wrap past midnight; a night shift such as 22:00-06:00 cannot be expressed.', 'The 12- or 24-hour clock comes from Culture (or the current culture); there is no separate switch. Culture formatting on the server needs request localization or an explicit Culture value.', 'A SelectedTime set from code outside MinTime/MaxTime is shown as is; it is never rewritten.', 'Focus stays in the text box while the list is open; the clock button is not a Tab stop. Enter with the list open picks the highlighted time and does not submit a surrounding form; with the list closed Enter submits the form after committing the text.', 'The popup is absolutely positioned, so an ancestor with overflow hidden or auto can clip it.') }
        '*.DatePicker.DateTimePicker' { @('Bind SelectedDateTime. It is null until a date is chosen.', 'Choosing a date keeps the time already shown, or uses DefaultTime (midnight unless set) and shows it in the time box.', 'A time chosen before a date waits; SelectedDateTime stays null until a date is chosen.', 'Clearing the date sets SelectedDateTime to null but keeps the time box. Clearing the time of a chosen date puts DefaultTime back.', 'The DateTimeKind of the bound value is kept when the date or time changes; a value that starts as null gets Unspecified.', 'DisplayDateStart and DisplayDateEnd limit the date only, and MinTime and MaxTime limit the time on every day; there is no combined minimum such as "not before now".', 'SelectedDateFormat defaults to Short here, not Long as on DatePicker.', 'Validation styling for SelectedDateTimeExpression is shown on both boxes; the inner pickers have no expression of their own.') }
        '*.Badge.Badge' { @('Tiny and ExtraSmall are dots: they render no text or icon, whatever Text, ChildContent or Icon say.', 'ChildContent wins over Text.', 'Without AriaLabel the badge text is read as is; an icon-only or dot badge needs AriaLabel to be announced.', 'Color sets the meaning; Important and Subtle follow the themes neutral colors, so they invert in the dark theme.', 'The badge is inline and never positions itself over another element; place it with your own CSS.') }
        '*.Badge.CounterBadge' { @('Count 0 hides the badge unless ShowZero is true; IsDot also hides at 0.', 'Counts above OverflowCount show as "{OverflowCount}+". A negative OverflowCount turns the cap off.', 'Only Filled and Ghost appearances are offered; Outline and Tint render as Filled.', 'The number is formatted with the current culture.', 'Set AriaLabel (for example "5 unread messages"); without it a screen reader hears only the number.') }
        '*.Badge.PresenceBadge' { @('Offline, OutOfOffice and Unknown are always drawn as rings; IsOutOfOffice draws the other statuses as rings too.', 'Tiny and ExtraSmall draw only the color, without the status glyph.', 'The default accessible name is English (for example "Do not disturb"); set AriaLabel to translate it.', 'The badge has a body-background fill so that it stays visible when placed over an avatar.') }
        '*.Card.Card' { @('Setting OnClick or IsSelectable makes the whole card a role="button" tab stop; Enter and Space click it only while the card itself has focus.', 'Clicks on buttons or links inside a clickable card also reach the cards OnClick; avoid nesting interactive content in a clickable card, or stop propagation in it.', 'IsSelected only shows a check when IsSelectable is true; bind it with @bind-IsSelected.', 'Disabled only affects a clickable or selectable card; it dims the card and ignores clicks.', 'Width is a CSS string; by default the card fills its container.', 'Image is a RenderFragment, not a URL. Images inside it are sized to cover the area.') }
        '*.Divider.Divider' { @('ContentAlignment reuses the DataGrid HorizontalAlignment enum: Left, Center or Right; Stretch is treated as Center.', 'A vertical Divider stretches to the height of a flex parent; in a block parent give it a height through Style.', 'Without ChildContent the line fills the whole length and ContentAlignment has no effect.') }
        '*.Skeleton.Skeleton' { @('IsLoading defaults to true, so a Skeleton used on its own is always a placeholder; set it to false to show ChildContent.', 'Template wins over Shape. Skeletons nested in a Template take their own Shape, Animation and size.', 'Width and Height are CSS strings. A circle defaults to 32px and its Height follows Width unless set.', 'Lines only applies to the Text shape; with several lines the last one is 60% wide.', 'Animation stops for users who prefer reduced motion.', 'LoadingLabel is read by screen readers once per Skeleton; nested Skeletons in a Template are hidden from them.') }
        '*.Popover.Popover' { @('ChildContent is the trigger; clicking it toggles the popover. The trigger is wrapped in inline-block elements. aria-haspopup and aria-expanded go on the first focusable element in it; the library''s div-based buttons are not focusable, so use a native button or focusable element when keyboard users must open the popover.', 'Placement reuses the Tooltip TooltipPlacement enum and defaults to Bottom.', 'Escape closes the newest open popover, one at a time when they are nested, and returns focus to the trigger. It acts when focus is in the popover, on its trigger, or on the page body (as after clicking one of the library''s div-based buttons), and not when focus is elsewhere. While it is open, keydown events from inside it do not reach parent components, so Escape does not also close a surrounding Dialog.', 'CanLightDismiss (true by default) closes it on a pointer press outside; with it false only the trigger, Escape or IsOpen close it.', 'Focus stays on the trigger when it opens unless TrapFocus is true; then focus moves inside and Tab stays inside until it closes.', 'The surface uses fixed positioning, so ancestors with overflow hidden do not clip it, but an ancestor with a CSS transform does move it.', 'IsOpen follows the passed value only when it changes; bind it with @bind-IsOpen to keep the parent in step.', 'OnOpen and OnClose run for every change, including one made through IsOpen.') }
        '*.Accordion.Accordion' { @('Children must be Expanders; their order sets their index. Expanders added or removed later take the index of their position in the order they registered.', 'Inside an Accordion an Expanders header click is decided by the Accordion; the Expanders IsOpen and IsOpenChanged still work and are raised for every Expander the Accordion opens or closes.', 'SelectedIndex is -1 when nothing is open. With AllowMultipleOpen it is the Expander opened last, or the first open one.', 'Setting SelectedIndex from code opens that Expander; in single mode it also closes the others, and -1 closes all.', 'AllowCollapseAll false keeps the last open Expander open when it is clicked; it does not open one at first, so also set SelectedIndex.') }
        default { @('Review the exact parameter table; this library intentionally uses WPF-style names rather than conventional Value parameters.') }
    }
}

function Get-Accessibility([string]$FullName) {
    if ($FullName -match '\.DropDown\.DropDown`1$') {
        return 'Without IsEditable the drop-down is the BlankDropDown button and panel: inspect the rendered markup before assuming ARIA roles or keyboard behavior. With IsEditable the text box is an ARIA 1.2 combobox labelled by Label (or PlaceHolder), with aria-expanded, aria-controls pointing at a role="listbox" (aria-multiselectable in multi-select mode), and aria-activedescendant for the highlighted option. Options are role="option" with aria-selected; loading and empty messages are role="status". Keys: Down or Up open the list and move the highlight; Alt+Down opens and Alt+Up closes; Enter picks; Escape closes and restores the text; Backspace in an empty multi-select box removes the last chip. Focus stays in the text box; chip remove buttons are native buttons named by RemoveItemAriaLabel.'
    }
    if ($FullName -match '\.DatePicker\.DateTimePicker$') {
        return 'The root is a role="group" labelled by Label. The date box and the time box keep the DatePicker and TimePicker keyboard and ARIA behavior; without their own labels they are named by DatePlaceHolder and TimePlaceHolder.'
    }
    if ($FullName -match '\.DatePicker\.TimePicker$') {
        return 'The text box is an ARIA 1.2 combobox labelled by Label (or PlaceHolder), with aria-expanded, aria-controls pointing at a role="listbox", aria-activedescendant for the highlighted option, and aria-invalid when its field has validation messages. Options are role="option" with aria-selected. Keys: Down or Up open the list and move the highlight; Alt+Down or F4 open it; Alt+Up, Escape, and Tab close it; Enter picks the highlighted time; typing moves the highlight to the first time that starts with the text. Focus never leaves the text box. The clock button has ClockButtonAriaLabel as its name and is not a Tab stop.'
    }
    if ($FullName -match '\.Nav\.(Nav|NavGroup|NavItem)$') {
        return 'Nav renders a nav landmark named by AriaLabel holding a list. Items with Href are native links with aria-current="page" on the current page; items without Href, and group headers, are native buttons. Group headers expose aria-expanded and aria-controls. The collapse button is a native button with aria-expanded and CollapseButtonAriaLabel as its name. In the rail, text is visually hidden but remains the accessible name and is also shown in a Tooltip on hover and focus. A focus outline uses FocusBorder.'
    }
    if ($FullName -match '\.Slider\.Slider$') {
        return 'Each thumb is a native input type="range", so arrow keys, Home, End, PageUp, PageDown, touch, and screen-reader value announcements come from the browser. A single slider is labelled by Label and sets aria-invalid when its field has validation messages; aria-valuetext carries the culture-formatted value. In range mode the slider is a role="group" labelled by Label and each thumb is named Label plus SelectionStartAriaLabel or SelectionEndAriaLabel (English "start" and "end" by default). Vertical sliders set aria-orientation. The focused thumb shows a FocusBorder outline.'
    }
    if ($FullName -match '\.Layout\.(Stack|Spacer|Grid|GridItem)$') {
        return 'Layout only: the component renders plain div elements with no role, so reading and Tab order follow the markup order, not the visual order. Spacer is aria-hidden. Do not use Grid spans or hidden breakpoints to reorder or hide content that keyboard and screen-reader users need.'
    }
    if ($FullName -match '\.DatePicker\.Calendar$') {
        return 'Days, months, and years are native buttons inside a role="grid" with a roving tabindex, full-date labels, aria-selected, aria-current on today, and aria-disabled on blocked dates. Keys: arrows move by one cell; Home and End go to the start and end of the month, year, or decade; Page Up and Page Down change the period (Shift changes the year in the month view); Ctrl+Up zooms out and Ctrl+Down zooms in; Enter or Space chooses.'
    }
    if ($FullName -match '\.DatePicker\.DatePicker$') {
        return 'The text box is labelled by Label (or PlaceHolder) and sets aria-invalid when its field has validation messages. The calendar button exposes aria-expanded. The popup is a role="dialog" that takes focus and keeps Tab inside it. Alt+Down or F4 opens it; Escape or choosing a date closes it and returns focus to the text box. Keys inside the popup are those of Calendar.'
    }
    if ($FullName -match '\.Badge\.(Badge|CounterBadge)$') {
        return 'The badge is a span whose text is read in place. With AriaLabel it becomes role="img" with that name, which replaces the text; use it for dots, icon-only badges and counts that need context. Color alone carries no meaning for screen readers.'
    }
    if ($FullName -match '\.Badge\.PresenceBadge$') {
        return 'The badge is role="img" named by AriaLabel or by the status (for example "Busy, out of office"). The SVG inside is hidden. Statuses differ by glyph as well as color, except at the Tiny and ExtraSmall sizes.'
    }
    if ($FullName -match '\.Card\.Card$') {
        return 'A plain card is a div; with AriaLabel it is a role="group" with that name. With OnClick or IsSelectable it is a role="button" tab stop that Enter and Space activate, with aria-pressed when selectable and aria-disabled when Disabled. Without AriaLabel all of its text becomes the buttons name, so name clickable cards. The focus outline uses FocusBorder.'
    }
    if ($FullName -match '\.Divider\.Divider$') {
        return 'The divider is role="separator" with aria-orientation. Its label is read as the separators content.'
    }
    if ($FullName -match '\.Skeleton\.Skeleton$') {
        return 'While loading, the root has aria-busy="true" and a visually hidden LoadingLabel; the shapes are aria-hidden. Once IsLoading is false only ChildContent is rendered. The animation stops for prefers-reduced-motion.'
    }
    if ($FullName -match '\.Popover\.Popover$') {
        return 'The first focusable element in the trigger gets aria-haspopup="dialog", aria-expanded and aria-controls. The surface is role="dialog" labelled by the Header (or AriaLabel). Escape closes the newest open popover and returns focus to the trigger. The trigger needs a focusable element (the library''s div-based buttons are not) to be opened from the keyboard. With TrapFocus, focus moves into the surface and Tab stays inside until it closes. Without TrapFocus, Tab from the trigger reaches the surface next, because it follows the trigger in the markup.'
    }
    if ($FullName -match '\.Accordion\.Accordion$') {
        return 'The Accordion adds a plain div and no roles; keyboard and screen-reader behavior are those of its Expanders, whose headers are clickable markup without keyboard or aria-expanded support.'
    }
    if ($FullName -match '\.Tooltip\.Tooltip$') {
        return 'The bubble has role="tooltip" and the wrapper span points to it with aria-describedby while it is shown. It opens on hover and on keyboard focus inside the wrapper, stays open while the pointer is over the bubble, and Escape hides it.'
    }
    if ($FullName -match '\.MessageBar\.MessageBar$') {
        return 'The text is a live region: role="alert" with aria-live="assertive" for Error, Blocked, and SevereWarning; role="status" with aria-live="polite" otherwise. The icon is hidden from screen readers. The dismiss and expand controls are native buttons with accessible names, and the expand button sets aria-expanded.'
    }
    if ($FullName -match '\.Panel\.Panel$') {
        return 'The panel is a role="dialog" labelled by its header (or AriaLabel), with aria-modal when IsBlocking. Opening moves focus into it; a blocking panel keeps Tab inside; Escape closes it; closing returns focus to the element that had it. The close button is a native button.'
    }
    if ($FullName -match '\.Dialog\.(Dialog|DialogHost)$') {
        return 'The dialog is role="dialog" (or role="alertdialog" with IsAlert) with aria-modal, labelled by Title and described by SubText. Opening moves focus into it, Tab stays inside, Escape closes it, and closing returns focus to the element that had it. DialogHost buttons are native buttons.'
    }
    if ($FullName -match '\.ContextualMenu\.ContextualMenu$') {
        return 'Each level is a role="menu" of native buttons (or links) with role="menuitem" or "menuitemcheckbox", aria-checked, aria-haspopup, aria-expanded, and aria-disabled. Opening focuses the first item. Up and Down move (wrapping), Home and End jump, Right opens a submenu, Left or Escape closes it, Escape or Tab closes the menu, and Enter or Space chooses. Focus returns to the element that opened the menu. In a right-click area, Shift+F10 or the Menu key on focused content opens the menu; a menu with no AriaLabel or TargetID is named "Context menu".'
    }
    if ($FullName -match '\.CommandBar\.CommandBar$') {
        return 'The bar is a role="toolbar" with one tab stop: Left and Right move between commands (wrapping), Home and End jump. Commands are native buttons or links; icon-only commands use Text as aria-label. Submenu and overflow buttons expose aria-haspopup and aria-expanded and open with Enter, Space, or Down.'
    }
    if ($FullName -match '\.Breadcrumb\.Breadcrumb$') {
        return 'The path is a nav landmark (AriaLabel) with an ordered list. The last step has aria-current="page". The overflow button is a native button with aria-haspopup and aria-expanded that opens a ContextualMenu.'
    }
    if ($FullName -match '\.ProgressBar\.ProgressBar$') {
        return 'The bar is role="progressbar" named by Label (or AriaLabel) and described by Description, with aria-valuemin 0, aria-valuemax 100, aria-valuenow as the percentage, and aria-valuetext when set. Indeterminate bars omit the value. Reduced-motion users get a still bar.'
    }
    if ($FullName -match '\.SearchBox\.SearchBox$') {
        return 'The root has role="search" and the input role="searchbox" with AriaLabel as its name. The clear button is a native button with ClearButtonAriaLabel and returns focus to the input.'
    }
    if ($FullName -match '\.Toast\.ToastHost$') {
        return 'Each position stack is a polite live region named by AriaLabel; Error toasts use role="alert". Toasts never take focus. Close buttons are native buttons. With PauseProgressOnHover, focus inside a toast pauses it like hovering does.'
    }
    if ($FullName -match '\.DataGrid\.DataGrid`1$') {
        return 'The table has role="grid", aria-rowcount, aria-colcount, aria-multiselectable in Extended mode and aria-busy while loading. Rows carry aria-rowindex and aria-selected; hierarchy rows aria-level and aria-expanded. Only the primary sort column gets aria-sort; sort changes are announced in a polite live region. The grid has one tab stop: arrow keys move between cells, Home and End go to the first and last cell of the row, Ctrl+Home and Ctrl+End to the first and last cell of the grid, Page Up and Page Down move ten rows. Space and Enter select the focused row (Space adds to an Extended selection), Ctrl+A selects all, + and - expand and collapse child rows and details. On a header, Enter sorts, Shift+Enter adds a sort level, + and - resize the column, Shift+R resets widths, and Alt+Down, Shift+F10 or the Menu key open the column menu, which offers sorting, filtering, resizing, and moving without a pointer. Expand buttons are native buttons with aria-expanded; selection boxes are role="checkbox" with aria-checked (mixed for a partial select-all). Set AriaLabel to name the grid.'
    }
    if ($FullName -match '\.DataGrid\.DataGrid(Text|Template|CheckBox|Select)Column`\d$') {
        return 'Columns render no markup of their own; the DataGrid draws their header (role="columnheader") and cells (role="gridcell") and provides the keyboard behavior. Header is the accessible name of the column and of its options button, so set it even when HeaderTemplate is used.'
    }
    if ($FullName -match '\.DataPager\.DataPager$') {
        return 'The pager is a nav landmark named by AriaLabel. Every control is a native button with an accessible name; the current page has aria-current="page", and unavailable buttons are disabled. The "Page x of y" label is a polite live region.'
    }
    if ($FullName -match '\.SubmitButton$') {
        return 'The root is a native button with built-in keyboard activation and disabled semantics. Supply meaningful Text; Icon has no separate accessible-label parameter, and the busy spinner does not add a live-region announcement.'
    }
    if ($FullName -match '\.(BaseButton|CompoundButton|DefaultButton|IconButton|NavButton|TemplateButton|CheckBox|Toggle|FloatingActionButton)$') {
        return 'The interactive surface is div-based. Add an accessible wrapper or extend the component before relying on keyboard activation, native disabled behavior, or button/checkbox semantics.'
    }
    if ($FullName -match '\.(Modal|Callout|LightDismiss)$') {
        return 'Overlay visibility is implemented, but focus trapping, focus restoration, Escape handling, and complete dialog semantics are not supplied automatically.'
    }
    if ($FullName -match '\.(TextField|ValidationInput|SpinButton)$') {
        return 'Use a visible label and stable ID where supported. Validation and masking do not replace accessible instructions or error association.'
    }
    return 'Inspect the rendered markup before assuming ARIA roles or keyboard behavior; the component does not add accessibility behavior beyond what is present in its source markup.'
}

function Get-ParameterNote($parameter) {
    $name = $parameter.name
    if ($name -eq 'SelectionChanged' -and $parameter.declaredBy -like 'DataGrid*') { return 'Invoked after the selection changes, with added and removed rows.' }
    if ($name -eq 'PageIndexChanged' -and $parameter.declaredBy -eq 'DataPager') { return 'Invoked after the user moves to another page, with the zero-based index; not a binding pair.' }
    if ($name.EndsWith('Changed')) { return "Binding callback paired with $($name.Substring(0, $name.Length - 7)); normally supplied by @bind syntax." }
    $notes = @{
        'AdditionalAttributes'='Unmatched HTML attributes inherited from InputBase and applied to the input.'
        'ChildContent'='Child markup rendered by the component.'; 'Content'='Named body fragment.'; 'Header'='Header text or named header fragment, according to the declared type.'
        'Style'='Inline CSS appended to the component root.'; 'Class'='Additional CSS class string.'; 'ClassName'='Additional CSS class string inherited from the library base type.'; 'ID'='DOM id; required by masking features.'
        'Text'='Primary display text.'; 'Label'='Visible label text.'; 'Disabled'='Prevents the component action using component logic.'; 'OnClick'='Invoked for an accepted click.'; 'OnClickStopPropagation'='Controls Blazor click event propagation.'
        'Value'='Current value.'; 'ValueExpression'='Expression used by InputBase/EditContext validation.'; 'DisplayName'='Display name used in validation messages.'
        'IsChecked'='Current WPF-style checked state.'; 'IsOpen'='Current overlay/expansion state.'; 'ShowWindow'='Current modal visibility state.'; 'IsLoading'='Controls spinner visibility.'
        'SelectedItem'='Current single selected item.'; 'SelectedItems'='Current multi-selection.'; 'ItemsSource'='Items rendered by the component.'; 'ItemTemplate'='Template used to render an item.'
        'Width'='CSS width value.'; 'Height'='Height value; consult the exact type for pixels versus CSS text.'; 'MaxWidth'='CSS max-width value.'
        'Icon'='IconTypes value rendered by the component.'; 'IconType'='IconTypes value mapped to a Fabric icon class.'; 'PlaceHolder'='Input placeholder text; spelling is part of the public API.'
        'Type'='Selects the component input/behavior mode.'; 'Mask'='Mask passed to the bundled IMask integration.'; 'OnBlur'='Invoked when the input loses focus.'
        'TargetID'='DOM id of the element used for positioning.'; 'CanLightDismiss'='Allows backdrop/outside-click dismissal.'; 'Layer'='Explicit z-index/layer value.'
        'RenderFragment'='Template content.'; 'CreateNewItem'='Converts entered text into T.'; 'GetItems'='Loads child tree items for a parent and virtualization request.'
        'SelectedDate'='Current WPF-style selected date; null when nothing is selected.'; 'SelectedDateExpression'='Supplied by @bind-SelectedDate; identifies the field for EditContext validation.'; 'EditContext'='Supplied by an enclosing EditForm.'
        'DisplayDate'='Month the calendar shows; on DatePicker, used when nothing is selected.'; 'DisplayDateStart'='First date that can be chosen (inclusive).'; 'DisplayDateEnd'='Last date that can be chosen (inclusive).'
        'BlackoutDates'='Days and ranges that cannot be chosen.'; 'DisplayMode'='Month, year, or decade view.'; 'FirstDayOfWeek'='First weekday column; null follows the culture.'; 'IsTodayHighlighted'='Marks today in the grid.'
        'Culture'='Names and date patterns; null uses CultureInfo.CurrentCulture. Replaces WPF Language.'; 'OnDateActivated'='Invoked when the user chooses a day, even one already selected.'
        'ContentTemplate'='Rich content; takes precedence over Content.'; 'Placement'='Preferred side or alignment; flips to stay in the window.'; 'ShowDelay'='Milliseconds before opening.'; 'HideDelay'='Milliseconds before closing.'
        'MessageBarType'='Info, Error, Blocked, SevereWarning, Success, or Warning.'; 'Actions'='Buttons or links shown with the message.'; 'Truncated'='On one line, cut the text off and add an expand button.'
        'CanDismiss'='Shows a close button.'; 'OnDismiss'='Invoked when the user closes the component.'; 'DismissButtonAriaLabel'='Accessible name of the close button.'; 'CloseButtonAriaLabel'='Accessible name of the close button.'; 'AriaLabel'='Accessible name used when there is no visible title.'
        'HeaderText'='Header text; Header wins when both are set.'; 'Footer'='Content pinned under the body, usually action buttons.'; 'PanelSize'='Small, Medium, Large, ExtraLarge, or Custom.';
        'IsBlocking'='Blocks the page behind; see behavior below for what else it controls.'; 'ShowCloseButton'='Shows an X button in the header.'; 'MinWidth'='CSS minimum width.'
        'OnItemClick'='Invoked after a command item is chosen and the menu has closed.'; 'SubText'='Message under the title.'; 'IsAlert'='Uses role="alertdialog".'
        'Minimum'='Start of the Value range.'; 'Maximum'='End of the Value range.'; 'IsIndeterminate'='Animated bar for work of unknown length; Value is ignored.'; 'Description'='Text under the bar.'; 'BarHeight'='Bar thickness in pixels.'; 'AriaValueText'='Spoken value instead of the percentage.'
        'OnSearch'='Invoked with the text on Enter, or after typing pauses when SearchDelay is set.'; 'OnClear'='Invoked when the clear button or Escape empties the box.'; 'SearchDelay'='Milliseconds without typing before OnSearch runs; 0 searches only on Enter.'; 'Underlined'='Draws only a bottom border.'; 'ShowIcon'='Shows the search or level icon.'; 'ClearButtonAriaLabel'='Accessible name of the clear button.'
        'OverflowItems'='Commands always in the overflow menu.'; 'FarItems'='Commands at the end of the bar; they never overflow.'; 'OverflowButtonAriaLabel'='Accessible name of the overflow button.'
        'MaxDisplayedItems'='Most steps shown; 0 shows as many as fit.'; 'OverflowIndex'='Steps kept before the overflow menu.'; 'OverflowAriaLabel'='Accessible name of the overflow button and menu.'
        'Timeout'='Seconds before a toast closes.'; 'DisableTimeout'='Toasts stay until closed.'; 'MaxToastCount'='Most toasts on screen; later ones wait in a queue.'; 'RemoveToastsOnNavigation'='Clears toasts and the queue when the location changes.'; 'ShowProgressBar'='Shows a countdown bar.'; 'CloseButtonContent'='Replaces the close button icon.'; 'PauseProgressOnHover'='Pauses the countdown on hover or focus.'; 'ExtendedTimeout'='Seconds left after hover ends; 0 resumes the remaining time.'; 'NewestOnTop'='Shows new toasts first in their stack.'
        'InfoIcon'='Replaces the info icon.'; 'SuccessIcon'='Replaces the success icon.'; 'WarningIcon'='Replaces the warning icon.'; 'ErrorIcon'='Replaces the error icon.'; 'InfoClass'='Extra CSS classes for info toasts.'; 'SuccessClass'='Extra CSS classes for success toasts.'; 'WarningClass'='Extra CSS classes for warning toasts.'; 'ErrorClass'='Extra CSS classes for error toasts.'; 'CustomClass'='Extra CSS classes for custom component toasts.'
        'IsDropDownOpen'='Current calendar popup state.'; 'SelectedDateFormat'='Long or short culture date pattern.'; 'CalendarOpened'='Invoked after the popup opens.'; 'CalendarClosed'='Invoked after the popup closes.'; 'DateValidationError'='Invoked when typed text is refused.'
        'ItemsProvider'='Callback that loads one page or window of rows; use instead of ItemsSource.'; 'ItemKey'='Stable key per row for @key, selection and expanded state.'; 'ChildItemsSource'='Child rows of each item; makes the grid hierarchical.'; 'IsHierarchyExpandedByDefault'='Whether hierarchy rows start expanded.'
        'AutoGenerateColumns'='Adds a column per public simple-typed property, after declared columns.'; 'ColumnWidth'='Default column width in DataGridLength form (*, 2*, Auto, pixels).'; 'AutoFit'='Sizes columns to their widest content when data first loads.'
        'CanUserSortColumns'='Lets the user sort from headers.'; 'CanUserResizeColumns'='Lets the user resize columns.'; 'CanUserReorderColumns'='Lets the user move columns.'; 'FrozenColumnCount'='Leading columns that stay in place when scrolling sideways.'; 'FrozenEndColumnCount'='Trailing columns that stay in place when scrolling sideways.'
        'ColumnReordered'='Invoked after the user moves a column.'; 'Sorting'='Invoked before a sort change; set Handled to cancel it.'; 'SelectionMode'='None, Single, or Extended.'; 'SelectionChanged'='Invoked after the selection changes, with added and removed rows.'
        'PagingSource'='Shared PaginationState; the grid shows one page at a time.'; 'AutoPageSize'='Sets the page size to the rows that fit the grid height.'; 'EnableRowVirtualization'='Renders only the rows in view; needs a grid height.'; 'RowHeight'='Row height in pixels; also the virtualization item size.'; 'OverscanCount'='Extra rows rendered around the visible ones when virtualizing.'
        'RowDetailsTemplate'='Content of the details area under a row.'; 'RowDetailsVisibilityMode'='When details show: Collapsed, Visible, VisibleWhenSelected, or VisibleWhenToggled.'; 'HasRowDetails'='Decides per row whether it has details.'; 'RowClass'='CSS class per row.'; 'RowStyle'='Inline CSS per row''s cells.'
        'RowClick'='Invoked when a row is clicked, after selection updates.'; 'RowDoubleClick'='Invoked when a row is double-clicked.'; 'CellClick'='Invoked when a cell is clicked.'
        'GridLinesVisibility'='All, Horizontal, Vertical, or None.'; 'HeadersVisibility'='Column shows the header row; None hides it.'; 'IsHeaderSticky'='Keeps the header visible while scrolling; needs a grid height.'; 'AlternatingRowBackground'='CSS color of every other row, such as a palette variable.'; 'ShowHover'='Highlights the row under the pointer.'; 'TextWrapping'='NoWrap or Wrap for cell text.'
        'Loading'='Forces the loading state; null shows it while an ItemsProvider loads.'; 'LoadingContent'='Replaces the default loading spinner.'; 'EmptyContent'='Replaces the default no-data text.'; 'ErrorContent'='Shown when loading fails and HandleLoadingError returned true.'; 'HandleLoadingError'='Returns true to show a loading exception in the grid instead of rethrowing it.'; 'Strings'='All grid text, for translation.'
        'HeaderTemplate'='Custom header content; Header stays the accessible name.'; 'CanUserSort'='Overrides CanUserSortColumns for this column.'; 'CanUserResize'='Overrides CanUserResizeColumns for this column.'; 'CanUserReorder'='Overrides CanUserReorderColumns for this column.'; 'SortDirection'='Initial sort; such columns form the default sort in declaration order.'; 'SortMemberPath'='Property path used to sort when the column has no other sort.'
        'IsVisible'='Hides the column without removing it.'; 'DisplayIndex'='Initial zero-based column position.'; 'HorizontalContentAlignment'='Left, Center, Right, or Stretch.'; 'ShowCellToolTip'='Shows each cell''s text as a tooltip.'; 'ColumnOptions'='Content, such as a filter, opened from the column menu.'; 'IsFiltered'='Shows a filter indicator in the header.'; 'PlaceholderTemplate'='Cell content while a virtualized row loads.'; 'IsHierarchyColumn'='Draws the hierarchy indent and expand button in this column.'
        'Binding'='The bound value as an expression, such as x => x.Name.'; 'StringFormat'='Format such as C2 or {0:N0} kg, as WPF StringFormat.'; 'Comparer'='Compares values when sorting.'; 'CellTemplate'='Content of each cell, given the row item.'; 'CellText'='Text of a cell for tooltips.'; 'SortBy'='How the column sorts, built with DataGridSort.'
        'Source'='The PaginationState shared with a DataGrid.'; 'NumericButtonCount'='Most numbered page buttons shown at once.'; 'AutoEllipsis'='Shows … on outer numbered buttons when more pages exist.'; 'PageSizeOptions'='Page sizes offered in a picker; null hides it.'; 'SummaryTemplate'='Replaces the item summary.'; 'SummaryFormat'='Summary format: {0} first, {1} last, {2} count.'; 'PageLabelFormat'='Page label format: {0} page, {1} page count.'; 'PageSizeLabel'='Label of the page-size picker.'
        'FirstPageAriaLabel'='Accessible name of the first-page button.'; 'PreviousPageAriaLabel'='Accessible name of the previous-page button.'; 'NextPageAriaLabel'='Accessible name of the next-page button.'; 'LastPageAriaLabel'='Accessible name of the last-page button.'; 'PageAriaLabelFormat'='Accessible name of a numbered button; {0} is the page.'; 'PageIndexChanged'='Invoked after the user moves to another page, with the zero-based index.'
    }
    $scoped = @{
        'MessageBar.IsMultiline'='Wrap text and put actions below it; false keeps one line.'
        'Panel.Position'='Window edge the panel slides in from.'
        'ContextualMenu.Items'='Menu entries as ContextualMenuItem objects.'
        'Dialog.Title'='Dialog title text.'
        'ContextualMenu.ChildContent'='Content whose right-click opens the menu at the pointer.'
        'CommandBar.Items'='Commands at the start of the bar; they overflow from the end.'
        'Breadcrumb.Items'='The path, root first; the last item is the current page.'
        'ToastHost.Position'='Where toasts stack unless a toast sets its own position.'
        'ProgressBar.Value'='Progress between Minimum and Maximum.'
        'Stack.Spacing'='CSS length between children.'
        'Stack.Orientation'='Vertical (default) or Horizontal stacking direction.'
        'Stack.Wrap'='Moves children that do not fit onto another line.'
        'Spacer.Size'='CSS length of the gap; empty fills free space.'
        'Grid.Spacing'='CSS length between rows and columns.'
        'GridItem.Xs'='Columns (1-12) at every width; 0 hides. Defaults to 12.'
        'GridItem.Sm'='Columns from 600px; unset inherits Xs.'
        'GridItem.Md'='Columns from 960px; unset inherits Sm.'
        'GridItem.Lg'='Columns from 1280px; unset inherits Md.'
        'GridItem.Xl'='Columns from 1920px; unset inherits Lg.'
        'GridItem.Xxl'='Columns from 2560px; unset inherits Xl.'
        'Slider.WholeValue'='Value of a Whole slider.'
        'Slider.DecimalValue'='Value of a Decimal slider.'
        'Slider.WholeValueExpression'='Field expression for EditForm validation; supplied by @bind-WholeValue.'
        'Slider.DecimalValueExpression'='Field expression for EditForm validation; supplied by @bind-DecimalValue.'
        'Slider.IsSelectionRangeEnabled'='Shows two thumbs bound to the *SelectionStart and *SelectionEnd parameters.'
        'Slider.WholeSelectionStart'='Lower value of a Whole range.'
        'Slider.WholeSelectionEnd'='Upper value of a Whole range.'
        'Slider.DecimalSelectionStart'='Lower value of a Decimal range.'
        'Slider.DecimalSelectionEnd'='Upper value of a Decimal range.'
        'Badge.Text'='Badge text; ignored when ChildContent is set.'
        'Badge.Icon'='Optional IconTypes glyph shown next to the text.'
        'Badge.IconPosition'='Whether the icon sits Before or After the text.'
        'Badge.Appearance'='Filled, Ghost, Outline or Tint.'
        'Badge.Color'='Meaning of the badge: Brand, Danger, Important, Informative, Severe, Subtle, Success or Warning.'
        'Badge.Size'='Height; Tiny and ExtraSmall are dots without text.'
        'Badge.Shape'='Circular, Rounded or Square corners.'
        'Badge.AriaLabel'='Accessible name; makes the badge role="img".'
        'CounterBadge.Count'='The number shown.'
        'CounterBadge.OverflowCount'='Largest number shown before "{OverflowCount}+".'
        'CounterBadge.ShowZero'='Show the badge when Count is 0.'
        'CounterBadge.IsDot'='Show a dot instead of the number.'
        'CounterBadge.Appearance'='Filled or Ghost; other values render as Filled.'
        'CounterBadge.AriaLabel'='Accessible name, for example "5 unread messages".'
        'PresenceBadge.Status'='The availability to show.'
        'PresenceBadge.IsOutOfOffice'='Draws the status as a ring.'
        'PresenceBadge.Size'='Diameter; Tiny and ExtraSmall omit the glyph.'
        'PresenceBadge.AriaLabel'='Accessible name; defaults to the status label.'
        'PersonaViewModel.Presence'='PresenceStatus shown as a badge on the avatar; null shows none.'
        'PersonaViewModel.IsOutOfOffice'='Draws the presence badge as a ring.'
        'PersonaViewModel.UserImage'='Image URL shown instead of the initials.'
        'Card.Image'='Preview area above the content, or to its left when horizontal.'
        'Card.Footer'='Footer area, usually actions.'
        'Card.Orientation'='Vertical (default) or Horizontal layout of image and content.'
        'Card.Appearance'='Filled, FilledAlternative, Outline or Subtle surface.'
        'Card.OnClick'='Makes the card clickable; invoked on click, Enter or Space.'
        'Card.IsSelectable'='Clicking toggles IsSelected and shows a check.'
        'Card.IsSelected'='Current selection state of a selectable card.'
        'Card.Disabled'='Ignores clicks on a clickable or selectable card and dims it.'
        'Card.AriaLabel'='Accessible name of the card.'
        'Divider.Orientation'='Horizontal (default) or Vertical line.'
        'Divider.ChildContent'='Optional label shown in the line.'
        'Divider.ContentAlignment'='Label position: Left, Center or Right.'
        'Divider.Appearance'='Line color: Default, Subtle, Brand or Strong.'
        'Divider.Inset'='Indents the line from both ends.'
        'Skeleton.IsLoading'='True shows the placeholder; false shows ChildContent.'
        'Skeleton.ChildContent'='The real content, shown once IsLoading is false.'
        'Skeleton.Template'='Custom placeholder markup shown instead of Shape.'
        'Skeleton.Shape'='Rectangle, Circle or Text.'
        'Skeleton.Animation'='Wave, Pulse or None.'
        'Skeleton.Width'='CSS width; 100% by default, 32px for a circle.'
        'Skeleton.Height'='CSS height; 16px rectangle, the width for a circle, 12px per text line.'
        'Skeleton.Lines'='Number of text lines for the Text shape.'
        'Skeleton.LoadingLabel'='Visually hidden text read while loading.'
        'Popover.ChildContent'='The trigger; a click toggles the popover.'
        'Popover.Header'='Heading of the surface; also its accessible name.'
        'Popover.Body'='Content of the surface; may be interactive.'
        'Popover.Placement'='Preferred side of the trigger; flips when there is no room.'
        'Popover.ShowBeak'='Draws an arrow pointing at the trigger.'
        'Popover.Width'='CSS width of the surface; by default it fits its content up to 360px.'
        'Popover.Disabled'='Ignores trigger clicks and closes an open popover.'
        'Popover.TrapFocus'='Moves focus inside on open and keeps Tab inside.'
        'Popover.AriaLabel'='Accessible name of the surface when there is no Header.'
        'Popover.OnOpen'='Invoked after the popover opens.'
        'Popover.OnClose'='Invoked after the popover closes.'
        'ExpanderViewModel.ParentAccordion'='The enclosing Accordion, supplied by it; not an attribute.'
        'Accordion.ChildContent'='The Expanders, in order.'
        'Accordion.SelectedIndex'='Index of the open Expander, or -1.'
        'Accordion.AllowMultipleOpen'='Lets several Expanders stay open.'
        'Accordion.AllowCollapseAll'='When false, the last open Expander stays open when clicked.'
        'Slider.MinValue'='Lowest value.'
        'Slider.MaxValue'='Highest value.'
        'Slider.IncrementAmount'='Step for the arrow keys and dragging; 0 or less uses 1 (Whole) or 0.1 (Decimal).'
        'Slider.RoundingPlaces'='Decimal places kept by a Decimal slider.'
        'Slider.TickFrequency'='Distance between tick marks.'
        'Slider.TickPlacement'='Where tick marks are drawn; None draws none.'
        'Slider.IsSnapToTickEnabled'='Stops the thumb only on tick marks.'
        'Slider.Orientation'='Horizontal (default) or Vertical.'
        'Slider.IsDirectionReversed'='Puts the minimum on the right, or at the top when vertical.'
        'Slider.ShowValue'='Shows the value or range next to the slider.'
        'Slider.LabelPosition'='Above (default) or Left of the slider.'
        'Slider.Width'='Length of a horizontal slider.'
        'Slider.Height'='Length of a vertical slider.'
        'Slider.SelectionStartAriaLabel'='Added to Label to name the start thumb.'
        'Slider.SelectionEndAriaLabel'='Added to Label to name the end thumb.'
        'Nav.IsCollapsed'='Shows the icon-only rail.'
        'Nav.Width'='CSS width when expanded.'
        'Nav.CollapsedWidth'='CSS width of the icon rail.'
        'Nav.ShowCollapseButton'='Shows a menu button that toggles IsCollapsed.'
        'Nav.CollapseButtonAriaLabel'='Accessible name and tooltip of the collapse button.'
        'Nav.AriaLabel'='Accessible name of the nav landmark.'
        'NavGroup.IsExpanded'='Whether the group''s items are shown.'
        'NavGroup.Text'='Header text; also the tooltip and accessible name in the rail.'
        'NavItem.Text'='Link text; also the tooltip and accessible name in the rail.'
        'NavItem.Href'='Address to go to; "" is the app root. Null makes the item a button.'
        'NavItem.Match'='Prefix (default) or All, as Blazor''s NavLink.'
        'NavItem.OnClick'='Invoked when the item is clicked, before any navigation.'
        'NavItem.ChildContent'='Replaces Text in the expanded Nav.'
        'TimePicker.SelectedTime'='Chosen time of day; null when empty.'
        'TimePicker.SelectedTimeExpression'='Field expression for EditForm validation; supplied by @bind-SelectedTime.'
        'TimePicker.MinTime'='Earliest time that can be chosen (inclusive).'
        'TimePicker.MaxTime'='Latest time that can be chosen (inclusive).'
        'TimePicker.MinuteIncrement'='Minutes between the times in the list.'
        'TimePicker.SelectedTimeFormat'='Short (hours and minutes) or Long (with seconds), in the culture''s pattern.'
        'TimePicker.Culture'='Culture for reading and writing times; null uses the current culture.'
        'TimePicker.IsDropDownOpen'='Whether the list of times is open.'
        'TimePicker.ClockButtonAriaLabel'='Accessible name of the clock button.'
        'TimePicker.DropDownOpened'='Invoked after the list opens.'
        'TimePicker.DropDownClosed'='Invoked after the list closes.'
        'TimePicker.TimeValidationError'='Invoked with the text and reason when typed text is rejected.'
        'DateTimePicker.SelectedDateTime'='Chosen date and time; null until a date is chosen.'
        'DateTimePicker.SelectedDateTimeExpression'='Field expression for EditForm validation; supplied by @bind-SelectedDateTime.'
        'DateTimePicker.DefaultTime'='Time used when a date is chosen without one.'
        'DateTimePicker.MinTime'='Earliest time on any day (inclusive).'
        'DateTimePicker.MaxTime'='Latest time on any day (inclusive).'
        'DateTimePicker.MinuteIncrement'='Minutes between the times in the list.'
        'DateTimePicker.SelectedDateFormat'='How the date box writes the date; defaults to Short.'
        'DateTimePicker.SelectedTimeFormat'='How the time box writes the time.'
        'DateTimePicker.DatePlaceHolder'='Placeholder and accessible name of the date box.'
        'DateTimePicker.TimePlaceHolder'='Placeholder and accessible name of the time box.'
        'DateTimePicker.Width'='CSS width of both boxes together.'
        'DateTimePicker.DateValidationError'='Passed to the inner DatePicker.'
        'DateTimePicker.TimeValidationError'='Passed to the inner TimePicker.'
        'DropDownViewModel<TItem>.IsEditable'='Shows a text box that filters the list as you type (WPF ComboBox.IsEditable).'
        'DropDownViewModel<TItem>.Text'='Editable: the text in the box; changes on every keystroke.'
        'DropDownViewModel<TItem>.PlaceHolder'='Editable: placeholder and, without a Label, accessible name of the text box.'
        'DropDownViewModel<TItem>.ItemText'='Editable: text shown for and matched against an item; null uses ToString().'
        'DropDownViewModel<TItem>.FilterMode'='Editable: Contains (default), StartsWith, or None.'
        'DropDownViewModel<TItem>.ItemsProvider'='Editable: loads items for the typed text; replaces ItemsSource filtering.'
        'DropDownViewModel<TItem>.SearchDelay'='Editable: milliseconds after typing stops before ItemsProvider runs.'
        'DropDownViewModel<TItem>.AllowCustomValue'='Editable: keeps typed text that matches no item.'
        'DropDownViewModel<TItem>.CreateNewItem'='Editable: turns typed text into a new item when AllowCustomValue is true.'
        'DropDownViewModel<TItem>.SelectedItemTemplate'='Editable multi-select: content of each chip.'
        'DropDownViewModel<TItem>.MaxDropDownHeight'='Editable: largest list height as a CSS length.'
        'DropDownViewModel<TItem>.EmptyText'='Editable: shown when no item matches.'
        'DropDownViewModel<TItem>.LoadingText'='Editable: shown while ItemsProvider runs.'
        'DropDownViewModel<TItem>.RemoveItemAriaLabel'='Editable multi-select: chip remove button name; {0} is the item text.'
        'SearchBox.Value'='The text; changes on every keystroke.'
        'DataGrid<TItem>.ItemsSource'='Rows to show; an IQueryable is queried as is, an INotifyCollectionChanged source refreshes the grid.'
        'DataGridColumnBase<TItem>.Context'='Supplied by the parent DataGrid; never set it.'
        'DataGridColumnBase<TItem>.Width'='Column width in WPF DataGridLength form: *, 2*, Auto, pixels such as 120, or a CSS length; null uses the grid ColumnWidth.'
        'DataGridColumnBase<TItem>.MinWidth'='Narrowest width, by layout or by resizing.'
        'DataGridColumnBase<TItem>.Header'='Header text; also the accessible name of the column.'
        'DataGridTextColumn<TItem, TValue>.Culture'='Culture used to format values; null uses the current culture.'
    }
    $scopedKey = "$($parameter.declaredBy).$name"
    if ($scoped.ContainsKey($scopedKey)) { return $scoped[$scopedKey] }
    if ($name -eq 'Content' -and $parameter.type -eq 'string') { return 'Tooltip text.' }
    if ($name -eq 'Width' -and $parameter.declaredBy -eq 'Panel') { return 'CSS width used when PanelSize is Custom.' }
    if ($name -eq 'MaxWidth' -and $parameter.declaredBy -eq 'Dialog') { return 'CSS max-width of the dialog.' }
    if ($notes.ContainsKey($name)) { return $notes[$name] }
    return 'Public component parameter; see behavior and gotchas below for component-specific effects.'
}

function Get-Examples($component) {
    $name = $component.name
    $generic = if ($component.genericParameters.Count -gt 0) { ' ' + (($component.genericParameters | ForEach-Object { "$_=`"string`"" }) -join ' ') } else { '' }
    $minimal = "<$name$generic />"
    $advanced = $minimal
    switch -Wildcard ($component.fullName) {
        '*.Button.BaseButton' { $minimal='<BaseButton Text="Save" OnClick="Save" />'; $advanced='<BaseButton Text="Save" Icon="IconTypes.CheckMark" IsPrimary="true" ShowIsBusy="true" OnClick="SaveAsync" />' }
        '*.Button.CompoundButton' { $minimal='<CompoundButton Text="Publish" SecondaryText="Make this visible" OnClick="Publish" />'; $advanced='<CompoundButton Text="Delete" SecondaryText="Cannot be undone" IsPrimary="true" Disabled="@isLocked" OnClick="Delete" />' }
        '*.Button.DefaultButton' { $minimal='<DefaultButton Text="Save" OnClick="Save" />'; $advanced='<DefaultButton Text="Save" IsPrimary="true" Icon="IconTypes.CheckMark" ShowIsBusy="true" OnClick="SaveAsync" />' }
        '*.Button.HyperLinkButton' { $minimal='<HyperLinkButton Text="Documentation" Url="/docs" />'; $advanced='<HyperLinkButton Text="Open report" Url="/report" TargetType="TargetTypes.Blank" Icon="IconTypes.ReceiptProcessing" />' }
        '*.Button.IconButton' { $minimal='<IconButton Icon="IconTypes.Settings" OnClick="OpenSettings" />'; $advanced='<IconButton Icon="IconTypes.Delete" Disabled="@isLocked" ID="delete-action" OnClick="Delete" />' }
        '*.Button.NavButton' { $minimal='<NavButton Text="Home" Href="/" />'; $advanced='<NavButton Text="Settings" Href="/settings" Icon="IconTypes.Settings" IsPrimary="true" />' }
        '*.Button.PostButton' { $minimal='<PostButton Text="Submit" Url="/orders" />'; $advanced='<PostButton Text="Submit" Url="/orders" FormID="order-form" HiddenValues="@fields" IsPrimary="true" />' }
        '*.Button.SubmitButton' { $minimal="<EditForm Model=`"@model`" OnValidSubmit=`"SaveAsync`">`n    <DataAnnotationsValidator />`n    <SubmitButton Text=`"Save`" IsPrimary=`"true`" />`n</EditForm>"; $advanced="<EditForm Model=`"@model`" OnValidSubmit=`"CreateAccountAsync`">`n    <DataAnnotationsValidator />`n    <SubmitButton Text=`"Create account`"`n                  Icon=`"IconTypes.CheckMark`"`n                  IsPrimary=`"true`"`n                  Disabled=`"@saving`"`n                  OnClick=`"RecordSubmitAttempt`"`n                  OnClickStopPropagation=`"true`" />`n</EditForm>" }
        '*.Button.SplitButton*' { $minimal='<SplitButton TItem="string" ItemsSource="@actions" SelectedItemTemplate="@RenderAction" DropDownTemplate="@RenderAction" />'; $advanced='<SplitButton TItem="string" Text="Run" ItemsSource="@actions" @bind-SelectedItem="selectedAction" CanLightDismiss="true" SelectedItemTemplate="@RenderAction" DropDownTemplate="@RenderAction" />' }
        '*.Button.TemplateButton' { $minimal='<TemplateButton><span>Custom action</span></TemplateButton>'; $advanced='<TemplateButton Border="none" BorderRadius="12px" OnClick="Run"><strong>Run</strong></TemplateButton>' }
        '*.BottomNavigationBar.BottomNavigationBar' { $minimal='<BottomNavigationBar><NavigationItem Text="Home" Url="/" Icon="IconTypes.Bank" /></BottomNavigationBar>'; $advanced='<BottomNavigationBar Class="app-nav" Style="height:64px"><NavigationItem Text="Home" Url="/" Icon="IconTypes.Bank" IsActive="true" /><NavigationItem Text="Search" Url="/search" Icon="IconTypes.Search" /></BottomNavigationBar>' }
        '*.BottomNavigationBar.NavigationItem' { $minimal='<NavigationItem Text="Home" Url="/" Icon="IconTypes.Bank" />'; $advanced='<NavigationItem Text="Profile" Url="/profile" ImageUrl="images/user.png" ActiveImageUrl="images/user-active.png" IsActive="@isProfile" />' }
        '*.Breadcrumb.Breadcrumb' { $minimal='<Breadcrumb Items="path" />'; $advanced="<Breadcrumb Items=`"path`"`n            MaxDisplayedItems=`"4`"`n            OverflowIndex=`"1`"`n            AriaLabel=`"Folder path`"`n            OnItemClick=`"Navigate`" />`n`n@code {`n    List<BreadcrumbItem> path = new()`n    {`n        new() { Text = `"Home`", Href = `"/`" },`n        new() { Text = `"Projects`", Key = `"projects`" },`n        new() { Text = `"Report`" }`n    };`n`n    void Navigate(BreadcrumbItem item) { }`n}" }
        '*.CommandBar.CommandBar' { $minimal='<CommandBar Items="commands" OnItemClick="Run" />'; $advanced="<CommandBar Items=`"commands`"`n            OverflowItems=`"moreCommands`"`n            FarItems=`"viewCommands`"`n            AriaLabel=`"File commands`"`n            OverflowButtonAriaLabel=`"More file commands`"`n            OnItemClick=`"Run`" />`n`n@code {`n    List<ContextualMenuItem> commands = new()`n    {`n        new() { Text = `"New`", Icon = IconTypes.Edit, SubMenuItems = new() { new() { Text = `"Email`" } } },`n        new() { Text = `"Filter`", Icon = IconTypes.Filter, CanCheck = true },`n        new() { ItemType = ContextualMenuItemType.Divider },`n        new() { Text = `"Delete`", Icon = IconTypes.Delete }`n    };`n    List<ContextualMenuItem> moreCommands = new() { new() { Text = `"Move to`" } };`n    List<ContextualMenuItem> viewCommands = new() { new() { Text = `"Settings`", Icon = IconTypes.Settings, IconOnly = true } };`n`n    void Run(ContextualMenuItem item) { }`n}" }
        '*.Callout.Callout' { $minimal='<Callout TargetID="help-button" @bind-IsOpen="showHelp"><p>Help text</p></Callout>'; $advanced='<Callout TargetID="actions" Width="360px" ItemsPanelHeight="240" CanLightDismiss="true" @bind-IsOpen="open" OnClose="Closed"><p>Actions</p></Callout>' }
        '*.ContextualMenu.ContextualMenu' { $minimal="<ContextualMenu Items=`"items`" OnItemClick=`"Chosen`">`n    <div tabindex=`"0`">Right-click me</div>`n</ContextualMenu>"; $advanced="<button type=`"button`" id=`"more-actions`" @onclick=`"() => open = !open`">More</button>`n<ContextualMenu TargetID=`"more-actions`"`n                Items=`"items`"`n                @bind-IsOpen=`"open`"`n                Placement=`"ContextualMenuPlacement.BottomEnd`"`n                MinWidth=`"220px`"`n                AriaLabel=`"More actions`"`n                OnItemClick=`"Chosen`" />`n`n@code {`n    bool open;`n    List<ContextualMenuItem> items = new()`n    {`n        new() { Key = `"rename`", Text = `"Rename`", Icon = IconTypes.Edit, SecondaryText = `"F2`" },`n        new() { Key = `"wrap`", Text = `"Word wrap`", CanCheck = true, IsChecked = true },`n        new() { ItemType = ContextualMenuItemType.Divider },`n        new() { Text = `"Share`", SubMenuItems = new() { new() { Key = `"email`", Text = `"Email`" } } },`n        new() { Key = `"help`", Text = `"Help`", Href = `"/help`" }`n    };`n`n    void Chosen(ContextualMenuItem item) { }`n}" }
        '*.CheckboxGroup.CheckboxGroup*' { $minimal='<CheckboxGroup T="string" ItemsSource="@options" @bind-SelectedItems="selected" />'; $advanced='<CheckboxGroup T="string" Label="Features" ItemsSource="@options" @bind-SelectedItems="selected" GroupDirection="GroupDirection.Horizontal" WrapItems="true" UseToggleSwitches="true" />' }
        '*.CheckBox.CheckBox' { $minimal='<CheckBox Label="Remember me" @bind-IsChecked="remember" />'; $advanced='<CheckBox Label="Enable feature" BoxSide="BoxSide.End" @bind-IsChecked="enabled" OnChanged="Changed" />' }
        '*.Chip.Chip' { $minimal='<Chip Text="Blazor" ChipType="ChipType.Input" />'; $advanced='<Chip Text="Production" ChipType="ChipType.Filter" OnEdit="EditChip" OnRemove="RemoveChip" />' }
        '*.Chip.ChipSet*' { $minimal='<ChipSet TItem="string" ItemsSource="@tags" ChipType="ChipType.Input" CreateNewItem="@(text => text)" />'; $advanced='<ChipSet TItem="string" Label="Tags" @bind-ItemsSource="tags" ChipType="ChipType.Filter" SelectionType="SelectionType.Multi" SelectedItems="@selectedTags" CreateNewItem="@(text => text)" Watermark="Add tag" />' }
        '*.ChoiceGroup.Choice`1' { $minimal='<ChoiceGroup T="string" @bind-SelectedItem="choice"><Choice T="string" Value="A">Option A</Choice></ChoiceGroup>'; $advanced='<ChoiceGroup T="string" Label="Mode" @bind-SelectedItem="choice" GroupDirection="GroupDirection.Horizontal"><Choice T="string" Value="A">Automatic</Choice><Choice T="string" Value="M">Manual</Choice></ChoiceGroup>' }
        '*.ChoiceGroup.ChoiceGroup*' { $minimal='<ChoiceGroup T="string" @bind-SelectedItem="choice"><Choice T="string" Value="A">Option A</Choice></ChoiceGroup>'; $advanced='<ChoiceGroup T="string" Label="Mode" @bind-SelectedItem="choice" SelectionChanged="ModeChanged" Disabled="@locked"><Choice T="string" Value="A">Automatic</Choice><Choice T="string" Value="M">Manual</Choice></ChoiceGroup>' }
        '*.DropDown.BlankDropDown' { $minimal='<BlankDropDown @bind-IsOpen="open"><DisplayInfo>Choose</DisplayInfo><Content><p>Custom content</p></Content></BlankDropDown>'; $advanced='<BlankDropDown Label="Actions" Width="320px" ItemsPanelHeight="240" @bind-IsOpen="open" OnOpen="Opened" OnClose="Closed"><DisplayInfo>@summary</DisplayInfo><Content>@menu</Content></BlankDropDown>' }
        '*.DropDown.DropDown*' { $minimal='<DropDown TItem="string" Label="Color" ItemsSource="@colors" @bind-SelectedItem="color" />'; $advanced="<DropDown TItem=`"string`" Label=`"Tags`" ItemsSource=`"@tags`" IsMultiSelect=`"true`" @bind-SelectedItems=`"selectedTags`" ItemTemplate=`"@RenderTag`" Width=`"420px`" />`n`n<DropDown TItem=`"Person`" IsEditable=`"true`" IsMultiSelect=`"true`" Label=`"Invite`" PlaceHolder=`"Search people`"`n          ItemsProvider=`"SearchPeopleAsync`" ItemText=`"p => p.Name`" @bind-SelectedItems=`"invited`">`n    <ItemTemplate><Persona FirstName=`"@context.First`" LastName=`"@context.Last`" Title=`"@context.Role`" Size=`"32`" /></ItemTemplate>`n    <SelectedItemTemplate>@context.First</SelectedItemTemplate>`n</DropDown>" }
        '*.DatePicker.Calendar' { $minimal='<Calendar @bind-SelectedDate="date" />'; $advanced='<Calendar @bind-SelectedDate="date" @bind-DisplayDate="month" @bind-DisplayMode="mode" DisplayDateStart="DateTime.Today" DisplayDateEnd="DateTime.Today.AddMonths(3)" BlackoutDates="booked" FirstDayOfWeek="DayOfWeek.Monday" OnDateActivated="Chosen" />' }
        '*.DatePicker.DatePicker' { $minimal='<DatePicker Label="Start date" @bind-SelectedDate="startDate" />'; $advanced="<EditForm Model=`"@model`">`n    <DataAnnotationsValidator />`n    <DatePicker Label=`"Delivery date`"`n                SelectedDateFormat=`"DatePickerFormat.Short`"`n                DisplayDateStart=`"DateTime.Today`"`n                BlackoutDates=`"holidays`"`n                Culture=`"culture`"`n                DateValidationError=`"ShowDateError`"`n                @bind-SelectedDate=`"model.DeliveryDate`" />`n    <ValidationMessage For=`"@(() => model.DeliveryDate)`" />`n</EditForm>" }
        '*.Dialog.Dialog' { $minimal="<Dialog @bind-IsOpen=`"open`" Title=`"Discard draft?`" SubText=`"Your changes will be lost.`">`n    <Footer>`n        <SubmitButton Text=`"Discard`" IsPrimary=`"true`" OnClick=`"Discard`" />`n        <SubmitButton Text=`"Cancel`" OnClick=`"() => open = false`" />`n    </Footer>`n</Dialog>"; $advanced="<Dialog @bind-IsOpen=`"open`"`n        Title=`"Rename file`"`n        SubText=`"Choose a new name.`"`n        IsBlocking=`"true`"`n        ShowCloseButton=`"true`"`n        MaxWidth=`"480px`"`n        OnDismiss=`"Cancelled`">`n    <ChildContent>`n        <TextField Label=`"Name`" @bind-Value=`"name`" />`n    </ChildContent>`n    <Footer>`n        <SubmitButton Text=`"Rename`" IsPrimary=`"true`" OnClick=`"Rename`" />`n    </Footer>`n</Dialog>" }
        '*.Dialog.DialogHost' { $minimal="@* MainLayout.razor, after builder.Services.AddScoped<IDialogService, DialogService>(); *@`n<DialogHost />"; $advanced="@inject IDialogService DialogService`n`n<SubmitButton Text=`"Delete`" OnClick=`"DeleteAsync`" />`n`n@code {`n    async Task DeleteAsync()`n    {`n        bool confirmed = await DialogService.ShowAsync(new DialogOptions`n        {`n            Title = `"Delete item?`",`n            Message = `"This cannot be undone.`",`n            ConfirmText = `"Delete`",`n            CancelText = `"Keep`",`n            FocusCancel = true`n        });`n    }`n}" }
        '*.Badge.Badge' { $minimal="<Badge Text=`"New`" />"; $advanced="<Badge Text=`"Starred`" Icon=`"IconTypes.FavoriteStarFill`" Appearance=`"BadgeAppearance.Tint`" Color=`"BadgeColor.Warning`" Size=`"BadgeSize.Large`" Shape=`"BadgeShape.Rounded`" />`n<Badge Size=`"BadgeSize.ExtraSmall`" Color=`"BadgeColor.Danger`" AriaLabel=`"Needs attention`" />" }
        '*.Badge.CounterBadge' { $minimal="<CounterBadge Count=`"@unread`" />"; $advanced="<CounterBadge Count=`"@unread`" OverflowCount=`"99`" Color=`"BadgeColor.Danger`" Size=`"BadgeSize.Small`" AriaLabel=`"@(`$`"{unread} unread messages`")`" />`n<CounterBadge Count=`"@alerts`" IsDot=`"true`" AriaLabel=`"New alerts`" />" }
        '*.Badge.PresenceBadge' { $minimal="<PresenceBadge Status=`"PresenceStatus.Available`" />"; $advanced="<PresenceBadge Status=`"PresenceStatus.Busy`" IsOutOfOffice=`"true`" Size=`"BadgeSize.Large`" AriaLabel=`"Busy until 3 PM, out of office`" />" }
        '*.Card.Card' { $minimal="<Card>`n    <Header>Quarterly report</Header>`n    <ChildContent>Revenue grew 12% over the last quarter.</ChildContent>`n</Card>"; $advanced="<Card Width=`"320px`" Appearance=`"CardAppearance.Outline`" Orientation=`"GroupDirection.Horizontal`" IsSelectable=`"true`" @bind-IsSelected=`"chosen`" AriaLabel=`"Premium plan`">`n    <Image><img src=`"images/premium.png`" alt=`"`" /></Image>`n    <Header>Premium</Header>`n    <ChildContent>Unlimited projects and priority support.</ChildContent>`n    <Footer><DefaultButton Text=`"Details`" OnClick=`"ShowDetails`" /></Footer>`n</Card>" }
        '*.Divider.Divider' { $minimal="<Divider />"; $advanced="<Divider ContentAlignment=`"HorizontalAlignment.Left`" Appearance=`"DividerAppearance.Brand`" Inset=`"true`">Billing</Divider>`n<Divider Orientation=`"GroupDirection.Vertical`" />" }
        '*.Skeleton.Skeleton' { $minimal="<Skeleton Shape=`"SkeletonShape.Text`" Lines=`"3`" />"; $advanced="<Skeleton IsLoading=`"@loading`" Animation=`"SkeletonAnimation.Pulse`" LoadingLabel=`"Loading profile`">`n    <Template>`n        <Skeleton Shape=`"SkeletonShape.Circle`" Width=`"48px`" />`n        <Skeleton Shape=`"SkeletonShape.Text`" Lines=`"2`" Width=`"60%`" />`n    </Template>`n    <ChildContent>`n        <Persona FirstName=`"@user.First`" LastName=`"@user.Last`" Title=`"@user.Role`" />`n    </ChildContent>`n</Skeleton>" }
        '*.Popover.Popover' { $minimal="<Popover>`n    <ChildContent><DefaultButton Text=`"Details`" /></ChildContent>`n    <Header>Order 10482</Header>`n    <Body>Shipped on 12 December.</Body>`n</Popover>"; $advanced="<Popover @bind-IsOpen=`"settingsOpen`" Placement=`"TooltipPlacement.Right`" Width=`"280px`" TrapFocus=`"true`" CanLightDismiss=`"false`" OnClose=`"SaveSettings`">`n    <ChildContent><DefaultButton Text=`"Settings`" /></ChildContent>`n    <Header>Notifications</Header>`n    <Body>`n        <Toggle @bind-IsChecked=`"emailOn`" />`n        <DefaultButton Text=`"Done`" IsPrimary=`"true`" OnClick=`"() => settingsOpen = false`" />`n    </Body>`n</Popover>" }
        '*.Accordion.Accordion' { $minimal="<Accordion>`n    <Expander><Header>Shipping</Header><ChildContent><p>Two working days.</p></ChildContent></Expander>`n    <Expander><Header>Returns</Header><ChildContent><p>Within 30 days.</p></ChildContent></Expander>`n</Accordion>"; $advanced="<Accordion @bind-SelectedIndex=`"openSection`" AllowMultipleOpen=`"false`" AllowCollapseAll=`"false`" ClassName=`"faq`">`n    <Expander><Header>Shipping</Header><ChildContent><p>Two working days.</p></ChildContent></Expander>`n    <Expander @bind-IsOpen=`"returnsOpen`"><Header>Returns</Header><ChildContent><p>Within 30 days.</p></ChildContent></Expander>`n</Accordion>" }
        '*.Expander.Expander' { $minimal='<Expander @bind-IsOpen="open"><Header>Details</Header><ChildContent><p>More information</p></ChildContent></Expander>'; $advanced='<Expander ID="advanced" ClassName="settings" @bind-IsOpen="advancedOpen"><Header><strong>Advanced</strong></Header><ChildContent>@advancedSettings</ChildContent></Expander>' }
        '*.FitText.FitText' { $minimal='<FitText Text="Responsive heading" Width="320px" />'; $advanced='<FitText Compressor="1.2" Alignment="Alignment.Center" Width="100%" Height="80px"><strong>Dashboard</strong></FitText>' }
        '*.FloatingActionButton.FloatingActionButton' { $minimal='<FloatingActionButton Icon="IconTypes.Edit" OnClick="Edit" />'; $advanced='<FloatingActionButton ID="create" Icon="IconTypes.Edit" BottomNavigationIsVisible="true" IconCompressor="1.2" OnClickStopPropagation="true" OnClick="Create" />' }
        '*.Forms.TextField' { $minimal='<EditForm Model="@model"><TextField @bind-Value="model.Name" Label="Name" /></EditForm>'; $advanced='<EditForm Model="@model"><TextField ID="phone" @bind-Value="model.Phone" Label="Phone" Type="TextFieldType.tel" Mask="(000) 000-0000" CustomValidation="ValidatePhone" OnBlur="ValidateNow" /></EditForm>' }
        '*.Icon.Icon' { $minimal='<Icon IconType="IconTypes.Settings" />'; $advanced='<Icon ID="status-icon" IconType="IconTypes.CheckMark" ClassName="status" Style="font-size:24px" />' }
        '*.Label.Label' { $minimal='<Label Text="First name" />'; $advanced='<Label ID="account-label" Text="Account" Class="section-label" Disabled="@locked" Hidden="@hideLabel" />' }
        '*.LightDismiss.LightDismiss' { $minimal='<LightDismiss @bind-IsOpen="open" OnClose="Closed" />'; $advanced='<LightDismiss Layer="1000" @bind-IsOpen="overlayOpen" OnClose="CloseOverlay" />' }
        '*.MessageBar.MessageBar' { $minimal='<MessageBar MessageBarType="MessageBarType.Success">Your changes were saved.</MessageBar>'; $advanced="<MessageBar MessageBarType=`"MessageBarType.Error`"`n            IsMultiline=`"false`"`n            Truncated=`"true`"`n            CanDismiss=`"true`"`n            @bind-IsOpen=`"showError`"`n            OnDismiss=`"ErrorDismissed`">`n    <ChildContent>The server could not be reached.</ChildContent>`n    <Actions>`n        <SubmitButton Text=`"Retry`" OnClick=`"RetryAsync`" />`n    </Actions>`n</MessageBar>" }
        '*.Modal.Modal' { $minimal='<Modal @bind-ShowWindow="show"><Header>Confirm</Header><Content><p>Continue?</p></Content></Modal>'; $advanced='<Modal Width="640px" ShowHeader="true" CanLightDismiss="false" @bind-ShowWindow="show" OnClose="Closed"><Header><strong>Edit item</strong></Header><Content>@editor</Content></Modal>' }
        '*.Panel.Panel' { $minimal='<Panel @bind-IsOpen="open" HeaderText="Filters"><p>Filter options</p></Panel>'; $advanced="<Panel @bind-IsOpen=`"open`"`n       HeaderText=`"Edit profile`"`n       PanelSize=`"PanelSize.Custom`"`n       Width=`"480px`"`n       Position=`"PanelPosition.Left`"`n       IsBlocking=`"false`"`n       CanLightDismiss=`"false`"`n       OnDismiss=`"Closed`">`n    <ChildContent>`n        <TextField Label=`"Display name`" @bind-Value=`"name`" />`n    </ChildContent>`n    <Footer>`n        <SubmitButton Text=`"Save`" IsPrimary=`"true`" OnClick=`"Save`" />`n    </Footer>`n</Panel>" }
        '*.ProgressBar.ProgressBar' { $minimal='<ProgressBar Label="Uploading" Value="40" />'; $advanced='<ProgressBar Label="Uploading files" Value="@done" Minimum="0" Maximum="@total" Description="@($"{done} of {total} files")" AriaValueText="@($"{done} of {total} files")" BarHeight="4" />' }
        '*.Persona.Persona' { $minimal='<Persona FirstName="Ada" LastName="Lovelace" Title="Engineer" />'; $advanced='<Persona FirstName="Ada" LastName="Lovelace" Title="Engineer" UserImage="images/ada.jpg" Size="64" BorderRadius="32" Presence="PresenceStatus.Busy" IsOutOfOffice="true" />' }
        '*.SearchBox.SearchBox' { $minimal='<SearchBox @bind-Value="query" OnSearch="SearchAsync" />'; $advanced='<SearchBox @bind-Value="filter" PlaceHolder="Filter people" SearchDelay="300" OnSearch="ApplyFilter" OnClear="ResetFilter" Underlined="true" Width="320px" AriaLabel="Filter people" />' }
        '*.SpinButton.SpinButton' { $minimal='<SpinButton Label="Quantity" Type="SpinButtonType.Whole" @bind-WholeValue="quantity" />'; $advanced='<SpinButton Label="Opacity" Type="SpinButtonType.Decimal" MinValue="0" MaxValue="1" IncrementAmount="0.05" RoundingPlaces="2" Suffix="%" @bind-DecimalValue="opacity" />' }
        '*.Spinner.TinySpinner' { $minimal='<TinySpinner IsLoading="true" Size="SpinnerSize.xSmall" />'; $advanced='<TinySpinner ID="save-progress" IsLoading="@saving" Size="SpinnerSize.Small" ClassName="inline-progress" />' }
        '*.Spinner.Spinner' { $minimal='<Spinner IsLoading="true" Label="Loading" />'; $advanced='<Spinner @bind-IsLoading="loading" Label="Loading data" Position="SpinnerLabelPosition.Bottom" Size="SpinnerSize.Large" ClassName="page-spinner" />' }
        '*.Tabs.Tab' { $minimal='<Tabs><Tab Header="General"><p>General settings</p></Tab></Tabs>'; $advanced='<Tabs DefaultOpenTab="1"><Tab Header="General" Color="var(--palette-ThemePrimary)"><p>General</p></Tab><Tab Header="Security" Color="var(--palette-RedDark)"><p>Security</p></Tab></Tabs>' }
        '*.Tabs.Tabs' { $minimal='<Tabs><Tab Header="One"><p>First page</p></Tab><Tab Header="Two"><p>Second page</p></Tab></Tabs>'; $advanced='<Tabs Width="100%" Height="420px" DefaultOpenTab="1" TabContentCanScroll="true"><Tab Header="Summary">@summary</Tab><Tab Header="Details">@details</Tab></Tabs>' }
        '*.TextField.TextField' { $minimal='<TextField Label="Name" @bind-Value="name" />'; $advanced='<TextField ID="email" Label="Email" Type="TextFieldType.email" PlaceHolder="name@example.com" CharacterLimit="120" Width="100%" @bind-Value="email" OnBlur="ValidateEmail" />' }
        '*.TextField.ValidationInput' { $minimal='<EditForm Model="@model"><ValidationInput @bind-Value="model.Name" /></EditForm>'; $advanced='<EditForm Model="@model"><DataAnnotationsValidator /><ValidationInput DisplayName="Name" class="form-control" @bind-Value="model.Name" /><ValidationMessage For="@(() => model.Name)" /></EditForm>' }
        '*.DataGrid.DataGrid?1' { $minimal="<DataGrid TItem=`"Employee`" ItemsSource=`"employees`">`n    <DataGridTextColumn TItem=`"Employee`" TValue=`"string`" Binding=`"e => e.Name`" />`n    <DataGridTextColumn TItem=`"Employee`" TValue=`"decimal`" Binding=`"e => e.Salary`" StringFormat=`"C0`" />`n</DataGrid>"; $advanced="<DataGrid TItem=`"Employee`" ItemsSource=`"employees`" ItemKey=`"e => e.Id`" PagingSource=`"paging`"`n          SelectionMode=`"DataGridSelectionMode.Extended`" @bind-SelectedItems=`"selected`"`n          CanUserResizeColumns=`"true`" CanUserReorderColumns=`"true`" FrozenColumnCount=`"1`"`n          IsHeaderSticky=`"true`" Style=`"height: 420px;`" AriaLabel=`"Employees`">`n    <ChildContent>`n        <DataGridSelectColumn TItem=`"Employee`" />`n        <DataGridTextColumn TItem=`"Employee`" TValue=`"string`" Binding=`"e => e.Name`" SortDirection=`"ListSortDirection.Ascending`" />`n        <DataGridTemplateColumn TItem=`"Employee`" Header=`"Team`" SortMemberPath=`"Team`">`n            <CellTemplate><span class=`"badge`">@context.Team</span></CellTemplate>`n        </DataGridTemplateColumn>`n        <DataGridCheckBoxColumn TItem=`"Employee`" Binding=`"e => e.IsRemote`" />`n    </ChildContent>`n    <RowDetailsTemplate>@context.Notes</RowDetailsTemplate>`n</DataGrid>`n<DataPager Source=`"paging`" PageSizeOptions=`"pageSizes`" />`n`n@code {`n    PaginationState paging = new() { PageSize = 25 };`n    IEnumerable<Employee> selected = Enumerable.Empty<Employee>();`n    int[] pageSizes = { 10, 25, 50 };`n}" }
        '*.DataGrid.DataGridTextColumn*' { $minimal="<DataGrid TItem=`"Employee`" ItemsSource=`"employees`">`n    <DataGridTextColumn TItem=`"Employee`" TValue=`"string`" Binding=`"e => e.Name`" />`n</DataGrid>"; $advanced="<DataGridTextColumn TItem=`"Employee`" TValue=`"decimal`" Binding=`"e => e.Salary`" Header=`"Salary`"`n                    StringFormat=`"C0`" Width=`"120`" HorizontalContentAlignment=`"HorizontalAlignment.Right`"`n                    SortDirection=`"ListSortDirection.Descending`" ShowCellToolTip=`"true`" />" }
        '*.DataGrid.DataGridTemplateColumn*' { $minimal="<DataGridTemplateColumn TItem=`"Employee`" Header=`"Actions`">`n    <CellTemplate><button @onclick=`"() => Edit(context)`">Edit</button></CellTemplate>`n</DataGridTemplateColumn>"; $advanced="<DataGridTemplateColumn TItem=`"Employee`" Header=`"Team`" SortBy=`"byTeam`" CellText=`"e => e.Team`" Width=`"2*`">`n    <CellTemplate><span class=`"badge`">@context.Team</span></CellTemplate>`n</DataGridTemplateColumn>`n`n@code {`n    DataGridSort<Employee> byTeam = DataGridSort<Employee>.ByAscending(e => e.Team).ThenAscending(e => e.Name);`n}" }
        '*.DataGrid.DataGridCheckBoxColumn*' { $minimal='<DataGridCheckBoxColumn TItem="Employee" Binding="e => e.IsRemote" />'; $advanced='<DataGridCheckBoxColumn TItem="Employee" Binding="e => e.IsRemote" Header="Remote" Width="90" CanUserSort="false" />' }
        '*.DataGrid.DataGridSelectColumn*' { $minimal="<DataGrid TItem=`"Employee`" ItemsSource=`"employees`" SelectionMode=`"DataGridSelectionMode.Extended`" @bind-SelectedItems=`"selected`">`n    <DataGridSelectColumn TItem=`"Employee`" />`n    <DataGridTextColumn TItem=`"Employee`" TValue=`"string`" Binding=`"e => e.Name`" />`n</DataGrid>"; $advanced='<DataGridSelectColumn TItem="Employee" Header="Select" Width="56px" />' }
        '*.DataPager.DataPager' { $minimal='<DataPager Source="paging" />'; $advanced="<DataPager Source=`"paging`" DisplayMode=`"PagerDisplayMode.FirstLastPreviousNextNumeric`" NumericButtonCount=`"7`"`n           AutoEllipsis=`"true`" PageSizeOptions=`"pageSizes`" PageIndexChanged=`"OnPageChanged`">`n    <SummaryTemplate>@context.ItemCount rows</SummaryTemplate>`n</DataPager>" }
        '*.Theme.Theme' { $minimal='<Theme>@Body</Theme>'; $advanced="@inject IThemeProvider ThemeProvider`n`n<Theme>@Body</Theme>`n`n@code {`n    void UseDark() => ThemeProvider.ChangeTheme(ThemeProvider.CreateTheme(new DarkThemePalette()));`n}" }
        '*.Toggle.Toggle' { $minimal='<Toggle Label="Notifications" @bind-IsChecked="notifications" />'; $advanced='<Toggle Label="Dark mode" LabelIsInline="true" @bind-IsChecked="darkMode" />' }
        '*.Toast.ToastHost' { $minimal="@* MainLayout.razor, after builder.Services.AddScoped<IToastService, ToastService>(); *@`n<ToastHost />"; $advanced="<ToastHost Position=`"ToastPosition.BottomRight`"`n           Timeout=`"8`"`n           MaxToastCount=`"3`"`n           ShowProgressBar=`"true`"`n           PauseProgressOnHover=`"true`"`n           ExtendedTimeout=`"2`"`n           RemoveToastsOnNavigation=`"true`"`n           ErrorClass=`"my-error-toast`" />`n`n@inject IToastService ToastService`n`n@code {`n    void Saved() => ToastService.ShowSuccess(`"Saved.`");`n`n    void Failed() => ToastService.ShowError(`"Upload failed.`", settings =>`n    {`n        settings.Title = `"Error`";`n        settings.DisableTimeout = true;`n        settings.Position = ToastPosition.TopCenter;`n    });`n}" }
        '*.Tooltip.Tooltip' { $minimal='<Tooltip Content="Save your changes"><SubmitButton Text="Save" /></Tooltip>'; $advanced="<Tooltip Placement=`"TooltipPlacement.Bottom`" ShowDelay=`"0`" HideDelay=`"500`" MaxWidth=`"240px`" @bind-IsOpen=`"helpOpen`">`n    <ChildContent>`n        <IconButton Icon=`"IconTypes.Settings`" ID=`"settings-button`" OnClick=`"OpenSettings`" />`n    </ChildContent>`n    <ContentTemplate>`n        <strong>Settings</strong><br />Theme, language, and notifications.`n    </ContentTemplate>`n</Tooltip>" }
        '*.TreeMenu.BranchComponent*' { $minimal='<TreeMenu T="Node" Items="@roots" GetItems="LoadChildren" BranchDisplay="@RenderBranch" />'; $advanced='<TreeMenu T="Node" Items="@roots" GetItems="LoadChildren" @bind-SelectedItem="selected" BranchDisplay="@RenderBranch" />' }
        '*.TreeMenu.TreeMenu*' { $minimal='<TreeMenu T="Node" Items="@roots" GetItems="LoadChildren" BranchDisplay="@RenderBranch" />'; $advanced='<TreeMenu T="Node" Items="@roots" GetItems="LoadChildren" @bind-SelectedItem="selected" BranchDisplay="@RenderBranch" />' }
        '*.Layout.Stack' { $minimal="<Stack>`n    <TextField Label=`"First name`" />`n    <TextField Label=`"Last name`" />`n</Stack>"; $advanced="<Stack Orientation=`"GroupDirection.Horizontal`" Spacing=`"12px`" HorizontalAlignment=`"HorizontalAlignment.Right`" VerticalAlignment=`"VerticalAlignment.Center`" Wrap=`"true`" Width=`"100%`">`n    <DefaultButton Text=`"Cancel`" />`n    <DefaultButton Text=`"Save`" IsPrimary=`"true`" />`n</Stack>" }
        '*.Layout.Spacer' { $minimal="<Stack Orientation=`"GroupDirection.Horizontal`">`n    <strong>Orders</strong>`n    <Spacer />`n    <DefaultButton Text=`"New`" />`n</Stack>"; $advanced="<Stack Orientation=`"GroupDirection.Horizontal`">`n    <DefaultButton Text=`"Back`" />`n    <Spacer Size=`"24px`" />`n    <DefaultButton Text=`"Next`" IsPrimary=`"true`" />`n</Stack>" }
        '*.Layout.Grid' { $minimal="<Grid>`n    <GridItem Sm=`"6`">Left</GridItem>`n    <GridItem Sm=`"6`">Right</GridItem>`n</Grid>"; $advanced="<Grid Spacing=`"24px`">`n    <GridItem Xs=`"12`" Md=`"8`">Main content</GridItem>`n    <GridItem Xs=`"0`" Md=`"4`">Side panel, hidden on phones</GridItem>`n</Grid>" }
        '*.Layout.GridItem' { $minimal="<Grid>`n    <GridItem Md=`"4`">One third from 960px</GridItem>`n</Grid>"; $advanced="<Grid>`n    <GridItem Xs=`"12`" Sm=`"6`" Lg=`"3`" Xxl=`"2`" ClassName=`"card`">Card</GridItem>`n</Grid>" }
        '*.Slider.Slider' { $minimal="<Slider Label=`"Volume`" @bind-WholeValue=`"volume`" />"; $advanced="<Slider Label=`"Price`"`n        IsSelectionRangeEnabled=`"true`"`n        MinValue=`"0`" MaxValue=`"500`" IncrementAmount=`"10`"`n        TickFrequency=`"50`" TickPlacement=`"TickPlacement.BottomRight`"`n        ShowValue=`"true`" Width=`"100%`"`n        @bind-WholeSelectionStart=`"priceFrom`"`n        @bind-WholeSelectionEnd=`"priceTo`" />" }
        '*.Nav.Nav' { $minimal="<Nav>`n    <NavItem Text=`"Home`" Href=`"`" Match=`"NavLinkMatch.All`" />`n    <NavItem Text=`"Orders`" Href=`"orders`" />`n</Nav>"; $advanced="<Nav @bind-IsCollapsed=`"railOnly`" ShowCollapseButton=`"true`" Width=`"260px`" CollapsedWidth=`"48px`" AriaLabel=`"Main`">`n    <NavItem Text=`"Dashboard`" Href=`"`" Match=`"NavLinkMatch.All`" Icon=`"IconTypes.BulletedListText`" />`n    <NavGroup Text=`"Settings`" Icon=`"IconTypes.Settings`" @bind-IsExpanded=`"settingsOpen`">`n        <NavItem Text=`"Profile`" Href=`"settings/profile`" />`n        <NavItem Text=`"Billing`" Href=`"settings/billing`" Disabled=`"@(!isOwner)`" />`n    </NavGroup>`n</Nav>" }
        '*.Nav.NavGroup' { $minimal="<Nav>`n    <NavGroup Text=`"Reports`">`n        <NavItem Text=`"Sales`" Href=`"reports/sales`" />`n    </NavGroup>`n</Nav>"; $advanced="<Nav>`n    <NavGroup Text=`"Settings`" Icon=`"IconTypes.Settings`" @bind-IsExpanded=`"settingsOpen`">`n        <NavGroup Text=`"Notifications`">`n            <NavItem Text=`"Email`" Href=`"settings/email`" />`n        </NavGroup>`n    </NavGroup>`n</Nav>" }
        '*.Nav.NavItem' { $minimal="<Nav>`n    <NavItem Text=`"Orders`" Href=`"orders`" />`n</Nav>"; $advanced="<Nav>`n    <NavItem Text=`"Inbox`" Href=`"mail/inbox`" Icon=`"IconTypes.Mail`" Match=`"NavLinkMatch.All`" ClassName=`"inbox-link`" />`n    <NavItem Text=`"Sign out`" Icon=`"IconTypes.PowerButton`" OnClick=`"SignOutAsync`" />`n</Nav>" }
        '*.DatePicker.TimePicker' { $minimal="<TimePicker Label=`"Start time`" @bind-SelectedTime=`"startTime`" />"; $advanced="<EditForm Model=`"@model`">`n    <DataAnnotationsValidator />`n    <TimePicker Label=`"Meeting`"`n                MinTime=`"new TimeSpan(9, 0, 0)`"`n                MaxTime=`"new TimeSpan(17, 0, 0)`"`n                MinuteIncrement=`"30`"`n                SelectedTimeFormat=`"TimePickerFormat.Long`"`n                Culture=`"culture`"`n                TimeValidationError=`"ShowTimeError`"`n                @bind-SelectedTime=`"model.MeetingTime`" />`n    <ValidationMessage For=`"@(() => model.MeetingTime)`" />`n</EditForm>" }
        '*.DatePicker.DateTimePicker' { $minimal="<DateTimePicker Label=`"Appointment`" @bind-SelectedDateTime=`"appointment`" />"; $advanced="<DateTimePicker Label=`"Delivery window`"`n                DefaultTime=`"new TimeSpan(9, 0, 0)`"`n                DisplayDateStart=`"DateTime.Today`"`n                BlackoutDates=`"holidays`"`n                MinTime=`"new TimeSpan(8, 0, 0)`"`n                MaxTime=`"new TimeSpan(18, 0, 0)`"`n                MinuteIncrement=`"30`"`n                Width=`"420px`"`n                @bind-SelectedDateTime=`"model.DeliverAt`" />" }
    }
    return @($minimal, $advanced)
}

function Format-ParameterTable($parameters, [string]$Marker) {
    $lines = New-Object Collections.Generic.List[string]
    $lines.Add("<!-- $Marker`:start -->")
    $lines.Add('| Name | Type | Default | Required | Binding | Declared by | Notes |')
    $lines.Add('|---|---|---|---|---|---|---|')
    foreach ($parameter in $parameters) {
        $default = [string]$parameter.default
        $default = $default.Replace('|', '\|')
        $note = (Get-ParameterNote $parameter).Replace('|', '\|')
        $lines.Add("| ``$($parameter.name)`` | ``$($parameter.type)`` | ``$default`` | $($parameter.required) | ``$($parameter.binding)`` | ``$($parameter.declaredBy)`` | $note |")
    }
    $lines.Add("<!-- $Marker`:end -->")
    return $lines -join "`n"
}

function Format-List($values, [string]$none='None.') {
    if ($null -eq $values -or $values.Count -eq 0) { return $none }
    return ($values | ForEach-Object { "- ``$_``" }) -join "`n"
}

function Get-ComponentSourceText($component) {
    $builder = New-Object Text.StringBuilder
    foreach ($source in $component.sourceFiles) {
        $path = Join-Path $RepositoryRoot $source
        if (Test-Path $path) { [void]$builder.AppendLine([IO.File]::ReadAllText($path)) }
    }
    return $builder.ToString()
}

function Get-RenderedStructure($component) {
    $razorPath = Join-Path $RepositoryRoot $component.source
    $razor = [IO.File]::ReadAllText($razorPath)
    $tags = [regex]::Matches($razor, '<(?<tag>[A-Za-z][A-Za-z0-9]*)\b') | ForEach-Object { $_.Groups['tag'].Value } | Where-Object { $_.Length -gt 1 } | Sort-Object -Unique
    $html = @($tags | Where-Object { [char]::IsLower($_[0]) })
    $components = @($tags | Where-Object { [char]::IsUpper($_[0]) })
    $lines = New-Object Collections.Generic.List[string]
    if ($html.Count -gt 0) { $lines.Add('- HTML elements observed in the Razor source: ' + (($html | ForEach-Object { "``$_``" }) -join ', ') + '.') }
    if ($components.Count -gt 0) { $lines.Add('- Composed component elements observed in the Razor source: ' + (($components | ForEach-Object { "``$_``" }) -join ', ') + '.') }
    if ($lines.Count -eq 0) { $lines.Add('- The component emits its content through C# render logic or fragments; inspect the linked source for conditional branches.') }
    $lines.Add('- Elements may be conditional on parameters and internal state. Attribute forwarding is limited to the parameters shown in the contract table; do not assume arbitrary attributes reach the root.')
    return $lines -join "`n"
}

function Get-LifecycleSummary($sourceText) {
    $pattern = '(?m)\b(?:Task|ValueTask|void|bool)\s+(?<name>OnInitializedAsync|OnInitialized|OnParametersSetAsync|OnParametersSet|OnAfterRenderAsync|OnAfterRender|DisposeAsync|Dispose|ShouldRender)\s*\('
    $methods = @([regex]::Matches($sourceText, $pattern) | ForEach-Object { $_.Groups['name'].Value } | Sort-Object -Unique)
    if ($methods.Count -eq 0) { return "No lifecycle method is overridden in this component's Razor/code-behind files; normal ComponentBase parameter assignment and rendering apply." }
    $lines = New-Object Collections.Generic.List[string]
    $lines.Add('Lifecycle methods implemented by this component: ' + (($methods | ForEach-Object { "``$_``" }) -join ', ') + '.')
    if ($methods -contains 'OnAfterRender' -or $methods -contains 'OnAfterRenderAsync') { $lines.Add('After-render work requires an interactive renderer; server prerendering alone cannot complete DOM or JavaScript work.') }
    if ($sourceText.Contains('firstRender')) { $lines.Add('The implementation contains a ``firstRender`` branch; initialization performed there is not repeated on ordinary re-renders.') }
    if ($methods -contains 'Dispose' -or $methods -contains 'DisposeAsync') { $lines.Add('The component owns disposable state; allow the renderer to dispose it instead of retaining detached instances.') }
    return ($lines | ForEach-Object { '- ' + $_ }) -join "`n"
}

function Get-CallbackSemantics($component, $sourceText) {
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.Button.SubmitButton') {
        return '- `OnClick` (`EventCallback<MouseEventArgs>`) is invoked with the native click arguments by inherited `OnClickInternal` when `Disabled` is false. `ShowIsBusy` sets internal `IsBusy` around that callback only.'
    }
    $withoutLineComments = [regex]::Replace($sourceText, '(?m)^\s*//.*$', '')
    $callbacks = @($component.parameters | Where-Object { $_.type.StartsWith('EventCallback') })
    if ($callbacks.Count -eq 0) { return 'No EventCallback parameters are exposed.' }
    $lines = New-Object Collections.Generic.List[string]
    foreach ($callback in $callbacks) {
        $matches = @([regex]::Matches($withoutLineComments, ('\b' + [regex]::Escape($callback.name) + '\.InvokeAsync\((?<argument>[^)]*)\)')))
        if ($matches.Count -eq 0) {
            $lines.Add("- ``$($callback.name)`` is declared as ``$($callback.type)``; no direct InvokeAsync call is observable in this component's source files. A wrapper/base implementation may invoke it, or the current API may be inert.")
        } else {
            $arguments = @($matches | ForEach-Object { $_.Groups['argument'].Value.Trim() } | ForEach-Object { if ([string]::IsNullOrWhiteSpace($_)) { 'no payload' } else { $_ } } | Sort-Object -Unique)
            $lines.Add("- ``$($callback.name)`` (``$($callback.type)``) is invoked with " + (($arguments | ForEach-Object { "``$_``" }) -join ', ') + '.')
        }
    }
    return $lines -join "`n"
}

function Get-ExceptionSummary($sourceText) {
    $matches = @([regex]::Matches($sourceText, 'throw\s+new\s+(?<type>[A-Za-z_][A-Za-z0-9_]*)(?<arguments>\([^;]*?\))?\s*;'))
    if ($matches.Count -eq 0) { return 'No exception is thrown explicitly in the component source. Consumer callbacks, invalid templates/data, and JavaScript interop can still propagate their own failures.' }
    return ($matches | ForEach-Object {
        $expression = ($_.Groups['type'].Value + $_.Groups['arguments'].Value).Replace("`r", ' ').Replace("`n", ' ').Replace('|', '\|')
        "- Explicit source throw: ``$expression``."
    } | Sort-Object -Unique) -join "`n"
}

function Get-AssociatedTypes($component) {
    $common = @('bool','bool?','int','int?','double','double?','string','object','RenderFragment','EventCallback','EventCallback<MouseEventArgs>')
    $types = @($component.parameters.type + $component.cascadingParameters.type | Where-Object { $_ -and ($_ -notin $common) } | Sort-Object -Unique)
    if ($types.Count -eq 0) { return 'No non-scalar supporting types beyond framework primitives.' }
    return ($types | ForEach-Object { "- ``$_``" }) -join "`n"
}

function Get-StaticAssetSummary($component) {
    $css = @($component.sourceFiles | Where-Object { $_.EndsWith('.razor.css') })
    $lines = New-Object Collections.Generic.List[string]
    if ($css.Count -gt 0) { $lines.Add('- CSS isolation inputs: ' + (($css | ForEach-Object { "``$_``" }) -join ', ') + '. They are bundled by the Razor class library build.') }
    else { $lines.Add('- No component-scoped ``.razor.css`` file is associated with this component.') }
    if ($component.javaScriptModules.Count -gt 0) { $lines.Add('- Runtime JavaScript module imports: ' + (($component.javaScriptModules | ForEach-Object { "``$_``" }) -join ', ') + '.') }
    else { $lines.Add('- No direct JavaScript module import is observable in this component source.') }
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.Icon.Icon') { $lines.Add('- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for glyphs to render.') }
    if ($component.namespace -in @('AppsByTAP.BlazorFluentUI.Components.CommandBar','AppsByTAP.BlazorFluentUI.Components.Breadcrumb')) { $lines.Add('- The shared ``js/Overflow.js`` module is imported through the internal ``OverflowInterop`` helper to measure how many items fit.') }
    if ($component.namespace -in @('AppsByTAP.BlazorFluentUI.Components.Breadcrumb','AppsByTAP.BlazorFluentUI.Components.CommandBar','AppsByTAP.BlazorFluentUI.Components.ContextualMenu','AppsByTAP.BlazorFluentUI.Components.Dialog','AppsByTAP.BlazorFluentUI.Components.MessageBar','AppsByTAP.BlazorFluentUI.Components.Panel','AppsByTAP.BlazorFluentUI.Components.SearchBox','AppsByTAP.BlazorFluentUI.Components.Toast')) { $lines.Add('- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the button glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.') }
    if ($component.fullName -in @('AppsByTAP.BlazorFluentUI.Components.Dialog.Dialog','AppsByTAP.BlazorFluentUI.Components.Panel.Panel')) { $lines.Add('- The shared ``js/Overlay.js`` module is imported through the internal ``OverlayInterop`` helper for focus trapping, focus restoration, and page scroll locking.') }
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.Popover.Popover') { $lines.Add('- ``js/Popover.js`` places the surface with fixed positioning, flips it when there is no room, follows scrolling, sets aria-expanded on the trigger, and reports pointer presses outside for light dismiss. With TrapFocus, the shared ``js/Overlay.js`` module is imported through the internal ``OverlayInterop`` helper.') }
    if ($component.namespace -in @('AppsByTAP.BlazorFluentUI.Components.Badge','AppsByTAP.BlazorFluentUI.Components.Card')) { $lines.Add('- Icons use the Fabric icon font: the host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for them to render.') }
    if ($component.namespace -in @('AppsByTAP.BlazorFluentUI.Components.DataGrid','AppsByTAP.BlazorFluentUI.Components.DataPager')) { $lines.Add('- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.') }
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.DataGrid.DataGrid`1') { $lines.Add('- ``js/DataGrid.js`` is imported through the internal ``DataGridInterop`` helper for keyboard navigation, column resizing and reordering, frozen-column offsets, auto-fit, auto page size, the column options popup, and scrolling to a row.') }
    if ($component.namespace -eq 'AppsByTAP.BlazorFluentUI.Components.DatePicker') { $lines.Add('- The host must load ``_content/AppsByTAP.BlazorFluentUI.Components/css/fabric-icons-inline.css`` for the glyphs and its own ``{AssemblyName}.styles.css`` bundle for the component styles.') }
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.DatePicker.TimePicker') { $lines.Add('- ``js/TimePicker.js`` keeps the arrow, F4, and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted time into view.') }
    if ($component.fullName -eq 'AppsByTAP.BlazorFluentUI.Components.DropDown.DropDown`1') { $lines.Add('- ``js/DropDown.js`` is imported only when IsEditable is true: it keeps the arrow and Enter keys from moving the caret or submitting a form while the list is open, flips or right-aligns the list, and scrolls the highlighted item into view.') }
    return $lines -join "`n"
}

foreach ($component in $inventory.components) {
    $slug = Get-Slug $component
    $description = Get-Description $component.fullName
    $genericYaml = if ($component.genericParameters.Count -eq 0) { '[]' } else { '[' + (($component.genericParameters | ForEach-Object { '"' + $_ + '"' }) -join ', ') + ']' }
    $sourceLink = '../../../' + $component.source
    $sources = ($component.sourceFiles | ForEach-Object { '- [' + ([IO.Path]::GetFileName($_)) + '](../../../' + $_ + ')' }) -join "`n"
    $parameters = Format-ParameterTable $component.parameters 'parameters'
    $cascading = Format-ParameterTable $component.cascadingParameters 'cascading-parameters'
    $genericDisplay = Format-List $component.genericParameters
    $services = Format-List $component.injectedServices
    $modules = Format-List $component.javaScriptModules
    $tokens = Format-List $component.themeTokens 'No CSS custom properties are referenced directly by this component source.'
    $gotchas = (Get-Gotchas $component.fullName | ForEach-Object { '- ' + $_ }) -join "`n"
    $examples = Get-Examples $component
    $accessibility = Get-Accessibility $component.fullName
    $sourceText = Get-ComponentSourceText $component
    $renderedStructure = Get-RenderedStructure $component
    $lifecycle = Get-LifecycleSummary $sourceText
    $callbacks = Get-CallbackSemantics $component $sourceText
    $exceptions = Get-ExceptionSummary $sourceText
    $associatedTypes = Get-AssociatedTypes $component
    $staticAssets = Get-StaticAssetSummary $component
    $content = @"
---
type: Blazor Component
title: "$($component.displayType)"
description: "$description"
resource: "$sourceLink"
tags: [blazor, fluent-ui, component, api-reference]
status: stable
dotnet_type: "$($component.fullName)"
component_source: "$($component.source)"
generic_parameters: $genericYaml
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: api-contract-links-examples-and-theme-tokens
sources:
  - id: component-source
    resource: "$sourceLink"
    title: "$($component.name) Razor source"
---

# $($component.displayType)

$description

## Contract

- Namespace: ``$($component.namespace)``
- Compiled type: ``$($component.namespace).$($component.displayType)``
- Base type: ``$($component.baseType)``
- Intended level: $(if ($component.name -in @('BaseButton','BlankDropDown','BranchComponent','Choice','Tab','TinySpinner','ValidationInput')) { 'low-level or composition component; use directly only when its contract fits the scenario.' } else { 'consumer-facing component.' })

### Generic type parameters

$genericDisplay

## Parameters

The table lists the effective runtime contract, including inherited library and framework parameters.

$parameters

## Cascading parameters

Cascading values are supplied by an ancestor and must not be invented as normal component attributes.

$cascading

## Examples

Minimal:

``````razor
$($examples[0])
``````

Configured/composed:

``````razor
$($examples[1])
``````

## Rendered structure

$renderedStructure

## Associated types

$associatedTypes

Exact enum members and model properties are listed in the [public supporting types reference](../references/public-types.md).

## Lifecycle and callback behavior

$lifecycle

$callbacks

## Rendering, services, and assets

Injected services:

$services

JavaScript modules:

$modules

Static asset contract:

$staticAssets

Source files:

$sources

## Styling and theme tokens

$tokens

The listed tokens are case-sensitive. Use the [Theme reference](theme.md) for their emitted values and customization rules.

## Accessibility

$accessibility

## Exceptions

$exceptions

## Gotchas and current limitations

$gotchas

## Related knowledge

- [Component index](index.md)
- [Architecture and binding conventions](../architecture-and-binding.md)
- [Public supporting types](../references/public-types.md)
- [Static assets and JavaScript interop](../references/static-assets-and-js.md)
"@
    Write-Utf8 (Join-Path $componentsRoot ($slug + '.md')) $content
}

$componentEntries = $inventory.components | Sort-Object name, fullName | ForEach-Object {
    $slug = Get-Slug $_
    '* [' + $_.displayType + '](' + $slug + '.md) - ' + (Get-Description $_.fullName)
}
Write-Utf8 (Join-Path $componentsRoot 'index.md') ("# Components`n`n" + ($componentEntries -join "`n"))

$publicTypes = New-Object Text.StringBuilder
[void]$publicTypes.AppendLine(@"
---
type: API Reference
title: Public supporting types
description: Every public non-component type exposed by the component assembly, including exact enum members and properties.
tags: [blazor, fluent-ui, api-reference, types]
status: stable
reference_id: public-types
generated: { by: codex/gpt-5, at: 2026-08-14T00:00:00-04:00 }
verified: { by: "process:okf-docs-validator", at: 2026-08-14T00:00:00-04:00 }
verification_scope: public-type-and-enum-surface
sources:
  - id: component-assembly
    resource: "../../../AppsByTAP.BlazorFluentUI.PlayGround/AppsByTAP.BlazorFluentUI.Components"
    title: Component library source
---

# Public supporting types

These types appear in parameters, callbacks, templates, theming, or composition APIs. Names and enum casing are exact.
"@)
foreach ($type in $inventory.supportingTypes) {
    [void]$publicTypes.AppendLine("`n## ``$($type.fullName)```n")
    [void]$publicTypes.AppendLine("Kind: **$($type.kind)**.`n")
    if ($type.members.Count -eq 0) { [void]$publicTypes.AppendLine('No declared public properties, events, or enum members.') }
    else { foreach ($member in $type.members) { [void]$publicTypes.AppendLine("- ``$member``") } }
}
Write-Utf8 (Join-Path $referencesRoot 'public-types.md') $publicTypes.ToString()

$themePage = Join-Path $componentsRoot 'theme.md'
$themeText = [IO.File]::ReadAllText($themePage)
$themeGuide = @'

## Provider registration and lifetime

Register `IThemeProvider` before rendering `Theme`. Use a scoped provider in Blazor Server so each circuit/user owns its theme. A singleton shares one mutable theme across every server circuit. In WebAssembly, singleton is appropriate because the application runs in one browser process.

```csharp
// Blazor Server: one theme provider per circuit.
builder.Services.AddScoped<IThemeProvider>(_ =>
    new ThemeProvider(new LightThemePalette()));

// Blazor WebAssembly: one provider for the browser application.
builder.Services.AddSingleton<IThemeProvider>(
    new ThemeProvider(new LightThemePalette()));
```

The parameterless `ThemeProvider()` constructor starts with `DarkThemePalette`. Passing a palette to the constructor makes the initial selection explicit.

## Runtime theme switching

`IThemeProvider.Theme` exposes the current `Models.Theme`. `CreateTheme(IPalette)` derives semantic colors; `ChangeTheme(Models.Theme)` stores it and raises `ThemeChanged`. The `Theme` component listens to that event, re-renders its style block, and every descendant using the variables updates through CSS.

```csharp
@inject IThemeProvider ThemeProvider

void UseLight() => ThemeProvider.ChangeTheme(
    ThemeProvider.CreateTheme(new LightThemePalette()));

void UseDark() => ThemeProvider.ChangeTheme(
    ThemeProvider.CreateTheme(new DarkThemePalette()));
```

`Theme` emits the variables on `:root`, applies body font/background/text rules globally, and wraps `ChildContent` in an extra `div`. It subscribes to `ThemeChanged` during initialization; current source does not implement `IDisposable` or unsubscribe.

## Creating a custom palette

All 50 `IPalette` properties are required. The safest light-theme customization is to derive from `LightThemePalette` and override only the virtual values that change:

```csharp
public sealed class BrandLightPalette : LightThemePalette
{
    public override string ThemePrimary => "#5c2d91";
    public override string ThemeDarkAlt => "#4b2477";
    public override string ThemeDark => "#3b1c5f";
    public override string Accent => ThemePrimary;
}
```

For a dark theme, derive from `DarkThemePalette`:

```csharp
public sealed class BrandDarkPalette : DarkThemePalette
{
    public override string ThemePrimary => "#b4a0ff";
    public override string Accent => ThemePrimary;
}
```

This inheritance choice affects behavior: `ThemeProvider.CreateTheme` tests `palette is DarkThemePalette`. A custom class that merely implements `IPalette` is treated as light even if its colors are dark. Implementing `IPalette` directly is supported, but requires all 50 properties and produces light semantic branching unless the type also derives from `DarkThemePalette`.

## CSS variable naming and derivation

- Palette property `ThemePrimary` becomes `--palette-ThemePrimary`.
- Semantic color property `ButtonBackground` becomes `--semanticColors-ButtonBackground`.
- Semantic text property `ButtonText` becomes `--semanticTextColors-ButtonText`.
- Names and casing are exact; semantic text tokens must not use the `semanticColors` prefix.
- `ScrollbarTrack` and `ScrollbarThumb` are concrete `LightSemanticColors` properties and are emitted at runtime even though the current `ISemanticColors` interface omits them.
- `--label-font-weight` and `--label-padding-bottom` are appended directly by `Theme` rather than coming from a C# theme interface.

Use semantic tokens for contextual states and text, and palette tokens for raw color choices. Component CSS should not invent fallback token names.
'@
$tokenTables = New-Object Text.StringBuilder
[void]$tokenTables.AppendLine("`n## Complete emitted CSS-variable reference`n")
[void]$tokenTables.AppendLine('Theme emits exactly 141 variables: 50 palette colors, 58 semantic colors (including the concrete scrollbar properties), 31 semantic text colors, and two label layout variables. Values below are the runtime results for the built-in palettes.')
foreach ($prefix in @('--palette-', '--semanticColors-', '--semanticTextColors-', '--label-')) {
    $heading = switch ($prefix) { '--palette-' {'Palette variables (50)'} '--semanticColors-' {'Semantic color variables (58)'} '--semanticTextColors-' {'Semantic text variables (31)'} default {'Label variables (2)'} }
    [void]$tokenTables.AppendLine("`n### $heading`n")
    [void]$tokenTables.AppendLine('| CSS variable | Light | Dark |')
    [void]$tokenTables.AppendLine('|---|---|---|')
    foreach ($token in $inventory.themeTokenValues | Where-Object { $_.name.StartsWith($prefix) } | Sort-Object name) {
        [void]$tokenTables.AppendLine("| ``$($token.name)`` | ``$($token.lightValue)`` | ``$($token.darkValue)`` |")
    }
}
$themeText = $themeText.Replace('## Related knowledge', $themeGuide + $tokenTables.ToString() + "`n## Related knowledge")
Write-Utf8 $themePage $themeText
