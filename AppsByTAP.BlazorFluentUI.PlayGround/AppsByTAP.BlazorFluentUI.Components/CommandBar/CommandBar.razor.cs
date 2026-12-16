using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.ContextualMenu;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.CommandBar
{
    /// <summary>
    /// A toolbar of commands. Commands that do not fit move into a "more" menu at the end of the primary area.
    /// Items use the same <see cref="ContextualMenuItem"/> model as ContextualMenu.
    /// </summary>
    public partial class CommandBar : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        /// <summary>Commands at the start of the bar. Those that do not fit move into the overflow menu, from the end.</summary>
        [Parameter]
        public List<ContextualMenuItem> Items { get; set; }

        /// <summary>Commands that are always in the overflow menu, after any that moved there.</summary>
        [Parameter]
        public List<ContextualMenuItem> OverflowItems { get; set; }

        /// <summary>Commands at the end of the bar. They never overflow.</summary>
        [Parameter]
        public List<ContextualMenuItem> FarItems { get; set; }

        /// <summary>Invoked after a command runs, from the bar or from one of its menus.</summary>
        [Parameter]
        public EventCallback<ContextualMenuItem> OnItemClick { get; set; }

        /// <summary>Accessible name of the toolbar.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Commands";

        [Parameter]
        public string OverflowButtonAriaLabel { get; set; } = "More commands";

        private readonly string _id = $"cb-{Guid.NewGuid():N}";
        private readonly ConditionalWeakTable<ContextualMenuItem, string> _itemIds = new();
        private OverflowInterop<CommandBar> _overflowInterop;
        private ElementReference _root;
        private List<ContextualMenuItem> _visible = new();
        private List<ContextualMenuItem> _overflow = new();
        private int? _fitCount;
        private string _itemsSignature;
        private bool _observing;

        private List<ContextualMenuItem> _menuItems = new();
        private string _menuTarget;
        private bool _menuOpen;
        private bool _menuAlignEnd;
        private int _nextItemId;

        private string _overflowId => $"{_id}-overflow";

        protected override void OnInitialized()
        {
            _overflowInterop = new OverflowInterop<CommandBar>(JSRuntime, this);
        }

        protected override void OnParametersSet() => UpdateSplit();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            var options = new { mode = "end", alwaysOverflow = OverflowItems is { Count: > 0 }, roving = true };

            if (!_observing)
            {
                _observing = true;
                _itemsSignature = Signature();
                await _overflowInterop.ObserveAsync(_root, options);
                return;
            }

            var signature = Signature();

            if (signature != _itemsSignature)
            {
                _itemsSignature = signature;
                await _overflowInterop.RefreshAsync(options);
            }
        }

        /// <summary>Called by Overflow.js with the number of primary items that fit.</summary>
        [JSInvokable]
        public void OnOverflowChanged(int count)
        {
            _fitCount = count;
            UpdateSplit();
            StateHasChanged();
        }

        private string Signature() =>
            string.Join("|", (Items ?? new()).Concat(FarItems ?? new()).Select(i => $"{i.Text}:{i.Icon}:{i.IconOnly}:{i.ItemType}:{i.HasSubMenu}"))
            + "#" + (OverflowItems?.Count ?? 0);

        private void UpdateSplit()
        {
            var items = Items ?? new List<ContextualMenuItem>();
            (_visible, _overflow) = Split(items, _fitCount ?? items.Count, OverflowItems);
        }

        /// <summary>
        /// Shows the first <paramref name="visibleCount"/> items in the bar and puts the rest, then the fixed
        /// overflow items, in the menu. Dividers at the edges of either part are dropped.
        /// </summary>
        internal static (List<ContextualMenuItem> Visible, List<ContextualMenuItem> Overflow) Split(
            IReadOnlyList<ContextualMenuItem> items, int visibleCount, IReadOnlyList<ContextualMenuItem> overflowItems)
        {
            var count = Math.Clamp(visibleCount, 0, items.Count);
            var visible = TrimDividers(items.Take(count).ToList());
            var moved = TrimDividers(items.Skip(count).ToList());
            var overflow = new List<ContextualMenuItem>(moved);

            if (overflowItems is { Count: > 0 })
            {
                if (overflow.Count > 0)
                {
                    overflow.Add(new ContextualMenuItem { ItemType = ContextualMenuItemType.Divider });
                }

                overflow.AddRange(TrimDividers(overflowItems.ToList()));
            }

            return (visible, overflow);
        }

        private static List<ContextualMenuItem> TrimDividers(List<ContextualMenuItem> items)
        {
            while (items.Count > 0 && items[0].ItemType == ContextualMenuItemType.Divider)
            {
                items.RemoveAt(0);
            }

            while (items.Count > 0 && items[^1].ItemType == ContextualMenuItemType.Divider)
            {
                items.RemoveAt(items.Count - 1);
            }

            return items;
        }

        private string ItemId(ContextualMenuItem item) =>
            _itemIds.GetValue(item, _ => $"{_id}-item-{_nextItemId++}");

        private bool IsMenuOpenFor(string id) => _menuOpen && _menuTarget == id;

        private void OpenMenu(string targetId, List<ContextualMenuItem> items, bool alignEnd)
        {
            _menuItems = items;
            _menuTarget = targetId;
            _menuAlignEnd = alignEnd;
            _menuOpen = true;
        }

        private void OnMenuButtonKeyDown(KeyboardEventArgs args, string targetId, List<ContextualMenuItem> items, bool alignEnd)
        {
            if (items != null && args.Key == "ArrowDown")
            {
                OpenMenu(targetId, items, alignEnd);
            }
        }

        private async Task OnItemClickAsync(ContextualMenuItem item, bool far)
        {
            if (item.Disabled)
            {
                return;
            }

            if (item.HasSubMenu)
            {
                OpenMenu(ItemId(item), item.SubMenuItems, far);
                return;
            }

            if (item.CanCheck)
            {
                item.IsChecked = !item.IsChecked;
            }

            if (item.OnClick != null)
            {
                await item.OnClick(item);
            }

            await OnItemClick.InvokeAsync(item);
        }

        // ContextualMenu has already run the item's own OnClick and flipped IsChecked.
        private Task OnMenuItemClickAsync(ContextualMenuItem item) => OnItemClick.InvokeAsync(item);

        public ValueTask DisposeAsync() => _overflowInterop?.DisposeAsync() ?? ValueTask.CompletedTask;
    }
}
