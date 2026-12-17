# Components

* [Accordion](accordion.md) - A group of Expanders where opening one closes the others, with a bindable SelectedIndex and an option to keep several open.
* [Badge](badge.md) - A small label for a status, category or count, in eight colors, four appearances, six sizes and three shapes.
* [BaseButton](base-button.md) - The shared WPF-style button implementation used by several public button variants.
* [BlankDropDown](blank-drop-down.md) - A low-level dropdown shell with templated display and panel content.
* [BottomNavigationBar](bottom-navigation-bar.md) - A visual container that fixes navigation items into a horizontal bottom bar.
* [BranchComponent<T>](branch-component.md) - The recursive branch renderer used internally by TreeMenu<T>.
* [Breadcrumb](breadcrumb.md) - A path of links to the current page that folds its middle steps into a menu when they do not fit.
* [Calendar](calendar.md) - A WPF-style date grid with month, year, and decade views, date limits, and blackout dates.
* [Callout](callout.md) - A positioned overlay anchored to a target element ID with optional light dismiss.
* [Card](card.md) - A surface grouping an optional image with header, body and footer areas; it can be clickable or selectable.
* [CheckBox](check-box.md) - A WPF-style binary check control with configurable box placement.
* [CheckboxGroup<T>](checkbox-group.md) - A generic data-driven group that renders each item as a CheckBox or Toggle.
* [Chip](chip.md) - A single chip with input, choice, filter, or action presentation.
* [ChipSet<TItem>](chip-set.md) - A generic collection of editable/selectable chips with optional new-item creation.
* [Choice<T>](choice.md) - A BlazorFluentUI component.
* [ChoiceGroup<T>](choice-group.md) - A generic single-selection radio group using cascading coordination with Choice children.
* [CommandBar](command-bar.md) - A toolbar of commands that moves the ones that do not fit into an overflow menu.
* [CompoundButton](compound-button.md) - A button variant with primary text and a secondary descriptive line.
* [ContextualMenu](contextual-menu.md) - A right-click context menu or button drop-down menu, with icons, check items, dividers, headers, links, and submenus.
* [CounterBadge](counter-badge.md) - A Badge that shows a number, such as unread items, capped at OverflowCount (shown as 99+) and hidden at zero unless ShowZero is set.
* [DataGrid<TItem>](data-grid.md) - A read-only data grid with WPF-style properties: sorting, single or extended selection, paging, virtualization, a remote items provider, column resizing, reordering and freezing, row details, and hierarchical rows.
* [DataGridCheckBoxColumn<TItem>](data-grid-check-box-column.md) - A read-only DataGrid column that shows a bound bool as a check box.
* [DataGridSelectColumn<TItem>](data-grid-select-column.md) - A DataGrid column of check boxes that select rows, with select-all in Extended mode.
* [DataGridTemplateColumn<TItem>](data-grid-template-column.md) - A DataGrid column whose cells are any Razor content, as WPF's DataGridTemplateColumn.
* [DataGridTextColumn<TItem, TValue>](data-grid-text-column.md) - A DataGrid column that shows the formatted text of a bound value, as WPF's DataGridTextColumn.
* [DataPager](data-pager.md) - Page navigation and an optional page-size picker for a PaginationState shared with a DataGrid, as Silverlight's DataPager.
* [DatePicker](date-picker.md) - A WPF-style date input: a text box with a drop-down Calendar, bindable SelectedDate, and EditForm validation.
* [DateTimePicker](date-time-picker.md) - A DatePicker and a TimePicker side by side bound to one DateTime? SelectedDateTime, with DefaultTime for a date chosen without a time.
* [DefaultButton](default-button.md) - The standard primary or secondary action button wrapper.
* [Dialog](dialog.md) - A modal window with a title, message, content, and action buttons, with focus trapping and Escape to close.
* [DialogHost](dialog-host.md) - Renders the confirm and alert dialogs requested through IDialogService; place one in the main layout.
* [Divider](divider.md) - A horizontal or vertical line that separates content, with an optional label in the line.
* [DropDown<TItem>](drop-down.md) - A generic single- or multi-select dropdown with optional item templates and grouped DropDownItem data; IsEditable turns it into a type-to-filter combobox, and with IsMultiSelect a tag or people picker.
* [Expander](expander.md) - A collapsible header/body container with bindable open state.
* [FitText](fit-text.md) - A JavaScript-assisted text container that scales content to fit configured bounds.
* [FloatingActionButton](floating-action-button.md) - A floating action surface that can render an image, icon, text content, or a combination.
* [Grid](grid.md) - A responsive 12-column grid; each GridItem sets how many columns it spans at each breakpoint.
* [GridItem](grid-item.md) - One cell of a Grid, spanning 1-12 columns per breakpoint (Xs, Sm, Md, Lg, Xl, Xxl).
* [HyperLinkButton](hyper-link-button.md) - An anchor-based button with target selection and optional busy animation.
* [Icon](icon.md) - A wrapper for the bundled Office Fabric icon font using IconTypes.
* [IconButton](icon-button.md) - A compact icon-only clickable control.
* [Label](label.md) - A styled label element with hidden and disabled states.
* [LightDismiss](light-dismiss.md) - A fixed backdrop layer that closes its owning overlay when clicked.
* [MessageBar](message-bar.md) - A banner for information, success, warning, and error messages, with optional actions and a dismiss button.
* [Modal](modal.md) - A JavaScript-assisted modal with header/content fragments and optional light dismissal.
* [Nav](nav.md) - Side navigation: NavItem links and collapsible NavGroup sections that highlight the current page, with an optional icon-only rail.
* [NavButton](nav-button.md) - A BaseButton wrapped in an anchor when Href is provided.
* [NavGroup](nav-group.md) - A collapsible section of a Nav that opens by itself when it contains the current page; groups can be nested.
* [NavigationItem](navigation-item.md) - A clickable bottom-navigation entry that renders an icon or image and navigates to a URL.
* [NavItem](nav-item.md) - A Nav link highlighted when its Href matches the current page; without Href it is a button that runs OnClick.
* [Panel](panel.md) - A sheet that slides in from the right or left edge of the window, with a header, a scrolling body, and a pinned footer.
* [Persona](persona.md) - A user identity display with initials or image, name, title, and configurable sizing.
* [Popover](popover.md) - A surface with a header and body that opens next to its trigger on click and can hold interactive content.
* [PostButton](post-button.md) - A native form-posting button that submits hidden name/value fields to a URL.
* [PresenceBadge](presence-badge.md) - A small round icon for a persons availability (PresenceStatus); Persona shows one through its Presence parameter.
* [ProgressBar](progress-bar.md) - A WPF-style progress bar with Value, Minimum, and Maximum, or an indeterminate animation.
* [SearchBox](search-box.md) - A search text box with a clear button; Enter searches, Escape clears, and SearchDelay searches as you type.
* [Skeleton](skeleton.md) - Placeholder shapes shown while content loads; wraps the real content and swaps to it when IsLoading is false.
* [Slider](slider.md) - A WPF-style slider for one whole or decimal value, or a start and end with IsSelectionRangeEnabled, with ticks, snapping, and vertical layout.
* [Spacer](spacer.md) - An empty gap: a fixed Size, or all free space when used without one inside a Stack.
* [SpinButton](spin-button.md) - A whole-number or decimal input with buttons and mouse-wheel increment/decrement behavior.
* [Spinner](spinner.md) - A loading indicator with size and label-position options.
* [SplitButton<TItem>](split-button.md) - A generic primary action plus callout menu for choosing an item.
* [Stack](stack.md) - Lays its children out in a row or a column with even spacing and alignment, as WPF's StackPanel.
* [SubmitButton](submit-button.md) - A native HTML submit button for Blazor forms with shared button styling, icon, disabled, click, and busy-state parameters.
* [Tab](tab.md) - A child tab page registered with a parent Tabs component through a cascading parameter.
* [Tabs](tabs.md) - A tab header and content host with an index-based initial selection.
* [TemplateButton](template-button.md) - A button-like container whose visual content is supplied by a RenderFragment.
* [TextField](forms-text-field.md) - An InputBase<string>-derived text field for EditForm validation and optional masking.
* [TextField](text-field.md) - The standalone WPF-style text input with binding, masking, input types, and character limits.
* [Theme](theme.md) - The application theme boundary that emits palette and semantic CSS custom properties.
* [TimePicker](time-picker.md) - A time-of-day input: a text box that reads typed times such as 2pm or 14:30 and a drop-down list of times, with a bindable TimeSpan? SelectedTime and EditForm validation.
* [TinySpinner](tiny-spinner.md) - A compact spinner variant that shares the Spinner parameter contract but omits label markup.
* [ToastHost](toast-host.md) - Shows the toast notifications raised through IToastService, with configurable position, timeouts, progress bar, queueing, and icons.
* [Toggle](toggle.md) - A WPF-style binary toggle switch with bindable IsChecked state.
* [Tooltip](tooltip.md) - A short description shown next to its child content on hover or keyboard focus.
* [TreeMenu<T>](tree-menu.md) - A generic virtualized hierarchical menu with lazy child loading and selection.
* [ValidationInput](validation-input.md) - A minimal InputBase<string> input that participates in EditForm validation.
