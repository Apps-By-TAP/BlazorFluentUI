using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.ContextualMenu
{
    /// <summary>
    /// A pop-up list of commands, with icons, check items, dividers, headers, links and submenus. Wrap content in it
    /// to open the menu at the pointer on right-click, or point TargetID at a button to use it as a drop-down menu.
    /// </summary>
    public partial class ContextualMenu : BaseComponentViewModel, IAsyncDisposable
    {
        private const int ReservedLayers = 8;
        private const int HoverDelay = 250;
        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/ContextualMenu.js";

        [Inject] IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public List<ContextualMenuItem> Items { get; set; }

        /// <summary>Content whose right-click (or Shift+F10 / Menu key) opens the menu at the pointer.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>DOM id of the element the menu opens next to, usually the button that opens it.</summary>
        [Parameter]
        public string TargetID { get; set; }

        [Parameter]
        public ContextualMenuPlacement Placement { get; set; } = ContextualMenuPlacement.BottomStart;

        /// <summary>Invoked after the user chooses an item that is not a submenu. The menu is already closed.</summary>
        [Parameter]
        public EventCallback<ContextualMenuItem> OnItemClick { get; set; }

        /// <summary>CSS minimum width of the menu and its submenus.</summary>
        [Parameter]
        public string MinWidth { get; set; } = "180px";

        /// <summary>Accessible name of the menu. When empty, the menu is labelled by the TargetID element.</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        private readonly string _id = $"cm-{Guid.NewGuid():N}";
        private readonly object _rootKey = new();
        private readonly List<ContextualMenuItem> _openPath = new();
        private readonly List<ContextualMenuItem> _placedPath = new();
        private Task<IJSObjectReference> _module;
        private ElementReference _root;
        private CancellationTokenSource _hoverTimer;
        private bool _isOpen;
        private bool _lastIsOpen;
        private bool _jsOpen;
        private bool _needsPlacement;
        private (double X, double Y)? _point;
        private int _layer;
        private int? _focusLevel;
        private string _focusItemId;

        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        protected override void OnParametersSet()
        {
            if (IsOpen != _lastIsOpen)
            {
                _lastIsOpen = IsOpen;

                if (IsOpen)
                {
                    Open();
                }
                else
                {
                    Close();
                }
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!_isOpen)
            {
                _needsPlacement = false;

                if (_jsOpen)
                {
                    _jsOpen = false;
                    _placedPath.Clear();
                    await InvokeJsAsync("close", _id);
                }

                return;
            }

            if (!_jsOpen)
            {
                _jsOpen = true;
                _needsPlacement = true;
                await InvokeJsAsync("open", _id, _root);
            }

            if (_needsPlacement)
            {
                _needsPlacement = false;
                _placedPath.Clear();

                if (_point is { } point)
                {
                    await InvokeJsAsync("placeAt", _id, LevelId(0), point.X, point.Y);
                }
                else
                {
                    await InvokeJsAsync("placeRoot", _id, LevelId(0), TargetID, Placement.ToString());
                }
            }

            for (var level = 1; level <= _openPath.Count; level++)
            {
                var parent = _openPath[level - 1];

                if (_placedPath.Count < level || !ReferenceEquals(_placedPath[level - 1], parent))
                {
                    await InvokeJsAsync("placeSub", _id, LevelId(level), ItemId(level - 1, IndexInLevel(level - 1, parent)));
                }
            }

            _placedPath.Clear();
            _placedPath.AddRange(_openPath);

            if (_focusLevel is int focusLevel)
            {
                _focusLevel = null;
                await InvokeJsAsync("focusFirst", LevelId(focusLevel));
            }

            if (_focusItemId != null)
            {
                var id = _focusItemId;
                _focusItemId = null;
                await InvokeJsAsync("focusElement", id);
            }
        }

        private string LevelId(int level) => $"{_id}-menu-{level}";

        private string ItemId(int level, int index) => $"{_id}-item-{level}-{index}";

        private IReadOnlyList<ContextualMenuItem> ItemsAt(int level) =>
            level == 0 ? Items : _openPath[level - 1].SubMenuItems;

        private int IndexInLevel(int level, ContextualMenuItem item)
        {
            var items = ItemsAt(level);

            if (items == null)
            {
                return -1;
            }

            for (var i = 0; i < items.Count; i++)
            {
                if (ReferenceEquals(items[i], item))
                {
                    return i;
                }
            }

            return -1;
        }

        private string RootLabelledBy => string.IsNullOrEmpty(AriaLabel) && !string.IsNullOrEmpty(TargetID) ? TargetID : null;

        private bool HasItems => Items is { Count: > 0 };

        private string RootLabel =>
            !string.IsNullOrEmpty(AriaLabel) ? AriaLabel
            : string.IsNullOrEmpty(TargetID) ? "Context menu"
            : null;

        private async Task OnContextMenuAsync(MouseEventArgs args)
        {
            if (!HasItems)
            {
                return;
            }

            var wasOpen = _isOpen;

            if (wasOpen)
            {
                // Right-clicking again moves the menu to the new spot.
                CancelHover();
                _openPath.Clear();
                _focusLevel = 0;
                _needsPlacement = true;
            }
            else
            {
                Open();
            }

            _point = (args.ClientX, args.ClientY);

            if (!wasOpen)
            {
                await IsOpenChanged.InvokeAsync(true);
            }
        }

        private void Open()
        {
            if (_isOpen)
            {
                return;
            }

            _layer = LayerCounter.GetLayer();

            for (var i = 0; i < ReservedLayers; i++)
            {
                LayerCounter.GetLayer();
            }

            _openPath.Clear();
            _focusLevel = 0;
            _isOpen = true;
        }

        private void Close()
        {
            CancelHover();
            _openPath.Clear();
            _focusLevel = null;
            _focusItemId = null;
            _point = null;
            _isOpen = false;
        }

        private async Task DismissAsync()
        {
            if (!_isOpen)
            {
                return;
            }

            Close();
            await IsOpenChanged.InvokeAsync(false);
        }

        private void OpenSubMenu(int level, ContextualMenuItem item)
        {
            TruncatePath(level);
            _openPath.Add(item);
        }

        private void TruncatePath(int length)
        {
            if (_openPath.Count > length)
            {
                _openPath.RemoveRange(length, _openPath.Count - length);
            }
        }

        private async Task ActivateAsync(int level, ContextualMenuItem item)
        {
            if (item.Disabled)
            {
                return;
            }

            CancelHover();

            if (item.HasSubMenu)
            {
                OpenSubMenu(level, item);
                _focusLevel = level + 1;
                return;
            }

            if (item.CanCheck)
            {
                item.IsChecked = !item.IsChecked;
            }

            await DismissAsync();

            if (item.OnClick != null)
            {
                await item.OnClick(item);
            }

            await OnItemClick.InvokeAsync(item);
        }

        private async Task OnItemHoverAsync(int level, ContextualMenuItem item)
        {
            CancelHover();

            var opensSubMenu = item.HasSubMenu && !item.Disabled;
            var alreadyOpen = level < _openPath.Count && ReferenceEquals(_openPath[level], item);

            if (alreadyOpen || (!opensSubMenu && _openPath.Count <= level))
            {
                return;
            }

            var timer = _hoverTimer = new CancellationTokenSource();

            try
            {
                await Task.Delay(HoverDelay, timer.Token);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            if (!_isOpen || timer.IsCancellationRequested)
            {
                return;
            }

            if (opensSubMenu)
            {
                OpenSubMenu(level, item);
            }
            else
            {
                TruncatePath(level);
            }

            StateHasChanged();
        }

        private void CancelHover()
        {
            _hoverTimer?.Cancel();
            _hoverTimer?.Dispose();
            _hoverTimer = null;
        }

        private Task OnItemKeyDownAsync(KeyboardEventArgs args, int level, ContextualMenuItem item)
        {
            if (args.Key == "ArrowRight" && item.HasSubMenu && !item.Disabled)
            {
                CancelHover();
                OpenSubMenu(level, item);
                _focusLevel = level + 1;
            }

            return Task.CompletedTask;
        }

        private async Task OnLevelKeyDownAsync(KeyboardEventArgs args, int level)
        {
            switch (args.Key)
            {
                case "Escape":
                case "ArrowLeft":
                    if (level > 0)
                    {
                        CancelHover();
                        var parent = _openPath[level - 1];
                        _focusItemId = ItemId(level - 1, IndexInLevel(level - 1, parent));
                        TruncatePath(level - 1);
                    }
                    else if (args.Key == "Escape")
                    {
                        await DismissAsync();
                    }

                    break;
                case "Tab":
                    await DismissAsync();
                    break;
            }
        }

        private async Task InvokeJsAsync(string identifier, params object[] args)
        {
            try
            {
                var module = await Module;
                await module.InvokeVoidAsync(identifier, args);
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException or InvalidOperationException)
            {
                // Prerendering, or the page or circuit is already gone.
            }
        }

        public async ValueTask DisposeAsync()
        {
            CancelHover();

            if (_module == null)
            {
                return;
            }

            try
            {
                var module = await _module;

                if (_jsOpen)
                {
                    _jsOpen = false;
                    await module.InvokeVoidAsync("close", _id);
                }

                await module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
            {
                // The page or circuit is already gone.
            }
        }
    }
}
