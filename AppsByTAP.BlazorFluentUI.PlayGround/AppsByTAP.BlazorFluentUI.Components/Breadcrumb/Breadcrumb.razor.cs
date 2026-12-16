using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.ContextualMenu;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Breadcrumb
{
    /// <summary>
    /// A path of links to the current page. When the steps do not fit, or there are more than MaxDisplayedItems,
    /// the middle steps fold into a menu.
    /// </summary>
    public partial class Breadcrumb : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        /// <summary>The path, from the root to the current page. The last item is marked as the current page.</summary>
        [Parameter]
        public List<BreadcrumbItem> Items { get; set; }

        /// <summary>Most steps shown at once. 0 shows as many as fit.</summary>
        [Parameter]
        public int MaxDisplayedItems { get; set; }

        /// <summary>How many steps stay before the overflow menu when steps fold. The last step always stays.</summary>
        [Parameter]
        public int OverflowIndex { get; set; }

        /// <summary>Invoked when a step without an Href (or with one) is chosen, from the path or the overflow menu.</summary>
        [Parameter]
        public EventCallback<BreadcrumbItem> OnItemClick { get; set; }

        [Parameter]
        public string AriaLabel { get; set; } = "Breadcrumb";

        [Parameter]
        public string OverflowAriaLabel { get; set; } = "More links";

        private readonly string _overflowId = $"bc-{Guid.NewGuid():N}-overflow";
        private OverflowInterop<Breadcrumb> _overflowInterop;
        private ElementReference _root;
        private int? _fitCount;
        private string _signature;
        private bool _observing;
        private int _collapsedStart;
        private List<int> _collapsed = new();
        private HashSet<int> _collapsedSet = new();
        private List<ContextualMenuItem> _menuItems = new();
        private bool _menuOpen;

        private int Count => Items?.Count ?? 0;

        protected override void OnInitialized()
        {
            _overflowInterop = new OverflowInterop<Breadcrumb>(JSRuntime, this);
        }

        protected override void OnParametersSet() => UpdateCollapsed();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            var options = new { mode = "middle", keepStart = OverflowIndex };
            var signature = string.Join("|", (Items ?? new()).Select(i => i.Text)) + "#" + OverflowIndex;

            if (!_observing)
            {
                _observing = true;
                _signature = signature;
                await _overflowInterop.ObserveAsync(_root, options);
            }
            else if (signature != _signature)
            {
                _signature = signature;
                await _overflowInterop.RefreshAsync(options);
            }
        }

        /// <summary>Called by Overflow.js with the number of steps that fit.</summary>
        [JSInvokable]
        public void OnOverflowChanged(int count)
        {
            _fitCount = count;
            UpdateCollapsed();
            StateHasChanged();
        }

        private void UpdateCollapsed()
        {
            var limit = _fitCount ?? Count;

            if (MaxDisplayedItems > 0)
            {
                limit = Math.Min(limit, MaxDisplayedItems);
            }

            _collapsed = CollapsedIndexes(Count, limit, OverflowIndex);
            _collapsedSet = new HashSet<int>(_collapsed);
            _collapsedStart = _collapsed.Count > 0 ? _collapsed[0] : -1;
            _menuItems = _collapsed
                .Select(index => Items[index])
                .Select(item => new ContextualMenuItem { Text = item.Text, Href = item.Href, Key = item.Key, Data = item })
                .ToList();
        }

        /// <summary>
        /// The indexes that fold into the menu when only <paramref name="visible"/> of <paramref name="count"/> steps fit:
        /// the first <paramref name="overflowIndex"/> steps and the last step always stay.
        /// </summary>
        internal static List<int> CollapsedIndexes(int count, int visible, int overflowIndex)
        {
            if (count <= 1 || visible >= count)
            {
                return new List<int>();
            }

            var keepStart = Math.Clamp(Math.Min(overflowIndex, visible - 1), 0, count - 1);
            var keepEnd = Math.Max(1, visible - keepStart);
            var end = count - keepEnd;
            return end > keepStart ? Enumerable.Range(keepStart, end - keepStart).ToList() : new List<int>();
        }

        private async Task OnItemClickAsync(BreadcrumbItem item)
        {
            if (item.OnClick != null)
            {
                await item.OnClick(item);
            }

            await OnItemClick.InvokeAsync(item);
        }

        private Task OnMenuItemClickAsync(ContextualMenuItem menuItem) =>
            menuItem.Data is BreadcrumbItem item ? OnItemClickAsync(item) : Task.CompletedTask;

        public ValueTask DisposeAsync() => _overflowInterop?.DisposeAsync() ?? ValueTask.CompletedTask;
    }
}
