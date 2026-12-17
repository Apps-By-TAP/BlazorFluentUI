using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AppsByTAP.BlazorFluentUI.Components.DropDown
{
    // Editable mode (WPF ComboBox.IsEditable): a text box that filters the list, with chips for multi-selection.
    // Nothing here runs unless IsEditable is true, so the original drop-down keeps its behavior.
    public partial class DropDownViewModel<T> : IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        /// <summary>Turns the drop-down into a text box that filters the list as you type, as WPF's ComboBox.IsEditable.</summary>
        [Parameter]
        public bool IsEditable { get; set; }

        /// <summary>The text in the box of an editable DropDown; changes on every keystroke and when an item is chosen.</summary>
        [Parameter]
        public string Text { get; set; }
        [Parameter]
        public EventCallback<string> TextChanged { get; set; }

        [Parameter]
        public string PlaceHolder { get; set; }

        /// <summary>Text shown for and matched against an item; null uses ToString().</summary>
        [Parameter]
        public Func<T, string> ItemText { get; set; }

        [Parameter]
        public DropDownFilterMode FilterMode { get; set; } = DropDownFilterMode.Contains;

        /// <summary>Loads the items for the typed text, for remote or large lists such as people search. Replaces ItemsSource filtering.</summary>
        [Parameter]
        public Func<string, CancellationToken, Task<IEnumerable<T>>> ItemsProvider { get; set; }

        /// <summary>Milliseconds to wait after typing stops before ItemsProvider is called.</summary>
        [Parameter]
        public int SearchDelay { get; set; } = 250;

        /// <summary>Lets typed text that matches no item be kept: as Text, or as a new item when CreateNewItem is set.</summary>
        [Parameter]
        public bool AllowCustomValue { get; set; }

        /// <summary>Turns typed text into a new item when AllowCustomValue is true.</summary>
        [Parameter]
        public Func<string, T> CreateNewItem { get; set; }

        /// <summary>Content of each chip of an editable multi-select DropDown; null shows the item text.</summary>
        [Parameter]
        public RenderFragment<T> SelectedItemTemplate { get; set; }

        /// <summary>Largest height of the list of an editable DropDown, as a CSS length.</summary>
        [Parameter]
        public string MaxDropDownHeight { get; set; } = "250px";

        [Parameter]
        public string EmptyText { get; set; } = "No matches";

        [Parameter]
        public string LoadingText { get; set; } = "Loading…";

        /// <summary>Accessible name of a chip's remove button; {0} is the item text.</summary>
        [Parameter]
        public string RemoveItemAriaLabel { get; set; } = "Remove {0}";

        private const string EditableImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/DropDown.js";
        private Task<IJSObjectReference> _editableModule;
        private Task<IJSObjectReference> EditableModule =>
            _editableModule ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", EditableImportPath).AsTask();

        protected readonly string _editLabelId = $"dropdown-label-{Guid.NewGuid():N}";
        protected readonly string _editListId = $"dropdown-list-{Guid.NewGuid():N}";
        protected ElementReference _editAnchor;
        protected ElementReference _editInput;
        protected ElementReference _editPopup;

        protected string _editText = string.Empty;
        private string _committedText = string.Empty;
        private string _filterText = string.Empty;
        private string _lastText;
        private T _lastSelectedForText;
        private bool _editInitialized;

        protected List<DropDownItem<T>> _entries = new();
        protected int _highlight = -1;
        protected bool _loading;
        private List<T> _remoteItems = new();
        private CancellationTokenSource _searchCts;

        private bool _editWasOpen;
        private bool _editScrollRequested;
        private bool _editPlaceRequested;
        private bool _editAttached;
        protected int _editBackdropLayer;
        protected int _editPopupLayer;

        protected bool IsEditOpen => IsEditable && IsOpen && !Disabled;

        protected IEnumerable<T> SelectedList => SelectedItems ?? Enumerable.Empty<T>();

        protected string TextOf(T item) => item == null ? string.Empty : ItemText?.Invoke(item) ?? item.ToString();

        protected string OptionId(int index) => $"{_editListId}-{index}";

        protected bool IsChosen(T item) => IsMultiSelect
            ? SelectedList.Contains(item, EqualityComparer<T>.Default)
            : SelectedItem != null && EqualityComparer<T>.Default.Equals(SelectedItem, item);

        protected string RemoveLabel(T item) => string.Format(RemoveItemAriaLabel ?? "{0}", TextOf(item));

        private IEnumerable<DropDownItem<T>> Source => ItemsProvider != null
            ? _remoteItems.Select(item => new DropDownItem<T>(item, DropDownItemType.Item))
            : Items ?? Enumerable.Empty<DropDownItem<T>>();

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (!IsEditable)
            {
                return;
            }

            // Take Text, or the chosen item's text, only when the passed value changes, so a re-render keeps what is being typed.
            if (!_editInitialized || Text != _lastText)
            {
                _lastText = Text;

                if (Text != null)
                {
                    _editText = Text;
                    _committedText = Text;
                }
            }

            if (!IsMultiSelect && (!_editInitialized || !EqualityComparer<T>.Default.Equals(SelectedItem, _lastSelectedForText)))
            {
                _lastSelectedForText = SelectedItem;

                if (SelectedItem != null || _editInitialized)
                {
                    _editText = TextOf(SelectedItem);
                    _committedText = _editText;
                }
            }

            _editInitialized = true;
            RefreshEntries();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (!IsEditable)
            {
                return;
            }

            if (!_editAttached)
            {
                _editAttached = true;
                var module = await EditableModule;
                await module.InvokeVoidAsync("attach", _editInput);
            }

            if (IsEditOpen != _editWasOpen)
            {
                _editWasOpen = IsEditOpen;

                if (IsEditOpen)
                {
                    _editPlaceRequested = true;
                }
            }

            // Placed again when remote results change the list's height, so it can flip above the box.
            if (_editPlaceRequested && IsEditOpen)
            {
                _editPlaceRequested = false;
                var module = await EditableModule;
                await module.InvokeVoidAsync("open", _editPopup, _editAnchor);
                _editScrollRequested = true;
            }

            if (_editScrollRequested && IsEditOpen)
            {
                _editScrollRequested = false;
                var module = await EditableModule;
                await module.InvokeVoidAsync("scrollToOption", _editPopup, _highlight >= 0 ? OptionId(_highlight) : null);
            }
        }

        private void RefreshEntries()
        {
            // ItemsProvider results are already the provider's matches, so they are listed as they come.
            _entries = ItemsProvider != null
                ? Source.ToList()
                : DropDownFilterLogic.Filter(Source, TextOf, _filterText, FilterMode);

            if (FilterMode == DropDownFilterMode.None && !string.IsNullOrWhiteSpace(_filterText))
            {
                _highlight = DropDownFilterLogic.FirstStartingWith(_entries, TextOf, _filterText);
            }
            else if (_highlight >= _entries.Count || (_highlight >= 0 && _entries[_highlight].Type != DropDownItemType.Item))
            {
                _highlight = DropDownFilterLogic.MoveHighlight(_entries, -1, 1);
            }
        }

        // Opening from the button or the arrow keys lists everything; opening by typing keeps the typed filter.
        private async Task OpenEditAsync(bool fromTyping = false)
        {
            if (IsEditOpen || Disabled)
            {
                return;
            }

            if (!fromTyping)
            {
                _filterText = IsMultiSelect ? _editText : string.Empty;
            }

            _editBackdropLayer = LayerCounter.GetLayer();
            _editPopupLayer = LayerCounter.GetLayer();
            IsOpen = true;
            RefreshEntries();

            // Start on the chosen item when there is one.
            int chosen = _entries.FindIndex(entry => entry.Type == DropDownItemType.Item && IsChosen(entry.Item));
            _highlight = chosen >= 0 ? chosen : DropDownFilterLogic.MoveHighlight(_entries, -1, 1);

            if (ItemsProvider != null && !fromTyping)
            {
                await SearchAsync(_filterText, immediate: true);
            }
        }

        private void CloseEdit()
        {
            if (IsOpen)
            {
                IsOpen = false;
            }

            _filterText = string.Empty;
            _highlight = -1;
        }

        protected async Task ToggleEditAsync()
        {
            if (IsEditOpen)
            {
                CloseEdit();
            }
            else
            {
                await OpenEditAsync();
            }

            await _editInput.FocusAsync();
        }

        protected Task FocusEditInputAsync() => Disabled ? Task.CompletedTask : _editInput.FocusAsync().AsTask();

        protected async Task OnEditInputAsync(ChangeEventArgs e)
        {
            string text = e.Value?.ToString() ?? string.Empty;

            // In a tag box a comma finishes an entry.
            if (IsMultiSelect && AllowCustomValue && text.Contains(','))
            {
                var (complete, remainder) = DropDownFilterLogic.SplitAtCommas(text);
                text = remainder;

                foreach (string entry in complete)
                {
                    await AddCustomAsync(entry);
                }
            }

            _editText = text;
            _filterText = text;
            await SetTextAsync(text);

            if (!IsEditOpen)
            {
                await OpenEditAsync(fromTyping: true);
            }

            RefreshEntries();
            _highlight = FilterMode == DropDownFilterMode.None
                ? DropDownFilterLogic.FirstStartingWith(_entries, TextOf, text)
                : DropDownFilterLogic.MoveHighlight(_entries, -1, 1);
            _editScrollRequested = true;

            if (ItemsProvider != null)
            {
                await SearchAsync(text, immediate: false);
            }
        }

        protected async Task OnEditKeyDownAsync(KeyboardEventArgs e)
        {
            switch (e.Key)
            {
                case "ArrowDown" when e.AltKey:
                    await OpenEditAsync();
                    break;
                case "ArrowUp" when e.AltKey:
                    CloseEdit();
                    break;
                case "ArrowDown":
                case "ArrowUp":
                    if (!IsEditOpen)
                    {
                        await OpenEditAsync();
                    }
                    else
                    {
                        _highlight = DropDownFilterLogic.MoveHighlight(_entries, _highlight, e.Key == "ArrowDown" ? 1 : -1);
                        _editScrollRequested = true;
                    }
                    break;
                case "Enter":
                    if (IsEditOpen && _highlight >= 0 && _highlight < _entries.Count)
                    {
                        await ChooseAsync(_highlight);
                    }
                    else if (IsMultiSelect)
                    {
                        if (AllowCustomValue && !string.IsNullOrWhiteSpace(_editText))
                        {
                            await AddCustomAsync(_editText);
                            await ClearTypedTextAsync();
                        }
                    }
                    else
                    {
                        await CommitTextAsync(_editText);
                        CloseEdit();
                    }
                    break;
                case "Escape":
                    if (IsEditOpen)
                    {
                        CloseEdit();
                    }

                    if (IsMultiSelect)
                    {
                        await ClearTypedTextAsync();
                    }
                    else if (_editText != _committedText)
                    {
                        _editText = _committedText;
                        await SetTextAsync(_editText);
                    }
                    break;
                case "Tab":
                    if (!IsMultiSelect && IsEditOpen && !AllowCustomValue && _highlight >= 0 && !string.IsNullOrEmpty(_filterText))
                    {
                        await ChooseAsync(_highlight);
                    }
                    else if (IsEditOpen)
                    {
                        if (!IsMultiSelect)
                        {
                            await CommitTextAsync(_editText);
                        }

                        CloseEdit();
                    }
                    break;
                case "Backspace":
                    if (IsMultiSelect && string.IsNullOrEmpty(_editText) && SelectedList.Any())
                    {
                        await RemoveAsync(SelectedList.Last());
                    }
                    break;
            }
        }

        // While the list is open, leaving the box is not the end of the edit: pressing an option blurs the box before the
        // click lands. The list closes from the backdrop, Tab, or Escape, and those paths commit the text.
        protected async Task OnEditBlurAsync(FocusEventArgs e)
        {
            if (IsEditOpen)
            {
                return;
            }

            if (!IsMultiSelect)
            {
                await CommitTextAsync(_editText);
            }

            CloseEdit();
        }

        protected async Task CloseEditFromOutsideAsync()
        {
            if (!IsMultiSelect)
            {
                await CommitTextAsync(_editText);
            }

            CloseEdit();
        }

        protected async Task ChooseAsync(int index)
        {
            if (index < 0 || index >= _entries.Count || _entries[index].Type != DropDownItemType.Item)
            {
                return;
            }

            T item = _entries[index].Item;

            if (IsMultiSelect)
            {
                var list = SelectedList.ToList();

                if (!list.Remove(item))
                {
                    list.Add(item);
                }

                SelectedItems = list;
                await SelectedItemsChanged.InvokeAsync(SelectedItems);
                bool hadText = _editText.Length > 0;
                await ClearTypedTextAsync();

                // The typed text is gone, so a remote list is fetched again for an empty search.
                if (ItemsProvider != null && hadText)
                {
                    await SearchAsync(string.Empty, immediate: true);
                    return;
                }

                RefreshEntries();
                _highlight = Math.Min(index, _entries.Count - 1);
                return;
            }

            await SelectEditableItemAsync(item);
            CloseEdit();
        }

        protected async Task RemoveAsync(T item)
        {
            var list = SelectedList.ToList();

            if (list.Remove(item))
            {
                SelectedItems = list;
                await SelectedItemsChanged.InvokeAsync(SelectedItems);
            }
        }

        private async Task AddCustomAsync(string text)
        {
            text = text?.Trim();

            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            // Typing the name of a listed item picks that item rather than making a copy.
            if (!DropDownFilterLogic.TryFindExact(Source, TextOf, text, out T item))
            {
                if (!AllowCustomValue || CreateNewItem == null)
                {
                    return;
                }

                item = CreateNewItem(text);

                if (item == null)
                {
                    return;
                }
            }

            if (!SelectedList.Contains(item, EqualityComparer<T>.Default))
            {
                SelectedItems = SelectedList.Append(item).ToList();
                await SelectedItemsChanged.InvokeAsync(SelectedItems);
            }
        }

        private async Task ClearTypedTextAsync()
        {
            _filterText = string.Empty;

            if (_editText.Length > 0)
            {
                _editText = string.Empty;
                await SetTextAsync(string.Empty);
            }
        }

        private async Task CommitTextAsync(string text)
        {
            if (text == _committedText)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                await SelectEditableItemAsync(default);
                return;
            }

            if (DropDownFilterLogic.TryFindExact(Source, TextOf, text, out T match))
            {
                await SelectEditableItemAsync(match);
            }
            else if (AllowCustomValue && CreateNewItem != null && CreateNewItem(text.Trim()) is T created && created != null)
            {
                await SelectEditableItemAsync(created);
            }
            else if (AllowCustomValue)
            {
                // Free text with no item behind it, as WPF's ComboBox.Text.
                _committedText = text;
                _lastSelectedForText = default;

                if (SelectedItem != null)
                {
                    SelectedItem = default;
                    await SelectedItemChanged.InvokeAsync(default);
                }
            }
            else
            {
                _editText = _committedText;
                await SetTextAsync(_editText);
            }
        }

        private async Task SelectEditableItemAsync(T item)
        {
            _editText = TextOf(item);
            _committedText = _editText;
            _lastSelectedForText = item;
            await SetTextAsync(_editText);

            if (EqualityComparer<T>.Default.Equals(SelectedItem, item))
            {
                return;
            }

            SelectedItem = item;
            await SelectedItemChanged.InvokeAsync(item);
        }

        private async Task SetTextAsync(string text)
        {
            if (Text == text)
            {
                return;
            }

            Text = text;
            _lastText = text;
            await TextChanged.InvokeAsync(text);
        }

        private async Task SearchAsync(string filter, bool immediate)
        {
            _searchCts?.Cancel();
            var cts = new CancellationTokenSource();
            _searchCts = cts;

            try
            {
                if (!immediate && SearchDelay > 0)
                {
                    await Task.Delay(SearchDelay, cts.Token);
                }

                _loading = true;
                StateHasChanged();

                IEnumerable<T> results = await ItemsProvider(filter ?? string.Empty, cts.Token);
                cts.Token.ThrowIfCancellationRequested();
                _remoteItems = results?.ToList() ?? new List<T>();
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                return;
            }
            finally
            {
                if (ReferenceEquals(_searchCts, cts))
                {
                    _loading = false;
                }
            }

            RefreshEntries();
            _highlight = DropDownFilterLogic.MoveHighlight(_entries, -1, 1);
            _editPlaceRequested = true;
            StateHasChanged();
        }

        public async ValueTask DisposeAsync()
        {
            _searchCts?.Cancel();
            _searchCts?.Dispose();

            if (_editableModule == null)
            {
                return;
            }

            try
            {
                var module = await _editableModule;
                await module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
            {
            }
        }
    }
}
